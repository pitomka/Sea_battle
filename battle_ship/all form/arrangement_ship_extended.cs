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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace battle_ship.all_form
{
    public partial class arrangement_ship_extended : Form
    {
        private Random rand = new Random();    
        replace_ship replace = new replace_ship();
        CentralizedImage center = new CentralizedImage();
        public int[,] playerGrid = new int[17, 17];
        private int SizeCell = 30;
        private int GridSize = 17;
        private int previewRow = -1;
        private int previewColumn = -1;
        private int previewLength = 0;
        private bool previewHorizontal = true;
        private bool previewCanPlace = false;
        public arrangement_ship_extended()
        {
            InitializeComponent();
            pictureBox1.AllowDrop = true;
            Music music = new Music();
            music.Play("assets/MusicFon.wav");
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            drawing_grid draw = new drawing_grid(GridSize, SizeCell, "img/ManImg.png");
            draw.GridDrawing(e.Graphics, playerGrid);

            if (previewRow < 0 || previewColumn < 0) return;

            Color highlightColor = previewCanPlace 
                ? Color.FromArgb(120, Color.LimeGreen) 
                : Color.FromArgb(120, Color.Red);

            SolidBrush brush = new SolidBrush(highlightColor);

            for (int i = 0; i < previewLength; i++)
            {
                int row = previewHorizontal ? previewRow : previewRow + i;
                int column = previewHorizontal ? previewColumn + i : previewColumn;

                // Сама подсветка
                if (row >= 0 && row < GridSize && column >= 0 && column < GridSize)
                {
                    e.Graphics.FillRectangle(brush, column * SizeCell, row * SizeCell, SizeCell, SizeCell);
                }
            }
        }

        private void pictureBox1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(PictureBox)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void pictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            place_ship place = new place_ship();

            PictureBox ship = (PictureBox)e.Data.GetData(typeof(PictureBox));
            int SizeCellShip = Convert.ToInt32(ship.Tag);
            bool isHorizontal = ship.Width >= ship.Height;

            Point clientPoint = pictureBox1.PointToClient(new Point(e.X, e.Y));

            int column = clientPoint.X / SizeCell;
            int row = clientPoint.Y / SizeCell;

            if (place.CanPlaceShip(row, column, SizeCellShip, playerGrid, GridSize, isHorizontal))
            {
                place.PlaceShip(row, column, SizeCellShip, playerGrid, isHorizontal);

                ship.Parent = pictureBox1;
                int shipLength = Convert.ToInt32(ship.Tag);
                center.CenterImage(ship, column, row, shipLength, isHorizontal, SizeCell);
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }

            previewRow = -1;
            previewColumn = -1;
            pictureBox1.Invalidate();
        }

        private void pictureBox1_DragOver(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(PictureBox))) return;

            e.Effect = DragDropEffects.Move;

            PictureBox ship = (PictureBox)e.Data.GetData(typeof(PictureBox));
            int SizeCellShip = Convert.ToInt32(ship.Tag);
            bool isHorizontal = ship.Width >= ship.Height;

            Point clientPoint = pictureBox1.PointToClient(new Point(e.X, e.Y));
            int column = clientPoint.X / SizeCell;
            int row = clientPoint.Y / SizeCell;


            if (row != previewRow || column != previewColumn)
            {
                previewRow = row;
                previewColumn = column;
                previewLength = SizeCellShip;
                previewHorizontal = isHorizontal;

                place_ship place = new place_ship();

                previewCanPlace = place.CanPlaceShip(previewRow, previewColumn, previewLength, playerGrid, GridSize, previewHorizontal);

                pictureBox1.Invalidate();
            }
        }

        private void pictureBox1_DragLeave(object sender, EventArgs e)
        {
            // Сброс
            previewRow = -1;
            previewColumn = -1;
            pictureBox1.Invalidate();
        }

        private void Ship4_1_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship3_1_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship3_2_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship2_1_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship2_2_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship2_3_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship1_1_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship1_2_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship1_3_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship1_4_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void Ship5_1_MouseDown(object sender, MouseEventArgs e)
        {
            PictureBox ship = sender as PictureBox;
            replace.PlaceShip(sender, pictureBox1, e, playerGrid, SizeCell);
            if (e.Button == MouseButtons.Right)
            {
                rotate rotate = new rotate();
                rotate.ShipRotate(ship, Convert.ToInt32(ship.Tag), SizeCell, playerGrid, pictureBox1);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Array.Clear(playerGrid, 0, playerGrid.Length);


            PictureBox[] ships = { Ship5_1, Ship4_1, Ship3_1, Ship3_2, Ship2_1, Ship2_2, Ship2_3, Ship1_1, Ship1_2, Ship1_3, Ship1_4 };

            place_ship place = new place_ship();

            foreach (PictureBox ship in ships)
            {
                int length = Convert.ToInt32(ship.Tag);
                bool placed = false;

                while (!placed)
                {

                    bool isHorizontal = rand.Next(2) == 0;

                    int row = 0;
                    if (isHorizontal)
                    {
                        row = rand.Next(0, GridSize);
                    } else
                    {
                        row = rand.Next(0, GridSize - length + 1);
                    }

                    int column = 0;
                    if(isHorizontal)
                    {
                        column = rand.Next(0, GridSize - length + 1);
                    } else
                    {
                        column = rand.Next(0, GridSize);
                    }

                    if (place.CanPlaceShip(row, column, length, playerGrid, GridSize, isHorizontal))
                    {
                        place.PlaceShip(row, column, length, playerGrid, isHorizontal);

                        bool currentHorizontal = ship.Width >= ship.Height;
                        if (currentHorizontal != isHorizontal)
                        {
                            int temp = ship.Width;
                            ship.Width = ship.Height;
                            ship.Height = temp;
                            ship.Image?.RotateFlip(RotateFlipType.Rotate90FlipNone);
                        }

                        ship.Parent = pictureBox1;
                        int shipLength = Convert.ToInt32(ship.Tag);
                        center.CenterImage(ship, column, row, shipLength, isHorizontal, SizeCell);

                        placed = true;
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PictureBox[] ships = { Ship5_1, Ship4_1, Ship3_1, Ship3_2, Ship2_1, Ship2_2, Ship2_3, Ship1_1, Ship1_2, Ship1_3, Ship1_4 };
            foreach (PictureBox ship in ships)
            {
                if (ship.Parent != pictureBox1)
                {
                    MessageBox.Show("Расставьте все корабли перед началом боя", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            battle_form_extended battle_extended = new battle_form_extended(ships, playerGrid);
            this.Visible = false;
            battle_extended.ShowDialog();
            this.Close();

            Music music = new Music();
            music.Play("assets/MusicFon.wav");
        }
    }
}
