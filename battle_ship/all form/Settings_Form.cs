using battle_ship.logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static battle_ship.logic.Setting;

namespace battle_ship
{
    public partial class Settings_Form : Form
    {
        CheckedChange change = new CheckedChange();
        public Settings_Form()
        {
            InitializeComponent();
            Music music = new Music();
            music.Play("assets/MusicFon.wav");

            trackBar1.Minimum = 0;
            trackBar1.Maximum = 10;
            trackBar1.Value = (int)(GameSettings.Volume * 10); // начальное значение
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            change.Checked_CheckBox(sender, e, checkBoxEasy, checkBoxMedium, checkBoxHard);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            change.Checked_CheckBox(sender, e, checkBoxEasy, checkBoxMedium, checkBoxHard);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            change.Checked_CheckBox(sender, e, checkBoxEasy, checkBoxMedium, checkBoxHard);
        }

        private void Settings_Form_Load(object sender, EventArgs e)
        {
            checkBoxEasy.Checked = GameSettings.CurrentDifficulty == Difficulty.Easy;
            checkBoxMedium.Checked = GameSettings.CurrentDifficulty == Difficulty.Medium;
            checkBoxHard.Checked = GameSettings.CurrentDifficulty == Difficulty.Hard;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GameSettings.Volume = trackBar1.Value / 10.0f;

            if (checkBoxEasy.Checked)
            {
                GameSettings.CurrentDifficulty = Difficulty.Easy;
            }
            else if (checkBoxMedium.Checked)
            {
                GameSettings.CurrentDifficulty = Difficulty.Medium;
            }
            else if (checkBoxHard.Checked)
            {
                GameSettings.CurrentDifficulty = Difficulty.Hard;
            } 

            Music music = new Music();
            music.Stop();
            music.Play("assets/MusicFon.wav");
            GameSettings.Save();

            this.Close();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            GameSettings.Volume = trackBar1.Value / 10.0f;
        }
    }
}
