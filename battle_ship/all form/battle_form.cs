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
        ShootingShip shoot = new ShootingShip();
        public drawing_grid draw = new drawing_grid(12, 35);
        private List<PictureBox> enemyShipBoxes = new List<PictureBox>();
        private int[,] _playerGrid;
        public battle_form(PictureBox[] placedShips, int[,] playerGrid)
        {
            InitializeComponent();

            _playerGrid = playerGrid;

            copy_ship_to_form copy = new copy_ship_to_form();
            copy.CopyShip(placedShips, pictureBox1, 35);

            
        }

        

        public battle_form()
        {
            InitializeComponent();

            HiddenShip hidden = new HiddenShip();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics, _playerGrid);
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics, _playerGrid);
        }

        private void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            int column = e.X / 35;
            int row = e.Y / 35;

            shoot.ShootShip(_playerGrid, row, column);

            pictureBox2.Invalidate();
        }
    }
}
