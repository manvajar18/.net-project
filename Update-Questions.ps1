$ErrorActionPreference = "Stop"

Write-Host "Fetching questions..."
$easy = Invoke-RestMethod -Uri "https://opentdb.com/api.php?amount=34&difficulty=easy&type=multiple"
Start-Sleep -Seconds 6
$med = Invoke-RestMethod -Uri "https://opentdb.com/api.php?amount=33&difficulty=medium&type=multiple"
Start-Sleep -Seconds 6
$hard = Invoke-RestMethod -Uri "https://opentdb.com/api.php?amount=33&difficulty=hard&type=multiple"

$allQuestions = @()

function Decode-Html {
    param($htmlText)
    if ([string]::IsNullOrEmpty($htmlText)) { return "" }
    # Custom decode for quotes as openTDB uses a lot of them
    $decoded = [System.Net.WebUtility]::HtmlDecode($htmlText)
    $decoded = $decoded.Replace('&quot;', '"').Replace('&#039;', "'")
    return $decoded.Replace('"', '\"')
}

$difficultyMap = @{
    "easy" = 1
    "medium" = 2
    "hard" = 3
}

foreach ($dataset in @($easy, $med, $hard)) {
    foreach ($q in $dataset.results) {
        $text = Decode-Html $q.question
        $correct = Decode-Html $q.correct_answer
        $incorrects = $q.incorrect_answers | ForEach-Object { Decode-Html $_ }
        
        $options = @($correct) + $incorrects
        $options = $options | Sort-Object { Get-Random }
        
        $correctIdx = [Array]::IndexOf($options, $correct)
        $diffNum = $difficultyMap[$q.difficulty]
        
        $allQuestions += [PSCustomObject]@{
            Text = $text
            Options = $options
            CorrectIndex = $correctIdx
            Difficulty = $diffNum
        }
    }
}

Write-Host "Fetched $($allQuestions.Count) questions."

$jsonPath = "questions.json"
$formPath = "Form.cs"

# Save to questions.json
$allQuestions | ConvertTo-Json -Depth 5 -Compress | Set-Content -Path $jsonPath -Encoding UTF8

$csharpLines = [System.Text.StringBuilder]::new()
[void]$csharpLines.AppendLine("            var qlist = new List<Question>")
[void]$csharpLines.AppendLine("            {")

for ($i = 0; $i -lt $allQuestions.Count; $i++) {
    $q = $allQuestions[$i]
    $optionsStr = ($q.Options | ForEach-Object { "`"$_`"" }) -join ", "
    $line = "                new Question { Text = `"$($q.Text)`", Options = new[] { $optionsStr }, CorrectIndex = $($q.CorrectIndex), Difficulty = $($q.Difficulty) }"
    if ($i -lt ($allQuestions.Count - 1)) {
        $line += ","
    }
    [void]$csharpLines.AppendLine($line)
}

[void]$csharpLines.AppendLine("            };")
$csharpText = $csharpLines.ToString()

# Insert into Form.cs using robust string logic
$formContent = Get-Content -Path $formPath -Raw

$pattern = "(?s)var qlist = new List<Question>\s*\{.*?\};\s*var serializer"
$replacement = "$csharpText`r`n            var serializer"

$newFormContent = $formContent -replace $pattern, $replacement

Set-Content -Path $formPath -Value $newFormContent -Encoding UTF8

Write-Host "Successfully injected questions into Form.cs"
