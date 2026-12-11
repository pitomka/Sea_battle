using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class GenerateShip
    {
        public void Generate_to_standartFrom(PictureBox pictureBox, int[,] enemyGrid, List<PictureBox> boxes)
        {
            Random rnd = new Random();
            place_ship place = new place_ship();
            HiddenShip hidden = new HiddenShip();

            var fleet = new (int length, Image img)[]
            {
                (4, Image.FromFile("img/ship4_1.png")),
                (3, Image.FromFile("img/ship3_1.png")), (3, Image.FromFile("img/ship3_2.png")),
                (2, Image.FromFile("img/ship2_1.png")), (2, Image.FromFile("img/ship2_1.png")), (2, Image.FromFile("img/ship2_2.png")),
                (1, Image.FromFile("img/ship1_1.png")), (1, Image.FromFile("img/ship1_1.png")), (1, Image.FromFile("img/ship1_1.png")), (1, Image.FromFile("img/ship1_1.png"))
            };

            foreach (var ship in fleet)
            {
                bool placed = false;
                while (!placed)
                {
                    int row = rnd.Next(0, 12);
                    int col = rnd.Next(0, 12);
                    bool isHorizontal = rnd.Next(0, 2) == 0;

                    if (place.CanPlaceShip(row, col, ship.length, enemyGrid, 12, isHorizontal))
                    {
                        place.PlaceShip(row, col, ship.length, enemyGrid, isHorizontal);

                        hidden.Hidden(row, col, ship.length, isHorizontal, ship.img, 35, pictureBox, boxes, enemyGrid, 12);
                        placed = true;
                    }
                }
            }
        }

        public void Generate_to_extendedForm(PictureBox pictureBox, int[,] enemyGrid, List<PictureBox> boxes)
        {
            Random rnd = new Random();
            place_ship place = new place_ship();
            HiddenShip hidden = new HiddenShip();

            var fleet = new (int length, Image img)[]
            {
                (5, Image.FromFile("img/ship5_1.png")),
                (4, Image.FromFile("img/ship4_1.png")),
                (3, Image.FromFile("img/ship3_1.png")), (3, Image.FromFile("img/ship3_2.png")),
                (2, Image.FromFile("img/ship2_1.png")), (2, Image.FromFile("img/ship2_1.png")), (2, Image.FromFile("img/ship2_2.png")),
                (1, Image.FromFile("img/ship1_1.png")), (1, Image.FromFile("img/ship1_1.png")), (1, Image.FromFile("img/ship1_1.png")), (1, Image.FromFile("img/ship1_1.png"))
            };

            foreach (var ship in fleet)
            {
                bool placed = false;
                while (!placed)
                {
                    int row = rnd.Next(0, 17);
                    int col = rnd.Next(0, 17);
                    bool isHorizontal = rnd.Next(0, 2) == 0;

                    if (place.CanPlaceShip(row, col, ship.length, enemyGrid, 17, isHorizontal))
                    {
                        place.PlaceShip(row, col, ship.length, enemyGrid, isHorizontal);

                        hidden.Hidden(row, col, ship.length, isHorizontal, ship.img, 30, pictureBox, boxes, enemyGrid, 17);
                        placed = true;
                    }
                }
            }
        }
    }
}
