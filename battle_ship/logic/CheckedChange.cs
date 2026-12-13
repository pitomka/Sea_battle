using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static battle_ship.logic.Setting;

namespace battle_ship.logic
{
    public class CheckedChange
    {
        /// <summary>
        /// логика переключателей для выбора сложности игры
        /// </summary>
        public void Checked_CheckBox(object sender, EventArgs e, CheckBox checkBoxEasy, CheckBox checkBoxMedium, CheckBox checkBoxHard)
        {
            CheckBox clicked = sender as CheckBox;
            if (clicked == null) return;

            if (clicked.Checked)
            {
                if (clicked == checkBoxEasy)
                {
                    checkBoxMedium.Checked = false;
                    checkBoxHard.Checked = false;
                    GameSettings.CurrentDifficulty = Difficulty.Easy;
                }
                else if (clicked == checkBoxMedium)
                {
                    checkBoxEasy.Checked = false;
                    checkBoxHard.Checked = false;
                    GameSettings.CurrentDifficulty = Difficulty.Medium;
                }
                else if (clicked == checkBoxHard)
                {
                    checkBoxEasy.Checked = false;
                    checkBoxMedium.Checked = false;
                    GameSettings.CurrentDifficulty = Difficulty.Hard;
                }
            }
            else if (!checkBoxEasy.Checked && !checkBoxMedium.Checked && !checkBoxHard.Checked)
            {
                clicked.Checked = true;
            }
        }
    }
}
