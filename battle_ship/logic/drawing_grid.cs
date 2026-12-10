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

        public drawing_grid(int GridSize, int cellsize)
        {
            _GridSize = GridSize;
            _CellSize = cellsize;
        }
        
        public void GridDrawing(Graphics graphics)
        {
            for (int row = 0; row < _GridSize; row++)
            {
                for (int column = 0; column < _GridSize; column++)
                {
                    Rectangle rectangle = new Rectangle(column * _CellSize, row * _CellSize, _CellSize, _CellSize); // x, y, width, height

                    graphics.DrawRectangle(Pens.Gray, rectangle);

                }
            }
        }
    }
}
