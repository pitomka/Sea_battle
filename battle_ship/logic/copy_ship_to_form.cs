using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class copy_ship_to_form
    {
        /// <summary>
        /// переносит корабли с формы расстановки на форму боя
        /// </summary>
        public void CopyShip(PictureBox[] ships, PictureBox pictureBox, int CellSize, int[,] playerGrid, int gridSize, List<PictureBox> createdShips)
        {
            if (ships == null || playerGrid == null || CellSize <= 0) return;

            DrawHitPicture drawHit = new DrawHitPicture();

            foreach (PictureBox Ship in ships)
            {
                int deckCount = Convert.ToInt32(Ship.Tag);
                bool isHorizontal = Ship.Width >= Ship.Height;

                int padding = 2;
                int w = isHorizontal ? deckCount * CellSize - padding : CellSize - padding;
                int h = isHorizontal ? CellSize - padding : deckCount * CellSize - padding;
                int x = Ship.Location.X + padding / 2;
                int y = Ship.Location.Y + padding / 2;

                PictureBox newShip = new PictureBox
                {
                    Image = Ship.Image,
                    Location = new Point(x, y),
                    Size = new Size(w, h),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent,
                    Parent = pictureBox,
                    Tag = Ship.Tag
                };

                newShip.Paint += (s, e) =>
                {
                    var pb = (PictureBox)s;
                    DrawHitPicture draw = new DrawHitPicture();
                    drawHit.PictureHit(e.Graphics, playerGrid, pb.Location.X, pb.Location.Y,
                                       pb.Width, pb.Height, CellSize, gridSize);
                };

                createdShips.Add(newShip);
            }
        }
    }
}
