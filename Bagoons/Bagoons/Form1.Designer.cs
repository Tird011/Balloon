namespace Bagoons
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
            components = new System.ComponentModel.Container();
            Player = new PictureBox();
            Dart = new PictureBox();
            pictureBox1 = new PictureBox();
            nigga = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            b_1 = new PictureBox();
            b_2 = new PictureBox();
            b_3 = new PictureBox();
            lbl_score = new Label();
            ((System.ComponentModel.ISupportInitialize)Player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Dart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nigga).BeginInit();
            ((System.ComponentModel.ISupportInitialize)b_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)b_2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)b_3).BeginInit();
            SuspendLayout();
            // 
            // Player
            // 
            Player.Image = Properties.Resources.hold;
            Player.Location = new Point(12, 122);
            Player.Name = "Player";
            Player.Size = new Size(105, 124);
            Player.SizeMode = PictureBoxSizeMode.AutoSize;
            Player.TabIndex = 0;
            Player.TabStop = false;
            Player.Click += Player_Click;
            // 
            // Dart
            // 
            Dart.Image = Properties.Resources.dart;
            Dart.Location = new Point(123, 164);
            Dart.Name = "Dart";
            Dart.Size = new Size(92, 15);
            Dart.SizeMode = PictureBoxSizeMode.StretchImage;
            Dart.TabIndex = 1;
            Dart.TabStop = false;
            Dart.Click += pictureBox2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ActiveCaptionText;
            pictureBox1.Location = new Point(-8, 303);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(697, 62);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // nigga
            // 
            nigga.BackColor = SystemColors.ActiveCaptionText;
            nigga.Location = new Point(-8, -20);
            nigga.Name = "nigga";
            nigga.Size = new Size(697, 62);
            nigga.TabIndex = 3;
            nigga.TabStop = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // b_1
            // 
            b_1.Image = Properties.Resources.balloon_1;
            b_1.Location = new Point(336, 201);
            b_1.Name = "b_1";
            b_1.Size = new Size(31, 45);
            b_1.SizeMode = PictureBoxSizeMode.AutoSize;
            b_1.TabIndex = 4;
            b_1.TabStop = false;
            b_1.Click += pictureBox3_Click;
            // 
            // b_2
            // 
            b_2.Image = Properties.Resources.balloon_2;
            b_2.Location = new Point(426, 201);
            b_2.Name = "b_2";
            b_2.Size = new Size(31, 45);
            b_2.SizeMode = PictureBoxSizeMode.AutoSize;
            b_2.TabIndex = 5;
            b_2.TabStop = false;
            // 
            // b_3
            // 
            b_3.Image = Properties.Resources.balloon_3;
            b_3.Location = new Point(513, 201);
            b_3.Name = "b_3";
            b_3.Size = new Size(31, 45);
            b_3.SizeMode = PictureBoxSizeMode.AutoSize;
            b_3.TabIndex = 6;
            b_3.TabStop = false;
            b_3.Click += pictureBox5_Click;
            // 
            // lbl_score
            // 
            lbl_score.AutoSize = true;
            lbl_score.BackColor = Color.Black;
            lbl_score.Font = new Font("STHupo", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lbl_score.ForeColor = Color.Lime;
            lbl_score.Location = new Point(271, 9);
            lbl_score.Name = "lbl_score";
            lbl_score.Size = new Size(125, 28);
            lbl_score.TabIndex = 7;
            lbl_score.Text = "Score : 0";
            lbl_score.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 353);
            Controls.Add(lbl_score);
            Controls.Add(nigga);
            Controls.Add(pictureBox1);
            Controls.Add(Dart);
            Controls.Add(Player);
            Controls.Add(b_3);
            Controls.Add(b_2);
            Controls.Add(b_1);
            Name = "Form1";
            Text = "Form1";
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)Player).EndInit();
            ((System.ComponentModel.ISupportInitialize)Dart).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nigga).EndInit();
            ((System.ComponentModel.ISupportInitialize)b_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)b_2).EndInit();
            ((System.ComponentModel.ISupportInitialize)b_3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Player;
        private PictureBox Dart;
        private PictureBox pictureBox1;
        private PictureBox nigga;
        private System.Windows.Forms.Timer timer1;
        private PictureBox b_1;
        private PictureBox b_2;
        private PictureBox b_3;
        private Label lbl_score;
    }
}
