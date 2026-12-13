using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.all_form
{
    public class CentralizedImage
    {
        private const int ShipPadding = 2;

        /// <summary>
        /// ставит картинку корабля точно по центру клетки
        /// </summary>
        public void CenterImage(PictureBox ship, int column, int row, int length, bool isHorizontal, int SizeCell)
        {
            int w = isHorizontal ? length * SizeCell - ShipPadding : SizeCell - ShipPadding;
            int h = isHorizontal ? SizeCell - ShipPadding : length * SizeCell - ShipPadding;
            int x = column * SizeCell + ShipPadding / 2;
            int y = row * SizeCell + ShipPadding / 2;

            ship.Location = new Point(x, y);
            ship.Size = new Size(w, h);
        }
    }
}
