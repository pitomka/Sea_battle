using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static battle_ship.logic.Setting;

namespace battle_ship.logic
{
    public class Bot
    {
        private static readonly Random random = new Random();
        private readonly ShootingShip shoot = new ShootingShip();


        /// <summary>
        /// Задает в настройках уровень сложности(по умолчанию легко)
        /// </summary>
        /// <param name="playerGrid">Масив кораблей игрока</param>
        public void ShootBot(int[,] playerGrid)
        {
            switch (GameSettings.CurrentDifficulty)
            {
                case Difficulty.Easy:
                    BotEasy(playerGrid);
                    break;
                case Difficulty.Medium:
                    BotMedium(playerGrid);
                    break;
                case Difficulty.Hard:
                    BotHard(playerGrid);
                    break;
            }
        }

        /// <summary>
        /// В зависимости от текущей настройки, 
        /// бот вызывает один из трех алгоритмов и получает координаты клетки корабля
        /// </summary>
        /// <param name="playerGrid">Масив кораблей игрока</param>
        /// <param name="onShotMade">Вспомогательный метод</param>
        /// <param name="delayMs">время задержки</param>
        /// <returns>Возвращает перерисовку сетки</returns>
        public async Task ShootBot(int[,] playerGrid, Action onShotMade, int delayMs,
                           drawing_grid draw, PictureBox playerBoard,
                           List<PictureBox> playerShipBoxes, int cellSize,
                           int[,] enemyGrid, List<PictureBox> playerMines)
        {
            bool hit = true;

            while (hit && HasRemainingShips(playerGrid))
            {
                await Task.Delay(delayMs);

                Point? target = null;

                switch (GameSettings.CurrentDifficulty)
                {
                    case Difficulty.Easy:
                        target = BotEasy(playerGrid);
                        break;
                    case Difficulty.Medium:
                        target = BotMedium(playerGrid);
                        break;
                    case Difficulty.Hard:
                        target = BotHard(playerGrid);
                        break;
                }

                if (!target.HasValue) break;

                int row = target.Value.Y;
                int col = target.Value.X;

                int beforeValue = playerGrid[row, col];

                if (beforeValue == 4)
                {
                    SoundPlayer boomSound = new SoundPlayer("assets/HitShip.wav");
                    boomSound.Play();

                    playerGrid[row, col] = 3;

                    var mine = playerMines.FirstOrDefault(m => m.Location.X / cellSize == col && m.Location.Y / cellSize == row);
                    if (mine != null) 
                    { 
                        mine.Visible = false;
                    } 


                    onShotMade.Invoke();
                    hit = false;

                    continue;
                }
                    hit = shoot.ShootShip(playerGrid, row, col);

                if (beforeValue == 0)
                {
                    draw.AddMissAnimation("assets/Man.gif", row, col, playerBoard);
                }

                if (beforeValue == 1 && hit)
                {
                    IsDestroyedShip destroyed = new IsDestroyedShip();
                    if (destroyed.IsDestroyed(playerGrid, row, col, cellSize, out PictureBox destroyedBox, playerShipBoxes, out List<Point> shipCells))
                    {
                        if (destroyedBox != null)
                        {
                            destroyedBox.Visible = true;
                            destroyedBox.Refresh();
                        }
                        draw.AddDestroyedShip(shipCells);
                    }
                }
                onShotMade?.Invoke();
            }
        }


