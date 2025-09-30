using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_Kepmeretezes_MVVM.Model
{
    public class IMGModel
    {

        private int _height;
        private int _width;

        public event EventHandler<IMGSizeEventArgs> SizeEventArgs;

        public IMGModel() 
        {
            _height = 100;
            _width = 100;
        }

        public void Def()
        {
            _width = 100;
            _height = 100;
            OnSizeChanged();
        }

        private void OnSizeChanged()
        {
            SizeEventArgs.Invoke(this, new IMGSizeEventArgs(_height, _width));
        }


        public void SetHeight(int value)
        {
            if (value >= 0 && value <= 500)
            {
                _height = value;
                OnSizeChanged();
            }
        }

        public void SetWidth(int value)
        {
            if (value >= 0 && value <= 500)
            {
                _width = value;
                OnSizeChanged();
            }
        }
    }
}
