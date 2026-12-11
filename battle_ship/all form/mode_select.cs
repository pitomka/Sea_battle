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
    public partial class mode_select : Form
    {
        public mode_select()
        {
            InitializeComponent();
            Music music = new Music();
            music.Play("assets/MusicFon.wav");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            arrangement_ship arrangement = new arrangement_ship();
            this.Visible = false;
            arrangement.ShowDialog();
            this.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            arrangement_ship_extended arrangement = new arrangement_ship_extended();
            this.Visible = false;
            arrangement.ShowDialog();
            this.Visible = true;
        }
    }
}
