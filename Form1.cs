using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Game
{
    public partial class formscore : Form
    {
        public formscore()
        {
            InitializeComponent();
        }
        int score;
        Random random = new Random();

        private void Form1_Load(object sender, EventArgs e)
        {
            buttontime.Start();
            for (int i = 0; i < 81; i++)
            {
                Button button = new Button();
                button.BackColor = Color.LightGray;
                button.ForeColor = Color.Black;
                button.Size = new Size(50, 50);
                button.Width = 50;
                button.Height = 50;
                button.Text = i.ToString();
                gamemenu.Controls.Add(button);

            }
        }

        private void buttontime_Tick(object sender, EventArgs e)
        {
            int index = random.Next(0, 81);
            foreach (var a in gamemenu.Controls)
            {
                Button btn = a as Button;
                if (btn.Text == random.ToString())
                {
                    btn.BackColor = Color.Red;
                    btn.ForeColor = Color.White;
                    score++;
                    btn.Click += new EventHandler(btn_Click);
                }
                else
                {
                    btn.BackColor = Color.LightGray;
                    btn.ForeColor = Color.Black;
                }
            }
        }
        void btn_Click(object sender, EventArgs e)
        {
            Button clickedButton = new Button();
            if (clickedButton.BackColor == Color.Red)
            {
                score++;
            }
            else
            {
                score--;
            }
            this.Text = "Score: " + score.ToString();
        }
    }
}
