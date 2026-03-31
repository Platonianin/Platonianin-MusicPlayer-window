namespace Platonianin_MusicPlayer_window
{
    partial class Form1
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
            Tracklist = new ListBox();
            Playbtn = new Button();
            Pausebtn = new Button();
            Stopbtn = new Button();
            Track = new Label();
            SuspendLayout();
            // 
            // Tracklist
            // 
            Tracklist.FormattingEnabled = true;
            Tracklist.ItemHeight = 15;
            Tracklist.Location = new Point(246, 132);
            Tracklist.Name = "Tracklist";
            Tracklist.Size = new Size(286, 139);
            Tracklist.TabIndex = 0;
            // 
            // Playbtn
            // 
            Playbtn.Location = new Point(207, 301);
            Playbtn.Name = "Playbtn";
            Playbtn.Size = new Size(104, 54);
            Playbtn.TabIndex = 1;
            Playbtn.Text = "Play";
            Playbtn.UseVisualStyleBackColor = true;
            // 
            // Pausebtn
            // 
            Pausebtn.Location = new Point(335, 301);
            Pausebtn.Name = "Pausebtn";
            Pausebtn.Size = new Size(112, 54);
            Pausebtn.TabIndex = 2;
            Pausebtn.Text = "Pause";
            Pausebtn.UseVisualStyleBackColor = true;
            // 
            // Stopbtn
            // 
            Stopbtn.Location = new Point(472, 301);
            Stopbtn.Name = "Stopbtn";
            Stopbtn.Size = new Size(97, 54);
            Stopbtn.TabIndex = 3;
            Stopbtn.Text = "Stop";
            Stopbtn.UseVisualStyleBackColor = true;
            // 
            // Track
            // 
            Track.AutoSize = true;
            Track.Location = new Point(357, 80);
            Track.Name = "Track";
            Track.Size = new Size(57, 15);
            Track.TabIndex = 4;
            Track.Text = "Now play";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Track);
            Controls.Add(Stopbtn);
            Controls.Add(Pausebtn);
            Controls.Add(Playbtn);
            Controls.Add(Tracklist);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox Tracklist;
        private Button Playbtn;
        private Button Pausebtn;
        private Button Stopbtn;
        private Label Track;
    }
}
