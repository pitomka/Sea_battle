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
        public enum State_Ship
        {
            none,
            ship,
            miss,
            hit
        }

        public drawing_grid draw = new drawing_grid();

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

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            draw.Capture_outside(pictureBox1, e);
        }

        private void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {
            draw.Capture_outside(pictureBox2, e);
        }
    }
}
