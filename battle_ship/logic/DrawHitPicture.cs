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
        public void PictureHit(Graphics graphics, int[,] grid, int shipX, int shipY, int shipWidth, int shipHeight, int _CellSize, int _GridSize)
        {
            int startCol = shipX / _CellSize;
            int startRow = shipY / _CellSize;
            int endCol = (shipX + shipWidth - 1) / _CellSize;
            int endRow = (shipY + shipHeight - 1) / _CellSize;

            for (int r = startRow; r <= endRow; r++)
            {
                for (int c = startCol; c <= endCol; c++)
                {
                    if (r >= 0 && r < _GridSize && c >= 0 && c < _GridSize && grid[r, c] == 3)
                    {
                        int localX = c * _CellSize - shipX;
                        int localY = r * _CellSize - shipY;

                        using (Pen RedPen = new Pen(Color.Red, 3))
                        {
                            graphics.DrawLine(RedPen, localX + 4, localY + 4, localX + _CellSize - 4, localY + _CellSize - 4);
                            graphics.DrawLine(RedPen, localX + _CellSize - 4, localY + 4, localX + 4, localY + _CellSize - 4);
                        }
                    }
                }
            }
        }
    }
}
