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

                for (int i = 0; i < SizeShip; i++)
                {
                    if (wasHorizontal) grid[row, col + i] = 0;
                    else grid[row + i, col] = 0;
                }

                place_ship place = new place_ship();
                if (!place.CanPlaceShip(row, col, SizeShip, grid, 35, willBeHorizontal))
                {
                    for (int i = 0; i < SizeShip; i++)
                    {
                        if (wasHorizontal)
                        { 
                            grid[row, col + i] = 1;
                        } 
                        else
                        {
                            grid[row + i, col] = 1;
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
