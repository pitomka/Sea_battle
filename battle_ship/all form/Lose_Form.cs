using battle_ship.logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.all_form
{
    public partial class Lose_Form : Form
    {
        public Lose_Form()
        {
            InitializeComponent();
            Music music = new Music();
            music.PlayOnce("assets/lose_music.wav");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
