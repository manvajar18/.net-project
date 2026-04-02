namespace KBCQuizApp
{
    partial class Form
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.btnOptionA = new System.Windows.Forms.Button();
            this.btnOptionB = new System.Windows.Forms.Button();
            this.btnOptionC = new System.Windows.Forms.Button();
            this.btnOptionD = new System.Windows.Forms.Button();
            this.lblPrizeMoney = new System.Windows.Forms.Label();
            this.lstLevels = new System.Windows.Forms.ListBox();
            this.btnFiftyFifty = new System.Windows.Forms.Button();
            this.btnAudiencePoll = new System.Windows.Forms.Button();
            this.btnPhoneFriend = new System.Windows.Forms.Button();
            this.btnFlipQuestion = new System.Windows.Forms.Button();
            this.lblTimer = new System.Windows.Forms.Label();
            this.btnRestart = new System.Windows.Forms.Button();
            this.questionTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();

            // Font & Colors
            System.Drawing.Font mainFont = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            System.Drawing.Font btnFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            
            // lblQuestion
            this.lblQuestion.Location = new System.Drawing.Point(50, 50);
            this.lblQuestion.Size = new System.Drawing.Size(700, 120);
            this.lblQuestion.Font = mainFont;
            this.lblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblQuestion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Options
            this.btnOptionA.Location = new System.Drawing.Point(50, 200);
            this.btnOptionA.Size = new System.Drawing.Size(330, 60);
            this.btnOptionA.Font = btnFont;

            this.btnOptionB.Location = new System.Drawing.Point(420, 200);
            this.btnOptionB.Size = new System.Drawing.Size(330, 60);
            this.btnOptionB.Font = btnFont;

            this.btnOptionC.Location = new System.Drawing.Point(50, 280);
            this.btnOptionC.Size = new System.Drawing.Size(330, 60);
            this.btnOptionC.Font = btnFont;

            this.btnOptionD.Location = new System.Drawing.Point(420, 280);
            this.btnOptionD.Size = new System.Drawing.Size(330, 60);
            this.btnOptionD.Font = btnFont;

            // Lifelines
            this.btnFiftyFifty.Location = new System.Drawing.Point(50, 380);
            this.btnFiftyFifty.Size = new System.Drawing.Size(150, 40);
            this.btnFiftyFifty.Text = "50:50";
            this.btnFiftyFifty.Font = btnFont;

            this.btnAudiencePoll.Location = new System.Drawing.Point(220, 380);
            this.btnAudiencePoll.Size = new System.Drawing.Size(150, 40);
            this.btnAudiencePoll.Text = "Audience";
            this.btnAudiencePoll.Font = btnFont;

            this.btnPhoneFriend.Location = new System.Drawing.Point(390, 380);
            this.btnPhoneFriend.Size = new System.Drawing.Size(150, 40);
            this.btnPhoneFriend.Text = "Phone a Friend";
            this.btnPhoneFriend.Font = btnFont;

            this.btnFlipQuestion.Location = new System.Drawing.Point(560, 380);
            this.btnFlipQuestion.Size = new System.Drawing.Size(150, 40);
            this.btnFlipQuestion.Text = "Flip Question";
            this.btnFlipQuestion.Font = btnFont;

            // Timer
            this.lblTimer.Location = new System.Drawing.Point(350, 9);
            this.lblTimer.Size = new System.Drawing.Size(100, 40);
            this.lblTimer.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTimer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTimer.ForeColor = System.Drawing.Color.Goldenrod;

            // Prize Money List
            this.lstLevels.Location = new System.Drawing.Point(800, 50);
            this.lstLevels.Size = new System.Drawing.Size(200, 380);
            this.lstLevels.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.lstLevels.RightToLeft = System.Windows.Forms.RightToLeft.No;

            // Current Prize
            this.lblPrizeMoney.Location = new System.Drawing.Point(800, 15);
            this.lblPrizeMoney.Size = new System.Drawing.Size(200, 30);
            this.lblPrizeMoney.Font = btnFont;
            this.lblPrizeMoney.Text = "Current: $0";

            // Restart
            this.btnRestart.Location = new System.Drawing.Point(50, 440);
            this.btnRestart.Size = new System.Drawing.Size(150, 40);
            this.btnRestart.Text = "Restart Game";
            this.btnRestart.Font = btnFont;

            // Form
            this.ClientSize = new System.Drawing.Size(1050, 520);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.btnOptionA);
            this.Controls.Add(this.btnOptionB);
            this.Controls.Add(this.btnOptionC);
            this.Controls.Add(this.btnOptionD);
            this.Controls.Add(this.btnFiftyFifty);
            this.Controls.Add(this.btnAudiencePoll);
            this.Controls.Add(this.btnPhoneFriend);
            this.Controls.Add(this.btnFlipQuestion);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lstLevels);
            this.Controls.Add(this.lblPrizeMoney);
            this.Controls.Add(this.btnRestart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form";
            this.Text = "Kaun Banega Crorepati";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnOptionA;
        private System.Windows.Forms.Button btnOptionB;
        private System.Windows.Forms.Button btnOptionC;
        private System.Windows.Forms.Button btnOptionD;
        private System.Windows.Forms.Label lblPrizeMoney;
        private System.Windows.Forms.ListBox lstLevels;
        private System.Windows.Forms.Button btnFiftyFifty;
        private System.Windows.Forms.Button btnAudiencePoll;
        private System.Windows.Forms.Button btnPhoneFriend;
        private System.Windows.Forms.Button btnFlipQuestion;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Timer questionTimer;
    }
}
