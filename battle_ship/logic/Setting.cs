using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace battle_ship.logic
{
    public class Setting
    {
        public enum Difficulty
        {
            Easy,
            Medium,
            Hard,
        }

        public static class GameSettings
        {
            public static Difficulty CurrentDifficulty { get; set; } = Difficulty.Easy;
            public static float Volume { get; set; } = 0.5f;
        }
    }
}
