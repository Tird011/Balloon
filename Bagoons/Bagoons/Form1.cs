using System.Media;
using System.Numerics;

namespace Bagoons
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int score;
        void Game()
        {
            if (Dart.Bounds.IntersectsWith(b_1.Bounds))
            {
                b_1.Top = 400;
                score += 5;
                lbl_score.Text = "Score :" + score;
                Dart.Image = Properties.Resources.pop;
            }
            if (Dart.Bounds.IntersectsWith(b_2.Bounds))
            {
                b_2.Top = 400;
                score += 5;
                lbl_score.Text = "Score :" + score;
                Dart.Image = Properties.Resources.pop;
            }
            if (Dart.Bounds.IntersectsWith(b_3.Bounds))
            {
                b_3.Top = 400;
                score += 5;
                lbl_score.Text = "Score :" + score;
                Dart.Image = Properties.Resources.pop;
            }
        }

        void Balloon()
        {
            Random rnd = new Random();
            int x, y, z;
            if (b_1.Top < 20)
            {
                b_1.Top = 300;
                x = rnd.Next(200, 600);
                b_1.Location = new Point(x, 500);
            }
            if (b_2.Top < 20)
            {
                b_2.Top = 300;
                y = rnd.Next(200, 600);
                b_2.Location = new Point(y, 500);
            }
            if (b_3.Top < 20)
            {
                b_3.Top = 300;
                z = rnd.Next(200, 600);
                b_3.Location = new Point(z, 500);
            }
            else
            {
                b_1.Top -= 5;
                b_2.Top -= 8;
                b_3.Top -= 10;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        void Shoot()
        {
            Dart.Left += 100;
            if (Dart.Left > 600)
            {
                Player.Image = Properties.Resources.hold;
                Dart.Image = Properties.Resources.dart;
                Dart.Top = Player.Top + 35;
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                Dart.Left = Player.Left;
                Player.Image = Properties.Resources.held;
            }

            if (e.KeyCode == Keys.Up)
            {
                if (Player.Top > 50)
                {
                    Player.Top -= 5;
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                if (Player.Top < 200)
                {
                    Player.Top += 5;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Shoot();
            Balloon();
            Game();
        }

        private void Player_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
