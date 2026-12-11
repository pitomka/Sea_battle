using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace battle_ship.logic
{
    public class SoundPlay
    {
        public void PlaySound(SoundPlayer player)
        {
            try
            {
                player.Play();
            }
            catch
            {

            }
        }
    }
}
