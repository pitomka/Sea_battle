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
        }

        private void button1_Click(object sender, EventArgs e)
        {
            battle_form battle = new battle_form();
            this.Visible = false;
            battle.ShowDialog();
            this.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            battle_form_extended extended = new battle_form_extended();
            this.Visible = false;
            extended.ShowDialog();
            this.Visible = true;
        }
    }
}
