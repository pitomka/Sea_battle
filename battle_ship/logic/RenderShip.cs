using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class RenderShip
    {
        public void ReRender(PictureBox pictureBox)
        {
            foreach (Control contrl in pictureBox.Controls)
                if (contrl is PictureBox pb) pb.Invalidate();
        }
    }
}
