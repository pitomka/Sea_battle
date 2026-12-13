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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace battle_ship.all_form
{
    public partial class battle_form : Form
    {
        public Bot bot = new Bot();
        public ShootingShip shoot = new ShootingShip();
        public IsDestroyedShip destroyed = new IsDestroyedShip();
        public drawing_grid drawPlayer = new drawing_grid(12, 35, "img/ManImg.png");
        public drawing_grid drawEnemy = new drawing_grid(12, 35, "img/ManImg.png");
        private bool isBotTurn = false;
        private bool gameOver = false;
        private int gridSize = 12;
        private int SizeCell = 35;
        private List<PictureBox> enemyShipBoxes = new List<PictureBox>();
        private List<PictureBox> playerMines = new List<PictureBox>();
        private List<PictureBox> enemyMines = new List<PictureBox>();
        private int[,] enemyGrid = new int[12, 12];
        private int[,] _playerGrid;
        private List<PictureBox> playerShipBoxes = new List<PictureBox>();
        public battle_form(PictureBox[] placedShips, int[,] playerGrid)
        {
            InitializeComponent();

            Music music = new Music();
            music.Stop();

            _playerGrid = playerGrid;

            copy_ship_to_form copy = new copy_ship_to_form();
            copy.CopyShip(placedShips, pictureBox1, 35, playerGrid, gridSize, playerShipBoxes);

            GenerateShip generateShip = new GenerateShip();
            generateShip.Generate_to_standartFrom(pictureBox2, enemyGrid, enemyShipBoxes);
        }
        public battle_form()
        {
            InitializeComponent();           
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            drawPlayer.GridDrawing(e.Graphics, _playerGrid);
        }

        private void pictureBox2_Paint(object sender, PaintEventArgs e)
        {
            drawEnemy.GridDrawing(e.Graphics, enemyGrid);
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
                if (destroyed.IsDestroyed(enemyGrid, row, column, SizeCell, out PictureBox destroyedBox, enemyShipBoxes, out List<Point> shipCells))
                {
                    destroyedBox.Visible = true;
                    destroyedBox.Refresh();

                    drawEnemy.AddDestroyedShip(shipCells);
                }
            }
            RenderShip render = new RenderShip();
            pictureBox2.Invalidate();
            render.ReRender(pictureBox2);

            WinLose winlose = new WinLose();
            if (winlose.FullDestroyed(enemyGrid))
            {
                gameOver = true;
                Win_Form win = new Win_Form();
                win.ShowDialog();
                this.Close();
            }

            if (BotMove == 0)
            {
                drawEnemy.AddMissAnimation("assets/Man.gif", row, column, pictureBox2);
                isBotTurn = true;
                pictureBox2.Enabled = false;

                try
                {
                    await bot.ShootBot(_playerGrid, () =>
                    {
                        if (this.IsDisposed || pictureBox1.IsDisposed) return;
                        pictureBox1.Invalidate();
                        render.ReRender(pictureBox1);
                    }, 1000, drawPlayer, pictureBox1, playerShipBoxes, SizeCell, enemyGrid, playerMines);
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
                Lose_Form lose = new Lose_Form();
                lose.ShowDialog();
                this.Close();
            }
        }
    }
}
