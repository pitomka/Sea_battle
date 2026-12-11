using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Media;

namespace battle_ship.logic
{
    public class Music
    {
        private static SoundPlayer _player;
        private static string _currentPath;

        public void Play(string path, bool loop = true)
        {
            if (_currentPath == path && _player != null)
                return;

            Stop();

            try
            {
                _player = new SoundPlayer(path);
                _player.Load();
                if (loop)
                    _player.PlayLooping();
                else
                    _player.Play();
                _currentPath = path;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Music error: {ex.Message}");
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
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Music error: {ex.Message}");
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
    }
}
