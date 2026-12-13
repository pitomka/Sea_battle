using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class IsDestroyedShip
    {
        /// <summary>
        /// роверяет, потоплен ли корабль целиком, в который только что попали
        /// </summary>
        public bool IsDestroyed(int[,] grid, int row, int column, int SizeCell,
                        out PictureBox destroyedBox, List<PictureBox> enemyShipBoxes,
                        out List<Point> shipCells)
        {
            destroyedBox = null;
            shipCells = new List<Point>();

            foreach (var box in enemyShipBoxes)
            {
                int length = Convert.ToInt32(box.Tag);
                bool isHoriz = box.Width >= box.Height;

                int c0 = box.Location.X / SizeCell;
                int r0 = box.Location.Y / SizeCell;
                int c1 = isHoriz ? c0 + length - 1 : c0;
                int r1 = isHoriz ? r0 : r0 + length - 1;

                if (row < r0 || row > r1 || column < c0 || column > c1) continue;

                bool isFullyDestroyed = true;

                for (int r = r0; r <= r1; r++)
                {
                    for (int c = c0; c <= c1; c++)
                    {
                        if (grid[r, c] != 3)
                        {
                            isFullyDestroyed = false;
                            break;
                        }
                    }
                    if (!isFullyDestroyed) break;
                }

                if (isFullyDestroyed)
                {
                    destroyedBox = box;

                    for (int r = r0; r <= r1; r++)
                    {
                        for (int c = c0; c <= c1; c++)
                        {
                            shipCells.Add(new Point(c, r));
                        }
                    }
                    return true;
                }
            }
            return false;
        }
    }
}
