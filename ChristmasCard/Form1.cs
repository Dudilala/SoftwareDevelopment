using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChristmasCard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
  
        SoundPlayer player = new SoundPlayer("C:\\Users\\PCK213\\Desktop\\music\\alliwant4xmasisyou.wav");
   
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            pictureBox1.Visible = true;
            player.Play();
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            player.Stop();
            timer1.Stop();
        }

        int speed = 10;
        int speed1 = -10;
        private void timer1_Tick(object sender, EventArgs e)
        {
            button1.Left += speed;
            if (button1.Right >= ClientSize.Width || button1.Left <= 0)
            {
                speed = -speed;
            }

            button2.Left += speed1;
            if (button2.Right>= ClientSize.Width || button2.Left <= 0)
            {
                speed1 = -speed1;
            }
        }
    }
}
