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
            if (ships == null || playerGrid == null || CellSize <= 0) return;

            DrawHitPicture drawHit = new DrawHitPicture();

            foreach (PictureBox Ship in ships)
            {
                if (Ship == null) continue;

                int deckCount = 1;
                if (Ship.Tag != null)
                {
                    int convertedTag = Convert.ToInt32(Ship.Tag);
                    if (convertedTag > 0)
                    {
                        deckCount = convertedTag;
                    }
                }
                else
                {
                    deckCount = Math.Max(1, Math.Max(Ship.Width, Ship.Height) / CellSize);
                }

                bool isHorizontal = Ship.Width >= Ship.Height;

                // Сдвиг
                int col = (int)Math.Round((double)Ship.Location.X / CellSize);
                int row = (int)Math.Round((double)Ship.Location.Y / CellSize);

                if (isHorizontal && col + deckCount > gridSize) col = Math.Max(0, gridSize - deckCount);
                if (!isHorizontal && row + deckCount > gridSize) row = Math.Max(0, gridSize - deckCount);

                PictureBox newShip = new PictureBox
                {
                    Image = Ship.Image,
                    Location = new Point(col * CellSize, row * CellSize),
                    Size = isHorizontal ? new Size(deckCount * CellSize, CellSize) : new Size(CellSize, deckCount * CellSize),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    BackColor = Color.Transparent,
                    Parent = pictureBox,
                };

                newShip.Paint += (s, e) =>
                {
                    var pb = (PictureBox)s;
                    drawHit.PictureHit(e.Graphics, playerGrid,
                                       pb.Location.X, pb.Location.Y,
                                       pb.Width, pb.Height, CellSize, gridSize);
                };
            }
        }
    }
}