        /// <summary>
        /// Проверка на не подбитые корабли
        /// </summary>
        /// <param name="grid">Масив кораблей игрока</param>
        /// <returns>Возвращает правда ли на клетке стоит корабль</returns>
        private bool HasRemainingShips(int[,] grid)
        {
            int size = grid.GetLength(0);
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (grid[r, c] == 1) return true;
                }
            }
            return false;
        }


        /// <summary>
        /// Логика стрельбы легкого бота: стреляет рандомно
        /// </summary>
        /// <param name="playerGrid">Масив кораблей игрока</param>
        /// <returns>Возвращает координату</returns>
        private Point? BotEasy(int[,] playerGrid)
        {
            var available = GetAvailableCells(playerGrid);
            if (available.Count == 0) return null;

            return available[random.Next(available.Count)];
        }

        /// <summary>
        /// Логика стрельбы среднего бота: стреляет рандомно, но если находит корабль стреляет именно по нему
        /// </summary>
        /// <param name="playerGrid">Масив кораблей игрока</param>
        /// <returns>Возврщает координату корабля</returns>
        private Point? BotMedium(int[,] playerGrid)
        {
            Point? finishTarget = GetTargetToFinishShip(playerGrid);
            if (finishTarget.HasValue)
            {
                return finishTarget.Value;
            }

            return BotEasy(playerGrid);
        }

        /// <summary>
        /// Логика трудного бота: стреляет рандомно, имеет шанс узнать где стоит корабль и стреляет по нему
        /// </summary>
        /// <param name="playerGrid">Масив кораблей игрока</param>
        /// <returns>Возврщает координату корабля и рисует</returns>
        private Point? BotHard(int[,] playerGrid)
        {
            Point? finishTarget = GetTargetToFinishShip(playerGrid);
            if (finishTarget.HasValue)
            {
                return finishTarget.Value;
            }

            var available = GetAvailableCells(playerGrid);
            if (available.Count == 0) return null;

            var shipCells = GetRemainingShipCells(playerGrid);
            if (shipCells.Count > 0 && random.Next(100) < 10) // шанс найти корабль
            {
                return shipCells[random.Next(shipCells.Count)];
            }

            var checkerCells = GetCheckerboardCells(available);
            var pool = checkerCells.Count > 0 ? checkerCells : available;
            return pool[random.Next(pool.Count)];
        }


        /// <summary>
        /// ищет, куда боту выстрелить, чтобы добить уже подбитый,
        /// но ещё не потопленный корабль
        /// </summary>
        /// <param name="grid">Масив кораблей игрока</param>
        /// <returns>Возвращает координату корабля если попал или ничего</returns>
        private Point? GetTargetToFinishShip(int[,] grid)
        {
            int size = grid.GetLength(0);
            List<Point> damagedCells = new List<Point>();

            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (grid[r, c] == 3)
                    {
                        damagedCells.Add(new Point(c, r));
                    }
                }
            }

            if (damagedCells.Count == 0) return null;

            // массивы смещений по направлениям (вверх, вниз, влево и вправо)
            int[] dRow = { -1, 1, 0, 0 };
            int[] dCol = { 0, 0, -1, 1 };

            foreach (var cell in damagedCells)
            {
                bool hasHorizontalNeighbor =
                    (cell.X > 0 && grid[cell.Y, cell.X - 1] == 3) ||
                    (cell.X < size - 1 && grid[cell.Y, cell.X + 1] == 3);

                if (hasHorizontalNeighbor)
                {
                    if (cell.X > 0 && IsUnshot(grid[cell.Y, cell.X - 1])) return new Point(cell.X - 1, cell.Y);
                    if (cell.X < size - 1 && IsUnshot(grid[cell.Y, cell.X + 1])) return new Point(cell.X + 1, cell.Y);
                }

                bool hasVerticalNeighbor = (cell.Y > 0 && grid[cell.Y - 1, cell.X] == 3) || (cell.Y < size - 1 && grid[cell.Y + 1, cell.X] == 3);

                if (hasVerticalNeighbor)
                {
                    if (cell.Y > 0 && IsUnshot(grid[cell.Y - 1, cell.X])) return new Point(cell.X, cell.Y - 1);
                    if (cell.Y < size - 1 && IsUnshot(grid[cell.Y + 1, cell.X])) return new Point(cell.X, cell.Y + 1);
                }
            }

            foreach (var cell in damagedCells)
            {
                List<Point> neighbors = new List<Point>();
                for (int i = 0; i < 4; i++)
                {
                    int nr = cell.Y + dRow[i];
                    int nc = cell.X + dCol[i];
                    if (nr >= 0 && nr < size && nc >= 0 && nc < size && IsUnshot(grid[nr, nc]))
                    {
                        neighbors.Add(new Point(nc, nr));
                    }
                }
                if (neighbors.Count > 0)
                {
                    return neighbors[random.Next(neighbors.Count)];
                }
            }

            return null;
        }

        /// <summary>
        /// Проверка можно ли стрелять в эту клетку
        /// </summary>
        private bool IsUnshot(int cellValue) => cellValue == 0 || cellValue == 1 || cellValue == 4;

        /// <summary>
        /// собирает список всех координат, куда бот ещё может выстрелить
        /// </summary>
        private List<Point> GetAvailableCells(int[,] grid)
        {
            int size = grid.GetLength(0);
            List<Point> list = new List<Point>();
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (IsUnshot(grid[r, c])) list.Add(new Point(c, r));
            return list;
        }


        /// <summary>
        /// собирает координаты всех целых клеток кораблей на поле
        /// </summary>
        private List<Point> GetRemainingShipCells(int[,] grid)
        {
            int size = grid.GetLength(0);
            List<Point> list = new List<Point>();
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    if (grid[r, c] == 1) list.Add(new Point(c, r));
            return list;
        }

        /// <summary>
        /// фильтрует список доступных клеток, оставляя только
        /// шахматный порядок
        /// </summary>
        private List<Point> GetCheckerboardCells(List<Point> available)
        {
            List<Point> checker = new List<Point>();
            foreach (var p in available)
                if ((p.X + p.Y) % 2 == 0)
                {
                    checker.Add(p);
                }
            return checker;
        }
    }
}
