using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;
using EZInput;

namespace Game
{
    public partial class Form1 : Form
    {
        List<PictureBox> fires = new List<PictureBox>();
        int fireWait = 0;

        Image fireImage;  

        public Form1()
        {
            InitializeComponent();

           
            Image bg = FindResourceImage("bg", "background");
            Image ship = FindResourceImage("ship");
            fireImage = FindResourceImage("bullet", "fire");

            if (bg != null)
            {
                this.BackgroundImage = bg;
            }
            this.BackgroundImageLayout = ImageLayout.Stretch;

            if (ship != null)
            {
                myPlayer.Image = ship;
            }
        }

      
        private Image FindResourceImage(params string[] keywords)
        {
            ResourceSet set = Properties.Resources.ResourceManager.GetResourceSet(
                CultureInfo.InvariantCulture, true, true);

            foreach (System.Collections.DictionaryEntry item in set)
            {
                string name = item.Key.ToString().ToLower();
                Image img = item.Value as Image;
                if (img == null) continue;

                foreach (string word in keywords)
                {
                    if (name.Contains(word))
                    {
                        return img;
                    }
                }
            }
            return null;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // ship's movement
            if (Keyboard.IsKeyPressed(Key.LeftArrow) && myPlayer.Left > 0)
            {
                myPlayer.Left -= 12;
            }

            if (Keyboard.IsKeyPressed(Key.RightArrow) && myPlayer.Right < this.ClientSize.Width)
            {
                myPlayer.Left += 12;
            }

            // bullets will come out by pressing space
            fireWait++;
            if (Keyboard.IsKeyPressed(Key.Space) && fireWait >= 10)
            {
                PictureBox fire = new PictureBox();
                fire.Image = fireImage;
                fire.Width = 24;
                fire.Height = 44;
                fire.SizeMode = PictureBoxSizeMode.StretchImage;
                fire.BackColor = Color.Transparent;
                fire.Left = myPlayer.Left + (myPlayer.Width / 2) - (fire.Width / 2);
                fire.Top = myPlayer.Top;

                fires.Add(fire);
                this.Controls.Add(fire);
                fireWait = 0;
            }

          
            foreach (PictureBox fire in fires.ToArray())
            {
                fire.Top -= 25;

                if (fire.Bottom < 0)
                {
                    fires.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
    }
}
