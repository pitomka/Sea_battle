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

        /// <summary>
        /// создает и настраивает невидимые корабли для бота на сетке
        /// </summary>
        public void Hidden(int startRow, int startColumn, int length, bool isHorizontal, Image shipImage, int cellSize, PictureBox pictureBox, List<PictureBox> enemyShipBoxes, int[,] enemyGrid, int gridSize)
        {
            Image img = (Image)shipImage.Clone();
            if (!isHorizontal)
            {
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
            }

            int padding = 2;
            int w = isHorizontal ? length * cellSize - padding : cellSize - padding;
            int h = isHorizontal ? cellSize - padding : length * cellSize - padding;
            int x = startColumn * cellSize + padding / 2;
            int y = startRow * cellSize + padding / 2;

            PictureBox enemyShip = new PictureBox
            {
                Image = img,
                Location = new Point(x, y),
                Size = new Size(w, h),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Parent = pictureBox,
                Visible = false,
                Tag = length,
            };

            enemyShip.Paint += (s, e) =>
            {
                var pb = (PictureBox)s;
                DrawHitPicture drawHit = new DrawHitPicture();
                drawHit.PictureHit(e.Graphics, enemyGrid, pb.Location.X, pb.Location.Y,
                                   pb.Width, pb.Height, cellSize, gridSize);
            };

            enemyShipBoxes.Add(enemyShip);
        }
    }
}
