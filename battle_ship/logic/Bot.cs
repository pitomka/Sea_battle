using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace battle_ship.logic
{
    public class Bot
    {
        public void ShootBot(int[,] playerGrid)
        {
            Random random = new Random();
            int gridSize = playerGrid.GetLength(0);
            bool hit = true;

            while (hit)
            {
                List<Point> availableCells = new List<Point>();
                for (int r = 0; r < gridSize; r++)
                {
                    for (int c = 0; c < gridSize; c++)
                    {
                        if (playerGrid[r, c] == 0 || playerGrid[r, c] == 1)
                        {
                            availableCells.Add(new Point(c, r));
                        }
                    }
                }

                if (availableCells.Count == 0) break;

                Point target = availableCells[random.Next(availableCells.Count)];

                ShootingShip shoot = new ShootingShip();
                hit = shoot.ShootShip(playerGrid, target.Y, target.X);
            }
        }
    }
}
