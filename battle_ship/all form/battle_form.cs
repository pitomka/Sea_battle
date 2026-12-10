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
    public partial class battle_form : Form
    {
        public drawing_grid draw = new drawing_grid(12, 35);
        public battle_form(PictureBox[] placedShips)
        {
            InitializeComponent();

            copy_ship_to_form copy = new copy_ship_to_form();
            copy.CopyShip(placedShips, pictureBox1, 35);
        }

        

        public battle_form()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics);
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics);
        }
    }
}
