using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class replace_ship
    {
        /// <summary>
        /// логика перетаскивания кораблей
        /// </summary>
        public void PlaceShip(object sender, PictureBox pictureBox1, MouseEventArgs e, int[,] playerGrid, int SizeCell)
        {
            if (e.Button == MouseButtons.Left)
            {
                PictureBox ship = sender as PictureBox;

                if (ship.Parent == pictureBox1)
                {
                    int oldColumn = ship.Location.X / SizeCell;
                    int oldRow = ship.Location.Y / SizeCell;
                    int SizeCellShip = Convert.ToInt32(ship.Tag);
                    bool isHorizontal = ship.Width >= ship.Height;

                    place_ship place = new place_ship();
                    place.RemoveShip(oldRow, oldColumn, SizeCellShip, playerGrid, isHorizontal);
                }

                DragDropEffects result = ship.DoDragDrop(ship, DragDropEffects.Move);

                if (ship.Parent == pictureBox1 && result == DragDropEffects.None)
                {
                    int oldColumn = ship.Location.X / SizeCell;
                    int oldRow = ship.Location.Y / SizeCell;
                    int SizeCellShip = Convert.ToInt32(ship.Tag);
                    bool isHorizontal = ship.Width >= ship.Height;

                    place_ship place = new place_ship();
                    place.PlaceShip(oldRow, oldColumn, SizeCellShip, playerGrid, isHorizontal);
                }
            }
        }
    }
}
