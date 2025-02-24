namespace SimpleSnakeGame
{
    partial class SnakeGame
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
            pbCavcas = new PictureBox();
            lblScore = new Label();
            label2 = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            lblGameOver = new Label();
            lblHighScore = new Label();
            ((System.ComponentModel.ISupportInitialize)pbCavcas).BeginInit();
            SuspendLayout();
            // 
            // pbCavcas
            // 
            pbCavcas.BackColor = Color.LightBlue;
            pbCavcas.Location = new Point(12, 21);
            pbCavcas.Name = "pbCavcas";
            pbCavcas.Size = new Size(613, 550);
            pbCavcas.TabIndex = 0;
            pbCavcas.TabStop = false;
            pbCavcas.Paint += pbCavcas_Paint;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblScore.Location = new Point(670, 117);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(159, 46);
            lblScore.TabIndex = 1;
            lblScore.Text = "Score : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(814, 21);
            label2.Name = "label2";
            label2.Size = new Size(0, 46);
            label2.TabIndex = 2;
            // 
            // lblGameOver
            // 
            lblGameOver.AutoSize = true;
            lblGameOver.BackColor = Color.Gray;
            lblGameOver.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGameOver.ForeColor = Color.Black;
            lblGameOver.Location = new Point(76, 71);
            lblGameOver.Name = "lblGameOver";
            lblGameOver.Size = new Size(126, 46);
            lblGameOver.TabIndex = 3;
            lblGameOver.Text = "label1";
            lblGameOver.Visible = false;
            // 
            // lblHighScore
            // 
            lblHighScore.AutoSize = true;
            lblHighScore.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHighScore.Location = new Point(670, 32);
            lblHighScore.Name = "lblHighScore";
            lblHighScore.Size = new Size(305, 46);
            lblHighScore.TabIndex = 4;
            lblHighScore.Text = "Highest Score : ";
            // 
            // SnakeGame
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1097, 637);
            Controls.Add(lblHighScore);
            Controls.Add(lblGameOver);
            Controls.Add(label2);
            Controls.Add(lblScore);
            Controls.Add(pbCavcas);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "SnakeGame";
            Text = "Snake game";
            KeyDown += SnakeGame_KeyDown;
            KeyUp += SnakeGame_KeyUp;
            ((System.ComponentModel.ISupportInitialize)pbCavcas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbCavcas;
        private Label lblScore;
        private Label label2;
        private System.Windows.Forms.Timer gameTimer;
        private Label lblGameOver;
        private Label lblHighScore;
    }
}
