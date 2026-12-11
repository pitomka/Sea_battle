using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace battle_ship.logic
{
    public class GifAnimated
    {
        private Image _gif;
        private FrameDimension _dimension;
        private int _frameCount;
        private int _currentFrame;
        private Timer _timer;

        public int Row { get; private set; }
        public int Column { get; private set; }
        public bool IsPlaying { get; private set; }

        public GifAnimated(string filePath, int row, int column, int cellSize)
        {
            Row = row;
            Column = column;

            try
            {
                _gif = Image.FromFile(filePath);
                _dimension = new FrameDimension(_gif.FrameDimensionsList[0]);
                _frameCount = _gif.GetFrameCount(_dimension);
                _currentFrame = 0;

                if (_frameCount > 1)
                {
                    _timer = new Timer();
                    _timer.Interval = 10;
                    _timer.Tick += (s, e) =>
                    {
                        _currentFrame++;
                        if (_currentFrame >= _frameCount)
                        {
                            _currentFrame = _frameCount - 1;
                            _timer.Stop();
                            IsPlaying = false;
                        }
                        else
                        {
                            _gif.SelectActiveFrame(_dimension, _currentFrame);
                        }

                        if (ParentControl != null && !ParentControl.IsDisposed)
                            ParentControl.Invalidate();
                    };
                }
            }
            catch
            {

            }
        }

        public Control ParentControl { get; set; }

        public void Start()
        {
            IsPlaying = true;
            if (_timer != null && _frameCount > 1)
                _timer.Start();
        }

        public void Draw(Graphics g, int cellSize)
        {
            if (_gif == null) return;
            int x = Column * cellSize;
            int y = Row * cellSize;
            g.DrawImage(_gif, new Rectangle(x, y, cellSize, cellSize));
        }
    }
}
