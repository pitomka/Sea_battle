using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static battle_ship.all_form.battle_form;

namespace battle_ship.logic
{
    public class drawing_grid
    {
        private const int GridSize = 12;
        private const int CellSize = 35;
        private State_Ship[,] playerGrid = new State_Ship[GridSize, GridSize];
        public void GridDrawing(Graphics graphics)
        {
            for (int row = 0; row < GridSize; row++)
            {
                for (int column = 0; column < GridSize; column++)
                {
                    Rectangle rectangle = new Rectangle(column * CellSize, row * CellSize, CellSize, CellSize); // x, y, width, height

                    switch (playerGrid[row, column])
                    {
                        case State_Ship.ship:
                            graphics.FillRectangle(Brushes.SteelBlue, rectangle);
                            break;

                        case State_Ship.miss:
                            int dotSize = 8;
                            int offset = (CellSize - dotSize) / 2;
                            graphics.FillEllipse(Brushes.Black, rectangle.X + offset, rectangle.Y + offset, dotSize, dotSize);
                            break;

                        case State_Ship.hit:
                            graphics.FillRectangle(Brushes.LightCoral, rectangle);
                            using (Pen hitPen = new Pen(Color.DarkRed, 3))
                            {
                                graphics.DrawLine(hitPen, rectangle.Left + 4, rectangle.Top + 4, rectangle.Right - 4, rectangle.Bottom - 4);
                                graphics.DrawLine(hitPen, rectangle.Right - 4, rectangle.Top + 4, rectangle.Left + 4, rectangle.Bottom - 4);
                            }
                            break;
                    }

                    graphics.DrawRectangle(Pens.Gray, rectangle);

                }
            }
        }
    }
}
