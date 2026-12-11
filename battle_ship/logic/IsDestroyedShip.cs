using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class IsDestroyedShip
    {
        public bool IsDestroyed(int[,] playerGrid, int row, int column, int SizeCell, out PictureBox destroyedBox, List<PictureBox> enemyShipBoxes)
        {
            destroyedBox = null;

            foreach (var box in enemyShipBoxes)
            {
                int length = Convert.ToInt32(box.Tag);
                bool isHoriz = box.Width >= box.Height;

                int c0 = box.Location.X / SizeCell;
                int r0 = box.Location.Y / SizeCell;
                int c1 = isHoriz ? c0 + length - 1 : c0;
                int r1 = isHoriz ? r0 : r0 + length - 1;

                if (row < r0 || row > r1 || column < c0 || column > c1) continue;

                // Проверяем все клетки корабля
                for (int r = r0; r <= r1; r++)
                {
                    for (int c = c0; c <= c1; c++)
                    {
                        if (playerGrid[r, c] != 3)
                            return false;
                    }
                }

                destroyedBox = box;
                return true;
            }

            return false;
        }
    }
}
