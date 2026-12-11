using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class ShootingShip
    {
        private static readonly SoundPlayer hitSound = new SoundPlayer("assets/HitShip.wav");
        private static readonly SoundPlayer missSound = new SoundPlayer("assets/Burst.wav");
        public bool ShootShip(int[,] playerGrid, int row, int column)
        {
            SoundPlay sound = new SoundPlay();
            int gridSize = playerGrid.GetLength(0);

            if (playerGrid[row, column] == 2 || playerGrid[row, column] == 3)
            {
                return false;
            }

            // Промах
            if (playerGrid[row, column] == 0)
            {
                playerGrid[row, column] = 2;
                sound.PlaySound(missSound);
                return false;
            }

            // Попал
            playerGrid[row, column] = 3;
            sound.PlaySound(hitSound);

            List<Point> shipCells = new List<Point>();
            Queue<Point> queue = new Queue<Point>();
            bool[,] visited = new bool[gridSize, gridSize];

            queue.Enqueue(new Point(column, row));
            visited[row, column] = true;
            bool isDestroyed = true;

            int[] dRow = { -1, 1, 0, 0 };
            int[] dCol = { 0, 0, -1, 1 };

            while (queue.Count > 0)
            {
                Point current = queue.Dequeue();
                shipCells.Add(current);

                if (playerGrid[current.Y, current.X] == 1)
                {
                    isDestroyed = false;
                }

                for (int i = 0; i < 4; i++)
                {
                    int nr = current.Y + dRow[i];
                    int nc = current.X + dCol[i];

                    if (nr >= 0 && nr < gridSize && nc >= 0 && nc < gridSize && !visited[nr, nc])
                    {
                        if (playerGrid[nr, nc] == 1 || playerGrid[nr, nc] == 3)
                        {
                            visited[nr, nc] = true;
                            queue.Enqueue(new Point(nc, nr));
                        }
                    }
                }
            }

            if (isDestroyed)
            {
                foreach (Point cell in shipCells)
                {
                    for (int r = Math.Max(0, cell.Y - 1); r <= Math.Min(gridSize - 1, cell.Y + 1); r++)
                    {
                        for (int c = Math.Max(0, cell.X - 1); c <= Math.Min(gridSize - 1, cell.X + 1); c++)
                        {
                            if (playerGrid[r, c] == 0)
                            {
                                playerGrid[r, c] = 2;
                            }
                        }
                    }
                }
            }

            return true;
        }
    }
}
