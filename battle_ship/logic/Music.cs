using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using static battle_ship.logic.Setting;

namespace battle_ship.logic
{
    public class Music
    {
        private static SoundPlayer _player;
        private static string _currentPath;

        public async void Play(string path, bool loop = true)
        {

            Stop();

            try
            {
                // Загружаем WAV в память и меняем громкость
                Stream adjustedStream = await Task.Run(() => AdjustVolume(path, GameSettings.Volume));

                _player = new SoundPlayer(adjustedStream);
                _player.Load();

                if (loop)
                    _player.PlayLooping();
                else
                    _player.Play();

                _currentPath = path;
            }
            catch
            {

            }
        }

        public void PlayOnce(string path)
        {
            Stop();

            try
            {
                _player = new SoundPlayer(path);
                _player.Load();
                _player.Play();
                _currentPath = path;
            }
            catch
            {

            }
        }

        public void Stop()
        {
            try 
            { 
                _player?.Stop();
            } catch 
            {

            }
            _player?.Dispose();
            _player = null;
            _currentPath = null;
        }

        /// <summary>
        /// программно изменяет громкость WAV-файла,
        /// умножая его звуковые данные на определенный коэффициент
        /// </summary>
        private static Stream AdjustVolume(string filePath, float volume)
        {
            if (volume >= 0.99f) return File.OpenRead(filePath);

            byte[] fileBytes = File.ReadAllBytes(filePath);

            int dataIndex = -1;
            for (int i = 0; i < fileBytes.Length - 4; i++)
            {
                if (fileBytes[i] == 'd' && fileBytes[i + 1] == 'a' &&
                    fileBytes[i + 2] == 't' && fileBytes[i + 3] == 'a')
                {
                    dataIndex = i + 8;
                    break;
                }
            }


            for (int i = dataIndex; i < fileBytes.Length - 1; i += 2)
            {
                short sample = BitConverter.ToInt16(fileBytes, i);

                sample = (short)(sample * volume);

                byte[] newBytes = BitConverter.GetBytes(sample);
                fileBytes[i] = newBytes[0];
                fileBytes[i + 1] = newBytes[1];
            }

            return new MemoryStream(fileBytes);
        }
    }
}
