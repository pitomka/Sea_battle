using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace battle_ship.logic
{
    public class WinLose
    {
        /// <summary>
        /// проверяет полностью ли уничтожен флот на сетке
        /// </summary>
        public bool FullDestroyed(int[,] playerGrid)
        {
            int size = playerGrid.GetLength(0);
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (playerGrid[r, c] == 1)
                        return false;
                }
            }
            return true;
        }
    }
}
