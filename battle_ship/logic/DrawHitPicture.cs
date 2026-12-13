using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace battle_ship.logic
{
    public class DrawHitPicture
    {
        /// <summary>
        /// рисует красные крестики на изображении корабля
        /// </summary>
        public void PictureHit(Graphics graphics, int[,] grid, int shipX, int shipY, int shipWidth, int shipHeight, int CellSize, int GridSize)
        {
            int startCol = shipX / CellSize;
            int startRow = shipY / CellSize;
            int endCol = (shipX + shipWidth - 1) / CellSize;
            int endRow = (shipY + shipHeight - 1) / CellSize;

            for (int r = startRow; r <= endRow; r++)
            {
                for (int c = startCol; c <= endCol; c++)
                {
                    if (r >= 0 && r < GridSize && c >= 0 && c < GridSize && grid[r, c] == 3)
                    {
                        int localX = c * CellSize - shipX;
                        int localY = r * CellSize - shipY;

                        using (Pen RedPen = new Pen(Color.Red, 3))
                        {
                            graphics.DrawLine(RedPen, localX + 4, localY + 4, localX + CellSize - 4, localY + CellSize - 4);
                            graphics.DrawLine(RedPen, localX + CellSize - 4, localY + 4, localX + 4, localY + CellSize - 4);
                        }
                    }
                }
            }
        }
    }
}
