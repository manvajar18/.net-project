using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KBCQuizApp
{
    public partial class Form : System.Windows.Forms.Form
    {
        private GameManager gameManager;
        private int timeLeft;
        private Button[] optionButtons;

        // Visual Colors for Modern Dark Theme
        private Color darkBg = Color.FromArgb(30, 30, 35);
        private Color cardBg = Color.FromArgb(45, 45, 55);
        private Color defaultBtnColor = Color.FromArgb(50, 50, 65);
        private Color selectColor = Color.Orange;
        private Color correctColor = Color.LimeGreen;
        private Color wrongColor = Color.Crimson;

        private Random r = new Random();

        public Form()
        {
            InitializeComponent();
            InitializeCustomUI();
            InitializeGameManager();
        }

        private void InitializeCustomUI()
        {
            this.BackColor = darkBg;
            this.ForeColor = Color.White;
            lblQuestion.BackColor = cardBg;
            lstLevels.BackColor = cardBg;
            lstLevels.ForeColor = Color.Gold;

            optionButtons = new Button[] { btnOptionA, btnOptionB, btnOptionC, btnOptionD };
            foreach (var btn in optionButtons)
            {
                btn.BackColor = defaultBtnColor;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.Gold;
                btn.Cursor = Cursors.Hand;
                btn.Click += OptionButton_Click;
            }

            // Bind Lifeline & Controls
            btnFiftyFifty.Click += (s, e) => UseLifeline(LifelineType.FiftyFifty);
            btnAudiencePoll.Click += (s, e) => UseLifeline(LifelineType.AudiencePoll);
            btnPhoneFriend.Click += (s, e) => UseLifeline(LifelineType.PhoneFriend);
            btnFlipQuestion.Click += (s, e) => UseLifeline(LifelineType.FlipQuestion);
            btnRestart.Click += (s, e) => StartNewGame();

            // Style utility buttons
            var utilBtns = new[] { btnFiftyFifty, btnAudiencePoll, btnPhoneFriend, btnFlipQuestion, btnRestart };
            foreach(var btn in utilBtns)
            {
                btn.BackColor = cardBg;
                btn.ForeColor = Color.Gold;
                btn.FlatStyle = FlatStyle.Flat;
                btn.Cursor = Cursors.Hand;
            }

            questionTimer.Interval = 1000;
            questionTimer.Tick += (s, e) =>
            {
                timeLeft--;
                lblTimer.Text = timeLeft.ToString();
                if (timeLeft <= 0)
                {
                    questionTimer.Stop();
                    EndGame(false, "Time's up!");
                }
            };
        }

        private void InitializeGameManager()
        {
            gameManager = new GameManager();

            // 10 Levels of Prizes
            gameManager.PrizeLevels = new int[] 
            { 
                1000, 2000, 3000, 5000, 10000, // Safe point at 5 (index 4)
                20000, 40000, 80000,           // Safe point at 8 (index 7)
                160000, 320000                 // Final 10th
            };
            gameManager.SafeLevels = new int[] { 4, 7 }; // 0-indexed values for Q5 and Q8

            // JSON Persistence
            string jsonPath = "questions.json";
            if (!File.Exists(jsonPath))
            {
                CreateSampleQuestions(jsonPath);
            }

            try
            {
                string jsonString = File.ReadAllText(jsonPath);
                var serializer = new JavaScriptSerializer();
                var questions = serializer.Deserialize<List<Question>>(jsonString);
                gameManager.LoadAllQuestions(questions);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dynamic JSON. Generating defaults: " + ex.Message);
                CreateSampleQuestions(jsonPath);
                var serializer = new JavaScriptSerializer();
                var questions = serializer.Deserialize<List<Question>>(File.ReadAllText(jsonPath));
                gameManager.LoadAllQuestions(questions);
            }

            // Render Level List
            lstLevels.Items.Clear();
            for (int i = gameManager.PrizeLevels.Length - 1; i >= 0; i--)
            {
                string prefix = gameManager.SafeLevels.Contains(i) ? "â˜… " : "  ";
                lstLevels.Items.Add(prefix + (i + 1).ToString().PadLeft(2) + ": $" + gameManager.PrizeLevels[i]);
            }

            StartNewGame();
        }

        private void CreateSampleQuestions(string path)
        {
                        var qlist = new List<Question>
            {
                new Question { Text = "What is the name of a rabbit's abode?", Options = new[] { "Dray", "Nest", "Burrow", "Den" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "In Minecraft, which two items must be combined to craft a torch?", Options = new[] { "Stick and Coal", "Stick and Fire", "Wood and Coal", "Wood and Fire" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "The Los Angeles Dodgers were originally from what U.S. city?", Options = new[] { "Seattle", "Boston", "Las Vegas", "Brooklyn" }, CorrectIndex = 3, Difficulty = 1 },
                new Question { Text = "In the game Warframe, what is the bipedal robot from the Corpus faction called?", Options = new[] { "Crewman", "MOA", "Corpus Walker", "Corpus Tech" }, CorrectIndex = 1, Difficulty = 1 },
                new Question { Text = " In the 1951 movie \"The Day The Earth Stood Still\" which US city did the alien spaceship land in?", Options = new[] { "New York", "Philadelphia", " Los Angeles", "Washington D.C." }, CorrectIndex = 3, Difficulty = 1 },
                new Question { Text = "How many kilobytes in one gigabyte (in decimal)?", Options = new[] { "1024", "1000", "1000000", "1048576" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "How many soccer players should be on the field at the same time?", Options = new[] { "24", "26", "22", "20" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "Who was South Africa's first Black President?", Options = new[] { "Bishop Tutu", "Steve Biko ", "Nelson Mandela", "Mangosuthu Buthelezi" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "Which of these African regions does *not* directly border the Democratic Republic of The Congo?", Options = new[] { "Zambia", "Central African Republic", "Tanzania", "Sudan" }, CorrectIndex = 3, Difficulty = 1 },
                new Question { Text = "Who played Thanos in Avengers: Infinity War and Avengers: End Game?", Options = new[] { "Adam Sandler", "Sean Gunn", "Tom Hiddleston", "Josh Brolin" }, CorrectIndex = 3, Difficulty = 1 },
                new Question { Text = "What is the name of Team Fortress 2's Heavy Weapons Guy's minigun?", Options = new[] { "Sasha", "Diana", "Anna", "Betty" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "Who made Garry's Mod?", Options = new[] { "Facepunch Studios", "Garry Newman", "Randy Newman", "Gabe Newell" }, CorrectIndex = 1, Difficulty = 1 },
                new Question { Text = "Abolitionist John Brown raided the arsenal in which Virginia Town?", Options = new[] { "Harper's Ferry", "Harrisonburg", "Richmond", "Martinsburg" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "What is the capital of Spain?", Options = new[] { "Madrid", "Barcelona", "Toledo", "Sevilla" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "Who is the creator of the comic series \"The Walking Dead\"?", Options = new[] { "Stan Lee", "Malcolm Wheeler-Nicholson", "Robert Crumb", "Robert Kirkman" }, CorrectIndex = 3, Difficulty = 1 },
                new Question { Text = "Which US state is furthest north east?", Options = new[] { "Maine", "New York", "Florida", "Georgia" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "Which of the following blood vessels carries deoxygenated blood?", Options = new[] { "Aorta", "Pulmonary Vein", "Pulmonary Artery", "Coronary Artery" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "What is the name of the protagonist of J.D. Salinger's novel Catcher in the Rye?", Options = new[] { "Fletcher Christian", "Holden Caulfield", "Jay Gatsby", "Randall Flagg" }, CorrectIndex = 1, Difficulty = 1 },
                new Question { Text = "What color is a Steller's Jay?", Options = new[] { "blue and grey", "grey and black", "blue and black", "blue and white" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "If a \"360 no-scope\" is one full rotation before shooting, how many rotations would a \"1080 no-scope\" be?", Options = new[] { "2", "4", "3", "5" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "How many seasons did \"Stargate SG-1\" have?", Options = new[] { "10", "12", "3", "7" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "The idea of Socialism was articulated and advanced by whom?", Options = new[] { "Vladimir Lenin", "Vladimir Putin", "Karl Marx", "Joseph Stalin" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "What was Ash Ketchum's second Pokemon?", Options = new[] { "Caterpie", "Charmander", "Pikachu", "Pidgey" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "During World War 2, with tank was the most fear by the allies?", Options = new[] { "PanzerKampfwagen VI Tiger ", "PanzerKampfwagen V Panther", "Mks Matilda II", "Marder III" }, CorrectIndex = 1, Difficulty = 1 },
                new Question { Text = "In Super Mario Bros., who informs Mario that the princess is in another castle?", Options = new[] { "Bowser", "Luigi", "Toad", "Yoshi" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "When did the Byzantine Empire collapse?", Options = new[] { "1498", "1353", "1299", "1453" }, CorrectIndex = 3, Difficulty = 1 },
                new Question { Text = "Which Twitch streamer is the vocalist for Red Vox?", Options = new[] { "Sodapoppin", "Vinesauce", "LIRIK", "The8BitDrummer" }, CorrectIndex = 1, Difficulty = 1 },
                new Question { Text = "Former United States President Bill Clinton famously played which instrument?", Options = new[] { "Saxophone", "Violin", "Piano", "Baritone horn" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "Which of these is NOT a player class in Team Fortress 2?", Options = new[] { "Healer", "Pyro", "Demoman", "Spy" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "Pol Pot was the former dictator of which country?", Options = new[] { "North Korea", "Laos", "Cambodia", "Vietnam" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "Which driver has been the Formula 1 world champion for a record 7 times?", Options = new[] { "Michael Schumacher", "Fernando Alonso", "Ayrton Senna", "Jim Clark" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "Which country won the 2018 FIFA World Cup hosted in Russia?", Options = new[] { "Belgium", "Croatia", "France", "England" }, CorrectIndex = 2, Difficulty = 1 },
                new Question { Text = "In \"Star Trek: Voyager\", which episode did Voyager establish real-time communication with Starfleet Headquarters?", Options = new[] { "Pathfinder", "Message In A Bottle", "Someone To Watch Over Me", "Counterpoint" }, CorrectIndex = 0, Difficulty = 1 },
                new Question { Text = "Which of the following languages does NOT use the Latin alphabet?", Options = new[] { "Turkish", "Georgian", "Swahili", "Vietnamese" }, CorrectIndex = 1, Difficulty = 1 },
                new Question { Text = "Which of the following has Jennifer Taylor NOT voiced?", Options = new[] { "Princess Peach", "Sarah Kerrigan", "Cortana", "Zoey" }, CorrectIndex = 1, Difficulty = 2 },
                new Question { Text = "In CSS, which of these values CANNOT be used with the \"position\" property?", Options = new[] { "center", "relative", "absolute", "static" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "What year was Netflix founded?", Options = new[] { "1997", "1999", "2004", "2001" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Which animated film did Steven Lisberger direct in 1980 before going on to direct Tron?", Options = new[] { "Animalympics", "The Fox and the Hound", "The Black Cauldron", "The Great Mouse Detecive" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Which of the following is NOT one of Aesop's fables?", Options = new[] { "The Tortoise and the Hare", "The Fox and the Grapes", "The Fox and the Hound", "The Frog and the Ox" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "Which of the following countries was the first to send an object into space?", Options = new[] { "USA", "Russia", "Germany", "China" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "What was the unofficial name for Germany between 1919 and 1933?", Options = new[] { "Oesterreich ", "German Democratic Republic", "Federal Republic of Germany", "Weimar Republic" }, CorrectIndex = 3, Difficulty = 2 },
                new Question { Text = "What was the game \"Galaga\" was a sequel to?", Options = new[] { "Galactic Wars", "Space Invaders", "Galactica", "Galaxian" }, CorrectIndex = 3, Difficulty = 2 },
                new Question { Text = "Which stretch of water connects the Atlantic Ocean to the Mediterranean Sea?", Options = new[] { "Strait of Gibraltar", "Gibraltar Way", "Spanish Straits", "Channelle de Tangiers" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "When was Tesla founded?", Options = new[] { "2003", "2008", "2007", "2005" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "What was the title of ABBA`s first UK hit single?", Options = new[] { "Fernando", "Waterloo", "Dancing Queen", "Mamma Mia" }, CorrectIndex = 1, Difficulty = 2 },
                new Question { Text = "What is the name of the family that the domestic cat is a member of?", Options = new[] { "Felis", "Cat", "Felidae", "Felinae" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "Which car manufacturer created the \"Aventador\"?", Options = new[] { "Ferrari", "Lamborghini", "Bugatti", "Pagani" }, CorrectIndex = 1, Difficulty = 2 },
                new Question { Text = "Which internet company began life as an online bookstore called 'Cadabra'?", Options = new[] { "Amazon", "Overstock", "Shopify", "eBay" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Which of these songs is not on the \"untitled\" album by Led Zeppelin?", Options = new[] { "Celebration Day", "Stairway to Heaven", "Rock and Roll", "Black Dog" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Which time signature is commonly known as “Cut Time?”", Options = new[] { "2/2", "6/8", "3/4", "4/4" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "The early part of which decade, did the Goth Subculture begin?", Options = new[] { "1970s", "1990s", "2000s", "1980s" }, CorrectIndex = 3, Difficulty = 2 },
                new Question { Text = "Which of these games was the earliest known first-person shooter with a known time of publication?", Options = new[] { "Quake", "Spasim", "Wolfenstein", "Doom" }, CorrectIndex = 1, Difficulty = 2 },
                new Question { Text = "What are the three starter Pokemon available in Pokemon Black and White?", Options = new[] { "Chespin, Tepig, Froakie", "Chespin, Fennekin, Oshawott", "Snivy, Fennekin, Froakie", "Snivy, Tepig, Oshawott" }, CorrectIndex = 3, Difficulty = 2 },
                new Question { Text = "What happened on June 6, 1944?", Options = new[] { "Attack on Pearl Harbor", "Atomic bombings of Hiroshima and Nagasaki", "D-Day", "The Liberation of Paris" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "In Hitman: Blood Money, what is the name of the target in the mission \"Death of a Showman\"?", Options = new[] { "Joseph Clarence", "Maynard John", "The Swing King", "Manuel Delgado" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Who created the pump \"F.L.U.D.D.\" Mario uses in Super Mario Sunshine?", Options = new[] { "Robert Fludd", "Crygor", "Elvin Gadd", "Nirona" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "In what year did Kentucky become the 15th state to join the union?", Options = new[] { "1782", "1792", "1788", "1798" }, CorrectIndex = 1, Difficulty = 2 },
                new Question { Text = "Which of these artists was NOT a member of the electronic music supergroup Swedish House Mafia, which split up in 2013?", Options = new[] { "Alesso", "Axwell", "Sebastian Ingrosso", "Steve Angello" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Who was the first president born in the independent United States?", Options = new[] { "Martin Van Buren", "James Monroe ", "John Adams", "George Washington" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "In the game Tom Clancy's Rainbow 6 Siege, what organization is Valkyrie from?", Options = new[] { "S.A.S", "G.I.G.N", "Navy Seals", "F.B.I" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "What are rhino's horn made of?", Options = new[] { "Keratin", "Skin", "Bone", "Ivory" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Which director directed the movie \"Pan's Labyrinth\"?", Options = new[] { "Guillermo Del Toro", "Alfonso Cuarón", "Alejandro González Iñárritu", " Alejandro Jodorowsky" }, CorrectIndex = 0, Difficulty = 2 },
                new Question { Text = "Which famed architect, who died in 2019 aged 102, designed the glass pyramid at the Louvre museum in Paris?", Options = new[] { "Frank Gehry", "Pascale Guédot", "I. M. Pei", "Wang Shu" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "What is the name of James Dean's character in the 1955 movie \"Rebel Without a Cause\"?", Options = new[] { "Ned Stark", "Jim Kane", "Jim Stark", "Frank Stark" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "What is the name of Cream the Rabbit's mom in the \"Sonic the Hedgehog\" series?", Options = new[] { "Mint", "Strawberry", "Peach", "Vanilla" }, CorrectIndex = 3, Difficulty = 2 },
                new Question { Text = "In what year did Halley's Comet, which will not appear again until the year 2061, previously approach Earth?", Options = new[] { "1909", "1942", "1986", "2001" }, CorrectIndex = 2, Difficulty = 2 },
                new Question { Text = "The first game in the Touhou Project, \"Highly Responsive to Prayers\", is part of which genre?", Options = new[] { "Shoot 'em Up", "Puzzle", "Fighter", "Breakout/Arkanoid" }, CorrectIndex = 3, Difficulty = 2 },
                new Question { Text = "In \"Need for Speed III: Hot Pursuit\", what is the name of the fictional car?", Options = new[] { "Rápido", "La Niña", "Ágil", "El Niño" }, CorrectIndex = 3, Difficulty = 3 },
                new Question { Text = "What major programming language does Unreal Engine 4 use?", Options = new[] { "C++", "C#", "ECMAScript", "Assembly" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "All of the following human genetic haplogroup names are shared between Y-chromosome and mitochondrial DNA haplogroups EXCEPT:", Options = new[] { "Haplogroup J", "Haplogroup T", "Haplogroup U", "Haplogroup L" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "What are the names of the two \"Canon fan trolls\" in \"Homestuck\"?", Options = new[] { "Grekei Ceknux and Riya Camacho", "Aikter Frekik and Xagrai Ollomu", "Mierfa Durgas and Nektan Whelan", "The Wrycrown and Voksea Olkido" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "Which musician has collaborated with American producer Porter Robinson and released the 2016 song \"Shelter\"?", Options = new[] { "Zedd", "Mat Zo", "Madeon", "deadmau5" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "In Magic: The Gathering, what card's flavor text is \"Catch!\"?", Options = new[] { "Stone-Throwing Devils", "Ember Shot", "Lava Axe", "Throwing Knife" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "Which one of the following titles by Valve is not based on a Community Mod?", Options = new[] { "Ricochet", "Counter-Strike", "Day of Defeat", "Alien Swarm" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "Before Super Smash Bros. contained Nintendo characters, what was it known as internally?", Options = new[] { "Fighter of the Ages: Conquest", "Dragon King: The Fighting Game", "Smash and Pummel", "Contest of Champions" }, CorrectIndex = 1, Difficulty = 3 },
                new Question { Text = "What year was Huun Huur Tu's album Altai Sayan Tandy-Uula released? ", Options = new[] { "2010", "1993", "2006", "2004" }, CorrectIndex = 3, Difficulty = 3 },
                new Question { Text = "Which was the first M-rated video game developed by Squaresoft/Square Enix?", Options = new[] { "Parasite Eve", "Vagrant Story", "Front Mission", "Final Fantasy VIII" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "In Halo 2, how many rounds does the M6C hold in a single magazine?", Options = new[] { "36", "6", "12", "18" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "When did the French Revolution begin?", Options = new[] { "April 12 1789", "April 05 1789", "May 06 1799", "May 05 1789" }, CorrectIndex = 3, Difficulty = 3 },
                new Question { Text = "In the Team Fortress 2 canon, what did Shakespearicles NOT invent?", Options = new[] { "Two-Story Building", "Stairs", "Stage Play", "Rocket Launcher" }, CorrectIndex = 1, Difficulty = 3 },
                new Question { Text = "Which band is the longest active band in the world with no breaks or line-up changes?", Options = new[] { "Rush", "Radiohead", "U2", "Rolling Stones" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "In Stardew Valley, what is the reward for completing all of the Bulletin Board bundles?", Options = new[] { "Glittering Boulder removed", "Additional Friendship points", "Bus is repaired", "Greenhouse" }, CorrectIndex = 1, Difficulty = 3 },
                new Question { Text = "In quantum physics, which of these theorised sub-atomic particles has yet to be observed?", Options = new[] { "Gluon", "Z boson", "Graviton", "Tau neutrino" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "What year was the Mona Lisa finished?", Options = new[] { "1487", "1523", "1504", "1511" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "Who wrote the song \"You Know You Like It\"?", Options = new[] { "AlunaGeorge", "Major Lazer", "DJ Snake", "Steve Aoki" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "Which of the following Physicists aided Nazi Germany in their production of a nuclear weapon?", Options = new[] { "Albert Einstein", "Werner Heisenberg", "Max Planck", "John von Neumann" }, CorrectIndex = 1, Difficulty = 3 },
                new Question { Text = "In linguistics, which of the following is not one of the Gricean Maxims under the Cooperative Principal?", Options = new[] { "Length", "Quality", "Manner", "Relation" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "Which year was the album \"Floral Shoppe\" by Macintosh Plus released?", Options = new[] { "2011", "2012", "2014", "2013" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "What is isobutylphenylpropanoic acid more commonly known as?", Options = new[] { "Aspirin", "Ketamine", "Ibuprofen", "Morphine" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "Which game in the \"Monster Hunter\" series introduced the \"Insect Glaive\" weapon?", Options = new[] { "Monster Hunter Stories", "Monster Hunter 2", "Monster Hunter 4", "Monster Hunter Freedom" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "The eccentric natural philosopher Tycho Brahe kept what as a pet?", Options = new[] { "Goat", "Bear", "Dog", "Moose" }, CorrectIndex = 3, Difficulty = 3 },
                new Question { Text = "Who built the first laser?", Options = new[] { "Nikola Tesla", "Edith Clarke", "Jack Kilby", "Theodore Harold Maiman" }, CorrectIndex = 3, Difficulty = 3 },
                new Question { Text = "Which of the following games in the The Legend of Zelda franchise was released in North America before Japan?", Options = new[] { "The Legend of Zelda: Twilight Princess", "The Legend of Zelda: Majora's Mask", "The Legend of Zelda: Four Swords Adventures", "Zelda II: The Adventure of Link" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "De Eemhof, Port Zelande and Het Heijderbos are holiday villas owned by what company?", Options = new[] { "Keycamp", "Villa Plus", "Yelloh Village", "Center Parcs" }, CorrectIndex = 3, Difficulty = 3 },
                new Question { Text = "The ontological argument for the proof of God's existence is first attributed to whom?", Options = new[] { "Anselm of Canterbury", "Aristotle", "René Descartes", "Immanuel Kant" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "Which of the following is NOT a work done by Shakespeare?", Options = new[] { "Cymbeline", "Titus Andronicus", "Trial of Temperance", "Measure For Measure" }, CorrectIndex = 2, Difficulty = 3 },
                new Question { Text = "The \"To Love-Ru\" Manga was started in what year?", Options = new[] { "2006", "2005", "2004", "2007" }, CorrectIndex = 0, Difficulty = 3 },
                new Question { Text = "How much radiation does a banana emit?", Options = new[] { "0.3 Microsievert", "0.5 Microsievert", "0.7 Microsievert", "0.1 Microsievert" }, CorrectIndex = 3, Difficulty = 3 },
                new Question { Text = "In \"Hunter x Hunter\", what are members in Killua's family known for being?", Options = new[] { "Hunters", "Assassins", "Ninjas", "Bandits" }, CorrectIndex = 1, Difficulty = 3 },
                new Question { Text = "CMOS is tech used for constructing integrated circuits. What does CMOS stand for?", Options = new[] { "Computer-made operating system", "Complementary magnetic-ohms-semiconductor", "Complementary metal–oxide–semiconductor", "Computer-made oscillating static" }, CorrectIndex = 2, Difficulty = 3 }
            };

            var serializer = new JavaScriptSerializer();
            File.WriteAllText(path, serializer.Serialize(qlist));
        }

        private void StartNewGame()
        {
            gameManager.ResetGame();
            btnFiftyFifty.Enabled = true;
            btnAudiencePoll.Enabled = true;
            btnPhoneFriend.Enabled = true;
            btnFlipQuestion.Enabled = true;
            
            LoadNextQuestion();
        }

        private void LoadNextQuestion()
        {
            var q = gameManager.GetCurrentQuestion();
            if (q == null)
            {
                EndGame(true, "Congratulations! You are a Crorepati!");
                return;
            }

            lblQuestion.Text = "Q" + (gameManager.CurrentLevel + 1) + ": " + q.Text;
            for (int i = 0; i < 4; i++)
            {
                optionButtons[i].Text = ((char)('A' + i)) + ". " + q.Options[i];
                optionButtons[i].Tag = i;
                optionButtons[i].Visible = true;
                optionButtons[i].BackColor = defaultBtnColor;
                optionButtons[i].Enabled = true;
            }

            UpdatePrizeDisplay();
            
            timeLeft = 30; // 30 sec timer
            lblTimer.Text = timeLeft.ToString();
            questionTimer.Start();
        }

        private void UpdatePrizeDisplay()
        {
            int currentPrize = gameManager.CurrentLevel == 0 ? 0 : gameManager.PrizeLevels[gameManager.CurrentLevel - 1];
            lblPrizeMoney.Text = "Winning: $" + currentPrize;
            
            int highlightIndex = lstLevels.Items.Count - 1 - gameManager.CurrentLevel;
            lstLevels.SelectedIndex = Math.Max(0, highlightIndex);
        }

        private async void OptionButton_Click(object sender, EventArgs e)
        {
            questionTimer.Stop();
            Button selectedBtn = sender as Button;
            int selectedIndex = (int)selectedBtn.Tag;

            var confirmResult = MessageBox.Show("Lock answer " + selectedBtn.Text + "?", "Lock Answer", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (confirmResult == DialogResult.No)
            {
                questionTimer.Start();
                return;
            }

            // Disable buttons temporarily
            foreach(var btn in optionButtons) btn.Enabled = false;

            // Simple blink animation on selection
            for (int i = 0; i < 3; i++)
            {
                selectedBtn.BackColor = selectColor;
                await Task.Delay(150);
                selectedBtn.BackColor = defaultBtnColor;
                await Task.Delay(150);
            }
            selectedBtn.BackColor = selectColor;
            await Task.Delay(600); // Suspense delay

            var q = gameManager.GetCurrentQuestion();
            if (selectedIndex == q.CorrectIndex)
            {
                selectedBtn.BackColor = correctColor;
                await Task.Delay(1500); // Let user see correct answer
                
                gameManager.CurrentLevel++;
                LoadNextQuestion();
            }
            else
            {
                selectedBtn.BackColor = wrongColor;
                optionButtons[q.CorrectIndex].BackColor = correctColor;
                await Task.Delay(2000);
                EndGame(false, "Oops! That was the incorrect answer.");
            }
        }

        private void UseLifeline(LifelineType type)
        {
            var q = gameManager.GetCurrentQuestion();
            
            if (type == LifelineType.FiftyFifty)
            {
                btnFiftyFifty.Enabled = false;
                var wrongIndices = new List<int> { 0, 1, 2, 3 };
                wrongIndices.Remove(q.CorrectIndex);
                wrongIndices = wrongIndices.OrderBy(x => r.Next()).Take(2).ToList(); // Remove 2 random wrongs
                
                foreach(int idx in wrongIndices)
                {
                    optionButtons[idx].Visible = false;
                }
            }
            else if (type == LifelineType.AudiencePoll)
            {
                btnAudiencePoll.Enabled = false;
                questionTimer.Stop();
                
                int correctPercent = r.Next(45, 75); // Audience favors correct
                int remaining = 100 - correctPercent;
                int[] percents = new int[4];
                percents[q.CorrectIndex] = correctPercent;
                
                var wrongIndices = new List<int> { 0, 1, 2, 3 };
                wrongIndices.Remove(q.CorrectIndex);
                
                foreach(int idx in wrongIndices)
                {
                    int p = r.Next(0, remaining);
                    percents[idx] = p;
                    remaining -= p;
                }
                percents[wrongIndices[0]] += remaining; // push leftover

                string msg = "";
                for(int i=0; i<4; i++)
                    if (optionButtons[i].Visible)
                        msg += ((char)('A' + i)) + ": " + percents[i] + "%\n";
                
                MessageBox.Show("Audience Poll Results:\n" + msg, "Audience Poll", MessageBoxButtons.OK, MessageBoxIcon.Information);
                questionTimer.Start();
            }
            else if (type == LifelineType.PhoneFriend)
            {
                btnPhoneFriend.Enabled = false;
                questionTimer.Stop();
                
                int guessIndex = r.Next(100) < 70 ? q.CorrectIndex : r.Next(0, 4);
                while (!optionButtons[guessIndex].Visible) 
                    guessIndex = r.Next(0, 4); // Avoid choosing hidden 50:50 options

                MessageBox.Show("Friend says: I'm pretty sure the answer is " + ((char)('A' + guessIndex)) + ".", "Phone a Friend");
                questionTimer.Start();
            }
            else if (type == LifelineType.FlipQuestion)
            {
                btnFlipQuestion.Enabled = false;
                gameManager.FlipQuestion();
                LoadNextQuestion();
            }
        }

        private void EndGame(bool won, string reason)
        {
            questionTimer.Stop();
            foreach(var btn in optionButtons) btn.Enabled = false;
            
            int finalPrize = 0;
            if (won)
            {
                finalPrize = gameManager.PrizeLevels.Last();
            }
            else
            {
                // Find last safe milestone passed
                for (int i = gameManager.SafeLevels.Length - 1; i >= 0; i--)
                {
                    if (gameManager.CurrentLevel > gameManager.SafeLevels[i])
                    {
                        finalPrize = gameManager.PrizeLevels[gameManager.SafeLevels[i]];
                        break;
                    }
                }
            }

            MessageBox.Show(reason + "\n\nGame Over!\nTotal Prize Won: $" + finalPrize, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }
    }

    public enum LifelineType
    {
        FiftyFifty, AudiencePoll, PhoneFriend, FlipQuestion
    }

    public class Question
    {
        public string Text { get; set; }
        public string[] Options { get; set; }
        public int CorrectIndex { get; set; }
        public int Difficulty { get; set; } // 1 (Easy), 2 (Medium), 3 (Hard)
    }

    public class GameManager
    {
        private List<Question> allQuestions;
        private List<Question> gameQuestions;
        public int CurrentLevel { get; set; }
        public int[] PrizeLevels { get; set; }
        public int[] SafeLevels { get; set; }
        private Random rng = new Random();
        private HashSet<Question> usedQuestions;

        public GameManager()
        {
            allQuestions = new List<Question>();
            gameQuestions = new List<Question>();
            usedQuestions = new HashSet<Question>();
        }

        public void LoadAllQuestions(List<Question> questions) { allQuestions = questions; }

        public void ResetGame()
        {
            CurrentLevel = 0;
            gameQuestions.Clear();
            var availableQuestions = allQuestions.Except(usedQuestions).ToList();
            var qPool = availableQuestions.OrderBy(x => rng.Next()).ToList();
            
            var currentGameOriginals = new List<Question>();

            for (int i = 0; i < 10; i++)
            {
                int targetDifficulty = i < 4 ? 1 : (i < 7 ? 2 : 3);
                var q = qPool.FirstOrDefault(x => x.Difficulty == targetDifficulty);
                
                if (q == null)
                {
                    // If we exhaust the pool for this difficulty, reset only previous games' history
                    usedQuestions.Clear();
                    foreach (var cq in currentGameOriginals) usedQuestions.Add(cq);

                    availableQuestions = allQuestions.Except(usedQuestions).ToList();
                    qPool = availableQuestions.OrderBy(x => rng.Next()).ToList();
                    q = qPool.FirstOrDefault(x => x.Difficulty == targetDifficulty) ?? qPool.First();
                }
                
                usedQuestions.Add(q);
                currentGameOriginals.Add(q);
                qPool.Remove(q);
                
                // Clone question and shuffle options
                var shuffledQ = new Question 
                { 
                    Text = q.Text, 
                    Difficulty = q.Difficulty 
                };
                
                string correctOption = q.Options[q.CorrectIndex];
                var newOptions = q.Options.OrderBy(x => rng.Next()).ToArray();
                shuffledQ.Options = newOptions;
                shuffledQ.CorrectIndex = Array.IndexOf(newOptions, correctOption);

                gameQuestions.Add(shuffledQ);
            }
        }

        public Question GetCurrentQuestion()
        {
            if (CurrentLevel < gameQuestions.Count)
                return gameQuestions[CurrentLevel];
            return null;
        }

        public void FlipQuestion()
        {
            var qPool = allQuestions.Except(usedQuestions).OrderBy(x => rng.Next()).ToList();
            int curDiff = gameQuestions[CurrentLevel].Difficulty;
            var newQ = qPool.FirstOrDefault(x => x.Difficulty == curDiff);
            
            if (newQ == null)
            {
                // Fallback to allowing repeats if completely exhausted
                usedQuestions.Clear();
                qPool = allQuestions.OrderBy(x => rng.Next()).ToList();
                newQ = qPool.FirstOrDefault(x => x.Difficulty == curDiff) ?? qPool.FirstOrDefault();
            }
            
            if (newQ != null)
            {
                usedQuestions.Add(newQ);

                var shuffledQ = new Question 
                { 
                    Text = newQ.Text, 
                    Difficulty = newQ.Difficulty 
                };
                
                string correctOption = newQ.Options[newQ.CorrectIndex];
                var newOptions = newQ.Options.OrderBy(x => rng.Next()).ToArray();
                shuffledQ.Options = newOptions;
                shuffledQ.CorrectIndex = Array.IndexOf(newOptions, correctOption);

                gameQuestions[CurrentLevel] = shuffledQ;
            }
        }
    }
}

