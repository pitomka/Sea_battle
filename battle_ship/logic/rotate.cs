using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class rotate
    {
        public void ShipRotate(PictureBox ship, int SizeShip, int cellSize, int[,] grid, PictureBox pictureBox)
        {
            if (SizeShip == 1) return;

            bool wasHorizontal = ship.Width >= ship.Height;
            bool willBeHorizontal = !wasHorizontal;

            if (ship.Parent == pictureBox)
            {
                int col = ship.Location.X / cellSize;
                int row = ship.Location.Y / cellSize;
                int size = grid.GetLength(0);

                for (int i = 0; i < SizeShip; i++)
                {
                    int r = wasHorizontal ? row : row + i;
                    int c = wasHorizontal ? col + i : col;

                    if (r >= 0 && r < size && c >= 0 && c < size)
                    {
                        grid[r, c] = 0;
                    }
                }

                place_ship place = new place_ship();
                if (!place.CanPlaceShip(row, col, SizeShip, grid, size, willBeHorizontal))
                {
                    for (int i = 0; i < SizeShip; i++)
                    {
                        int r = wasHorizontal ? row : row + i;
                        int c = wasHorizontal ? col + i : col;

                        if (r >= 0 && r < size && c >= 0 && c < size)
                        {
                            grid[r, c] = 1;
                        }
                    }
                    return;
                }

                place.PlaceShip(row, col, SizeShip, grid, willBeHorizontal);
            }

            int temp = ship.Width;
            ship.Width = ship.Height;
            ship.Height = temp;

            if (ship.Image != null)
            {
                ship.Image.RotateFlip(wasHorizontal ? RotateFlipType.Rotate90FlipNone : RotateFlipType.Rotate270FlipNone);
                ship.Invalidate();
            }
        }
    }
}
