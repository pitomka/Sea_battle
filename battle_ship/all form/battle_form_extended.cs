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
    public partial class battle_form_extended : Form
    {

        public drawing_grid draw = new drawing_grid(17, 30);
        private int gridSize = 17;
        private int[,] playerGrid;
        

        public battle_form_extended(PictureBox[] placedShips)
        {
            InitializeComponent();

            copy_ship_to_form copy = new copy_ship_to_form();
            copy.CopyShip(placedShips, pictureBox1, 30, playerGrid, gridSize);
        }

        private void pictureBox1_Paint_1(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics, playerGrid);
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics, playerGrid);
        }
    }
}
