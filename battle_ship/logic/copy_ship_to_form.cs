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
        public void CopyShip(PictureBox[] ships, PictureBox pictureBox, int CellSize, int[,] playerGrid, int gridSize)
        {
            foreach (PictureBox Ship in ships)
            {
                int deckCount = Convert.ToInt32(Ship.Tag);
                bool isHorizontal = Ship.Width >= Ship.Height;

                PictureBox newShip = new PictureBox
                {
                    Image = Ship.Image,
                    Location = Ship.Location,
                    Size = isHorizontal ? new Size(deckCount * CellSize, CellSize) : new Size(CellSize, deckCount * CellSize),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent,
                    Parent = pictureBox,
                };

                newShip.Paint += (s, e) =>
                {
                    var pb = (PictureBox)s;
                    DrawHitPicture drawHit = new DrawHitPicture();
                    drawHit.PictureHit(e.Graphics, playerGrid,
                                       pb.Location.X, pb.Location.Y,
                                       pb.Width, pb.Height, CellSize, gridSize);
                };
            }
        }
    }
}
