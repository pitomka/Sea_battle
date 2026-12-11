using battle_ship.all_form;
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

namespace battle_ship
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            Music music = new Music();
            music.Play("assets/MusicFon.wav");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mode_select select = new mode_select();
            this.Visible = false;
            select.ShowDialog();
            this.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Settings_Form settings = new Settings_Form();
            this.Visible = false;
            settings.ShowDialog();
            this.Visible = true;
        }
    }
}
