using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static battle_ship.all_form.battle_form;

namespace battle_ship.logic
{
    public class drawing_grid
    {
        private readonly int _GridSize;
        private readonly int _CellSize;
        private Image _destroyedOverlay;
        public List<Point> DestroyedShipsCells = new List<Point>();

        public Image DestroyedShipImage = null;

        public List<Point> DestroyedShipsPerimeter = new List<Point>();

        private HashSet<Point> _shipsCells = new HashSet<Point>();

        private List<GifAnimated> _activeAnimations = new List<GifAnimated>();

        public drawing_grid(int GridSize, int cellsize, string destroyedImagePath)
        {
            _GridSize = GridSize;
            _CellSize = cellsize;

            DestroyedShipImage = Image.FromFile(destroyedImagePath);
        }

        /// <summary>
        /// анимирует гифку
        /// </summary>
        public void AddMissAnimation(string gifPath, int row, int column, Control parent)
        {
            if (_activeAnimations.Exists(a => a.Row == row && a.Column == column)) return;

            var anim = new GifAnimated(gifPath, row, column, _CellSize);
            anim.ParentControl = parent;
            _activeAnimations.Add(anim);
            anim.Start();
        }

        /// <summary>
        /// отрисовывает сетку и все объекты на ней
        /// </summary>
        public void GridDrawing(Graphics graphics, int[,] grid)
        {
            for (int row = 0; row < _GridSize; row++)
            {
                for (int column = 0; column < _GridSize; column++)
                {
                    int x = column * _CellSize;
                    int y = row * _CellSize;
                    Rectangle rectangle = new Rectangle(x, y, _CellSize, _CellSize);

                    graphics.DrawRectangle(Pens.Gray, rectangle);

                    if (grid != null)
                    {
                        if (grid[row, column] == 2)
                        {
                            using (SolidBrush brush = new SolidBrush(Color.FromArgb(60, Color.LightBlue)))
                                graphics.FillRectangle(brush, x + 1, y + 1, _CellSize - 1, _CellSize - 1);

                            var anim = _activeAnimations.Find(a => a.Row == row && a.Column == column);

                            if (anim != null)
                            {
                                anim.Draw(graphics, _CellSize);
                            }
                        }
                        else if (grid[row, column] == 3)
                        {
                            using (Pen redPen = new Pen(Color.Red, 3))
                            {
                                graphics.DrawLine(redPen, x + 4, y + 4, x + _CellSize - 4, y + _CellSize - 4);
                                graphics.DrawLine(redPen, x + _CellSize - 4, y + 4, x + 4, y + _CellSize - 4);
                            }
                        } else if (grid[row, column] == 4)
                        {

                        }
                    }

                    if (DestroyedShipsPerimeter.Contains(new Point(column, row)) && DestroyedShipImage != null)
                    {
                        int offset = 2;
                        graphics.DrawImage(DestroyedShipImage,
                            new Rectangle(
                                x + offset,
                                y + offset,
                                _CellSize - offset * 2,
                                _CellSize - offset * 2
                            ));
                    }
                }
            }
        }

        /// <summary>
        /// вычисляет, где именно нужно вызвать гифку
        /// </summary>
        public void AddDestroyedShip(List<Point> shipCells)
        {
            foreach (var cell in shipCells)
            {
                _shipsCells.Add(cell);

                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;

                        int r = cell.Y + dr;
                        int c = cell.X + dc;

                        // Проверка границ поля
                        if (r >= 0 && r < _GridSize && c >= 0 && c < _GridSize)
                        {
                            DestroyedShipsPerimeter.Add(new Point(c, r));
                        }
                    }
                }
            }

            foreach (var shipCell in _shipsCells)
            {
                DestroyedShipsPerimeter.Remove(shipCell);
            }
        }
    }
}
