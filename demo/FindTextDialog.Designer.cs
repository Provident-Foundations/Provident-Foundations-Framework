namespace Provident.Foundations.Demo.UI
{
    partial class FindTextDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindTextDialog));
            FindWhatLabel = new Label();
            FindText = new TextBox();
            FindNextButton = new Button();
            CloseButton = new Button();
            DirectionBox = new GroupBox();
            DownOption = new RadioButton();
            UpOption = new RadioButton();
            MatchCaseCheck = new CheckBox();
            DirectionBox.SuspendLayout();
            SuspendLayout();
            // 
            // FindWhatLabel
            // 
            FindWhatLabel.AutoSize = true;
            FindWhatLabel.Location = new Point(10, 21);
            FindWhatLabel.Name = "FindWhatLabel";
            FindWhatLabel.Size = new Size(64, 15);
            FindWhatLabel.TabIndex = 0;
            FindWhatLabel.Text = "Fi&nd What:";
            // 
            // FindText
            // 
            FindText.Location = new Point(80, 18);
            FindText.Name = "FindText";
            FindText.Size = new Size(339, 26);
            FindText.TabIndex = 1;
            // 
            // FindNextButton
            // 
            FindNextButton.Location = new Point(425, 12);
            FindNextButton.Name = "FindNextButton";
            FindNextButton.Size = new Size(100, 32);
            FindNextButton.TabIndex = 2;
            FindNextButton.Text = "&Find Next";
            FindNextButton.UseVisualStyleBackColor = true;
            FindNextButton.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // CloseButton
            // 
            CloseButton.DialogResult = DialogResult.Cancel;
            CloseButton.Location = new Point(425, 50);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(100, 32);
            CloseButton.TabIndex = 3;
            CloseButton.Text = "Cancel";
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // DirectionBox
            // 
            DirectionBox.Controls.Add(DownOption);
            DirectionBox.Controls.Add(UpOption);
            DirectionBox.Location = new Point(261, 50);
            DirectionBox.Name = "DirectionBox";
            DirectionBox.Size = new Size(158, 60);
            DirectionBox.TabIndex = 4;
            DirectionBox.TabStop = false;
            DirectionBox.Text = "Direction:";
            // 
            // DownOption
            // 
            DownOption.AutoSize = true;
            DownOption.Checked = true;
            DownOption.Location = new Point(88, 37);
            DownOption.Name = "DownOption";
            DownOption.Size = new Size(59, 19);
            DownOption.TabIndex = 1;
            DownOption.TabStop = true;
            DownOption.Text = "&Down";
            DownOption.UseVisualStyleBackColor = false;
            DownOption.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // UpOption
            // 
            UpOption.AutoSize = true;
            UpOption.Location = new Point(39, 37);
            UpOption.Name = "UpOption";
            UpOption.Size = new Size(43, 19);
            UpOption.TabIndex = 0;
            UpOption.Text = "&Up";
            UpOption.UseVisualStyleBackColor = false;
            UpOption.VisualStylesMode = VisualStylesMode.Latest;
            // 
            // MatchCaseCheck
            // 
            MatchCaseCheck.AutoSize = true;
            MatchCaseCheck.Location = new Point(12, 91);
            MatchCaseCheck.Name = "MatchCaseCheck";
            MatchCaseCheck.Size = new Size(90, 19);
            MatchCaseCheck.TabIndex = 5;
            MatchCaseCheck.Text = "Match &Case";
            MatchCaseCheck.UseVisualStyleBackColor = true;
            // 
            // FindTextDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = CloseButton;
            ClientSize = new Size(532, 119);
            Controls.Add(MatchCaseCheck);
            Controls.Add(DirectionBox);
            Controls.Add(CloseButton);
            Controls.Add(FindNextButton);
            Controls.Add(FindText);
            Controls.Add(FindWhatLabel);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            FormRevealMode = FormRevealMode.Deferred;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FindTextDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Find";
            VisualStylesMode = VisualStylesMode.Latest;
            DirectionBox.ResumeLayout(false);
            DirectionBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label FindWhatLabel;
        private TextBox FindText;
        private Button FindNextButton;
        private Button CloseButton;
        private GroupBox DirectionBox;
        private RadioButton DownOption;
        private RadioButton UpOption;
        private CheckBox MatchCaseCheck;
    }
}