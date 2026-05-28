namespace Word_Scramble
{
    partial class IndexForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelScrambledWord = new Label();
            labelAttemptsText = new Label();
            labelAttemptsCount = new Label();
            labelGuessedText = new Label();
            labelGuessedCount = new Label();
            labelFailedText = new Label();
            textBoxInput = new TextBox();
            textBoxFailedAttempts = new TextBox();
            ButtonCheck = new Button();
            buttonSkip = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Arial", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.Location = new Point(150, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(267, 40);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Word Scramble";
           
            // 
            // labelScrambledWord
            // 
            labelScrambledWord.AutoSize = true;
            labelScrambledWord.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelScrambledWord.ForeColor = Color.Blue;
            labelScrambledWord.Location = new Point(150, 100);
            labelScrambledWord.Name = "labelScrambledWord";
            labelScrambledWord.Size = new Size(96, 33);
            labelScrambledWord.TabIndex = 1;
            labelScrambledWord.Text = "label1";
            // 
            // labelAttemptsText
            // 
            labelAttemptsText.AutoSize = true;
            labelAttemptsText.Font = new Font("Arial", 10F);
            labelAttemptsText.Location = new Point(30, 200);
            labelAttemptsText.Name = "labelAttemptsText";
            labelAttemptsText.Size = new Size(76, 19);
            labelAttemptsText.TabIndex = 2;
            labelAttemptsText.Text = "Attempts:";
            // 
            // labelAttemptsCount
            // 
            labelAttemptsCount.AutoSize = true;
            labelAttemptsCount.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAttemptsCount.Location = new Point(130, 200);
            labelAttemptsCount.Name = "labelAttemptsCount";
            labelAttemptsCount.Size = new Size(18, 19);
            labelAttemptsCount.TabIndex = 3;
            labelAttemptsCount.Text = "0";
            // 
            // labelGuessedText
            // 
            labelGuessedText.AutoSize = true;
            labelGuessedText.Font = new Font("Arial", 10F);
            labelGuessedText.Location = new Point(30, 240);
            labelGuessedText.Name = "labelGuessedText";
            labelGuessedText.Size = new Size(132, 19);
            labelGuessedText.TabIndex = 4;
            labelGuessedText.Text = "Guessed Words:";
            // 
            // labelGuessedCount
            // 
            labelGuessedCount.AutoSize = true;
            labelGuessedCount.Font = new Font("Arial", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelGuessedCount.Location = new Point(170, 240);
            labelGuessedCount.Name = "labelGuessedCount";
            labelGuessedCount.Size = new Size(18, 19);
            labelGuessedCount.TabIndex = 5;
            labelGuessedCount.Text = "0";
            // 
            // labelFailedText
            // 
            labelFailedText.AutoSize = true;
            labelFailedText.Font = new Font("Arial", 10F);
            labelFailedText.Location = new Point(30, 310);
            labelFailedText.Name = "labelFailedText";
            labelFailedText.Size = new Size(124, 19);
            labelFailedText.TabIndex = 6;
            labelFailedText.Text = "Failed Attempts:";
            // 
            // textBoxInput
            // 
            textBoxInput.Font = new Font("Arial", 12F);
            textBoxInput.Location = new Point(30, 150);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.Size = new Size(300, 30);
            textBoxInput.TabIndex = 1;
            // 
            // textBoxFailedAttempts
            // 
            textBoxFailedAttempts.BackColor = Color.WhiteSmoke;
            textBoxFailedAttempts.Location = new Point(30, 340);
            textBoxFailedAttempts.Multiline = true;
            textBoxFailedAttempts.Name = "textBoxFailedAttempts";
            textBoxFailedAttempts.ReadOnly = true;
            textBoxFailedAttempts.ScrollBars = ScrollBars.Vertical;
            textBoxFailedAttempts.Size = new Size(400, 120);
            textBoxFailedAttempts.TabIndex = 2;
            // 
            // ButtonCheck
            // 
            ButtonCheck.Font = new Font("Arial", 10F);
            ButtonCheck.Location = new Point(340, 148);
            ButtonCheck.Name = "ButtonCheck";
            ButtonCheck.Size = new Size(100, 35);
            ButtonCheck.TabIndex = 7;
            ButtonCheck.Text = "Check";
            ButtonCheck.UseVisualStyleBackColor = true;
            ButtonCheck.Click += this.buttonCheck_Click;
            // 
            // buttonSkip
            // 
            buttonSkip.Font = new Font("Arial", 10F);
            buttonSkip.Location = new Point(340, 193);
            buttonSkip.Name = "buttonSkip";
            buttonSkip.Size = new Size(100, 35);
            buttonSkip.TabIndex = 8;
            buttonSkip.Text = "Skip";
            buttonSkip.UseVisualStyleBackColor = true;
            buttonSkip.Click += this.buttonSkip_Click;
            // 
            // IndexForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 553);
            Controls.Add(buttonSkip);
            Controls.Add(ButtonCheck);
            Controls.Add(textBoxFailedAttempts);
            Controls.Add(textBoxInput);
            Controls.Add(labelFailedText);
            Controls.Add(labelGuessedCount);
            Controls.Add(labelGuessedText);
            Controls.Add(labelAttemptsCount);
            Controls.Add(labelAttemptsText);
            Controls.Add(labelScrambledWord);
            Controls.Add(labelTitle);
            MaximumSize = new Size(800, 900);
            MinimumSize = new Size(500, 600);
            Name = "IndexForm";
            Text = "Word Scramble";
            this.Load += new System.EventHandler(this.IndexForm_Load);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelScrambledWord;
        private Label labelAttemptsText;
        private Label labelAttemptsCount;
        private Label labelGuessedText;
        private Label labelGuessedCount;
        private Label labelFailedText;
        private TextBox textBoxInput;
        private TextBox textBoxFailedAttempts;
        private Button ButtonCheck;
        private Button buttonSkip;
    }
}
