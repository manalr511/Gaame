namespace Game
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.myPlayer = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.myPlayer)).BeginInit();
            this.SuspendLayout();
            // 
            // myPlayer
            // 
            this.myPlayer.BackColor = System.Drawing.Color.Transparent;
            this.myPlayer.Image = global::Game.Properties.Resources.spaceship;
            this.myPlayer.Location = new System.Drawing.Point(410, 480);
            this.myPlayer.Name = "myPlayer";
            this.myPlayer.Size = new System.Drawing.Size(80, 80);
            this.myPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.myPlayer.TabIndex = 0;
            this.myPlayer.TabStop = false;
            this.myPlayer.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 15;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = global::Game.Properties.Resources.background;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.myPlayer);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Space Shooter";
            ((System.ComponentModel.ISupportInitialize)(this.myPlayer)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox myPlayer;
        private System.Windows.Forms.Timer timer1;
    }
}
