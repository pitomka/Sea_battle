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
        private State_Ship[,] playerGrid;

        public drawing_grid(int GridSize = 12, int cellsize = 35)
        {
            _GridSize = GridSize;
            playerGrid = new State_Ship[_GridSize, _GridSize];
            _CellSize = cellsize;
        }
        


        public void GridDrawing(Graphics graphics)
        {
            for (int row = 0; row < _GridSize; row++)
            {
                for (int column = 0; column < _GridSize; column++)
                {
                    Rectangle rectangle = new Rectangle(column * _CellSize, row * _CellSize, _CellSize, _CellSize); // x, y, width, height

                    switch (playerGrid[row, column])
                    {
                        case State_Ship.ship:
                            graphics.FillRectangle(Brushes.SteelBlue, rectangle);
                            break;

                        case State_Ship.miss:
                            int dotSize = 8;
                            int offset = (_CellSize - dotSize) / 2;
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

        public void Capture_outside(PictureBox pictureBox1, MouseEventArgs eventMouse)
        {
            int column = eventMouse.X / _CellSize;
            int row = eventMouse.Y / _CellSize;

            if (column < 0 || column >= _GridSize || row < 0 || row >= _GridSize)
                return;

            if (playerGrid[row, column] == State_Ship.none)
            {
                playerGrid[row, column] = State_Ship.hit;
            } 
            else if (playerGrid[row, column] == State_Ship.none)
            {
                playerGrid[row, column] = State_Ship.hit;
            }

            pictureBox1.Invalidate();
        }
    }
}
