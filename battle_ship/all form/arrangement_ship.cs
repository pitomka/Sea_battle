using battle_ship.logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.all_form
{
    public partial class arrangement_ship : Form
    {
        public int[,] playerGrid = new int[12, 12];
        private int previewRow = -1;
        private int previewColumn = -1;
        private int previewLength = 0;
        private bool previewHorizontal = true;
        private bool previewCanPlace = false;

        public arrangement_ship()
        {
            InitializeComponent();
            pictureBox1.AllowDrop = true;
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            drawing_grid draw = new drawing_grid();
            draw.GridDrawing(e.Graphics);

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
                if (row >= 0 && row < 12 && column >= 0 && column < 12)
                {
                    e.Graphics.FillRectangle(brush, column * 35, row * 35, 35, 35);
                }
            }
        }

        private void Ship4_1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                PictureBox ship = sender as PictureBox;

                if (ship.Parent == pictureBox1)
                {
                    int oldColumn = ship.Location.X / 35;
                    int oldRow = ship.Location.Y / 35;
                    int SizeCellShip = Convert.ToInt32(ship.Tag);
                    bool isHorizontal = ship.Width >= ship.Height;

                    place_ship place = new place_ship();
                    place.RemoveShip(oldRow, oldColumn, SizeCellShip, playerGrid, isHorizontal);
                }

                DragDropEffects result = ship.DoDragDrop(ship, DragDropEffects.Move);

                if (ship.Parent == pictureBox1 && result == DragDropEffects.None)
                {
                    int oldColumn = ship.Location.X / 35;
                    int oldRow = ship.Location.Y / 35;
                    int SizeCellShip = Convert.ToInt32(ship.Tag);
                    bool isHorizontal = ship.Width >= ship.Height;

                    place_ship place = new place_ship();
                    place.PlaceShip(oldRow, oldColumn, SizeCellShip, playerGrid, isHorizontal);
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

            int column = clientPoint.X / 35; // 35 - рзамер клетки в пикселях
            int row = clientPoint.Y / 35;

            if (place.CanPlaceShip(row, column, SizeCellShip, playerGrid, 12, isHorizontal))
            {
                place.PlaceShip(row, column, SizeCellShip, playerGrid, isHorizontal);

                ship.Parent = pictureBox1;
                ship.Location = new Point(column * 35, row * 35);
                e.Effect = DragDropEffects.Move;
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
            int col = clientPoint.X / 35;
            int row = clientPoint.Y / 35;


            if (row != previewRow || col != previewColumn)
            {
                previewRow = row;
                previewColumn = col;
                previewLength = SizeCellShip;
                previewHorizontal = isHorizontal;

                place_ship place = new place_ship();

                previewCanPlace = place.CanPlaceShip(previewRow, previewColumn, previewLength, playerGrid, 12, previewHorizontal);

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


    }
}
