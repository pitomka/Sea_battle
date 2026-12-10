using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class HiddenShip
    {
        public void Hidden(int startRow, int startColumn, int length, bool isHorizontal, Image shipImage, int cellSize, PictureBox pictureBox, List<PictureBox> enemyShipBoxes, int[,] enemyGrid, int gridSize)
        {
            Image img = (Image)shipImage.Clone();
            if (!isHorizontal)
            {
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
            }

            PictureBox enemyShip = new PictureBox
            {
                Image = img,
                Location = new Point(startColumn * cellSize, startRow * cellSize),
                Size = isHorizontal ? new Size(length * cellSize, cellSize) : new Size(cellSize, length * cellSize),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Parent = pictureBox,
                Visible = false
            };

            enemyShip.Paint += (s, e) =>
            {
                var pb = (PictureBox)s;
                DrawHitPicture drawHit = new DrawHitPicture();
                drawHit.PictureHit(e.Graphics, enemyGrid,
                                   pb.Location.X, pb.Location.Y,
                                   pb.Width, pb.Height,
                                   cellSize, gridSize);
            };


            enemyShipBoxes.Add(enemyShip);
        }
    }
}
