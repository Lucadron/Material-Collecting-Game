using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Game.Library.Enum;
using Game.Library.Interface;
namespace Game.Library.Concrete
{
    public class Oyun : IOyun
    {
        #region Fields
        private readonly Timer _timer = new Timer { Interval = 1000 };
        private TimeSpan _passingTime;
        #endregion
        public bool IsPlaying { get; private set; }

        public TimeSpan PassingTime => _passingTime;

        public Oyun()
        {
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _passingTime = _passingTime.Add(TimeSpan.FromSeconds(1));
        }

        public void MoveCollector(Direction direction)
        {
            throw new NotImplementedException();
        }

        public void Pause()
        {
            IsPlaying = false;
            _timer.Stop();
        }

        public void Start()
        {
            if (IsPlaying) return;
            
            IsPlaying = true;
             _timer.Start();
        }

        public void Stop()
        {
            IsPlaying = false;
            _timer.Stop();
            _passingTime = TimeSpan.Zero;
        }
    }
}
