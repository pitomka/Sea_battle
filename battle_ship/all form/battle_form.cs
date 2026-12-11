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
        public Bot bot = new Bot();
        public ShootingShip shoot = new ShootingShip();
        public IsDestroyedShip destroyed = new IsDestroyedShip();
        public drawing_grid draw = new drawing_grid(12, 35);
        private bool isBotTurn = false;
        private bool gameOver = false;
        private int gridSize = 12;
        private int SizeCell = 35;
        private List<PictureBox> enemyShipBoxes = new List<PictureBox>();
        private int[,] enemyGrid = new int[12, 12];
        private int[,] _playerGrid;
        public battle_form(PictureBox[] placedShips, int[,] playerGrid)
        {
            InitializeComponent();

            _playerGrid = playerGrid;

            copy_ship_to_form copy = new copy_ship_to_form();
            copy.CopyShip(placedShips, pictureBox1, 35, playerGrid, gridSize);

            GenerateShip generateShip = new GenerateShip();
            generateShip.Generate_to_standartFrom(pictureBox2, enemyGrid, enemyShipBoxes);
        }
        public battle_form()
        {
            InitializeComponent();           
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics, _playerGrid);
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            draw.GridDrawing(e.Graphics, enemyGrid);
        }

        private async void pictureBox2_MouseClick(object sender, MouseEventArgs e)
        {
            if (gameOver) return;

            if (e.Button != MouseButtons.Left) return;


            int column = e.X / SizeCell;
            int row = e.Y / SizeCell;
            int gridSize = enemyGrid.GetLength(0);

            if (row < 0 || row >= gridSize || column < 0 || column >= gridSize) return;
            if (enemyGrid[row, column] == 2 || enemyGrid[row, column] == 3) return;

            int BotMove = enemyGrid[row, column];
            shoot.ShootShip(enemyGrid, row, column);

            if (BotMove == 1)
            {
                if (destroyed.IsDestroyed(enemyGrid, row, column, SizeCell, out PictureBox destroyedBox, enemyShipBoxes))
                {
                    destroyedBox.Visible = true;
                    destroyedBox.Refresh();
                }
            }

            RenderShip render = new RenderShip();
            pictureBox2.Invalidate();
            render.ReRender(pictureBox2);

            WinLose winlose = new WinLose();
            if (winlose.FullDestroyed(enemyGrid))
            {
                gameOver = true;
                MessageBox.Show("Вы победили! Флот противника уничтожен.", "Победа", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                Menu menu = new Menu();
                this.Visible = false;
                menu.ShowDialog();
                this.Visible = true;
                return;
            }

            if (BotMove == 0)
            {
                isBotTurn = true;
                pictureBox2.Enabled = false;

                try
                {
                    await bot.ShootBot(_playerGrid, () =>
                    {
                        if (this.IsDisposed || pictureBox1.IsDisposed) return;

                        pictureBox1.Invalidate();
                        render.ReRender(pictureBox1);
                    }, 1000);
                }
                finally
                {
                    if (!this.IsDisposed && !pictureBox2.IsDisposed)
                    {
                        pictureBox2.Enabled = true;
                        isBotTurn = false;
                    }
                }
            }

            if (this.IsDisposed || pictureBox1.IsDisposed) return;

            if (winlose.FullDestroyed(_playerGrid))
            {
                MessageBox.Show("Вы проиграли! Ваш флот уничтожен.", "Поражение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.Cancel;
                Menu menu = new Menu();
                this.Visible = false;
                menu.ShowDialog();
                this.Visible = true;
                return;
            }
        }
    }
}
