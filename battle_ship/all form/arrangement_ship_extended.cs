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
    public partial class arrangement_ship_extended : Form
    {
        public arrangement_ship_extended()
        {
            InitializeComponent();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            drawing_grid draw = new drawing_grid(17, 25);
            draw.GridDrawing(e.Graphics);
        }
    }
}
