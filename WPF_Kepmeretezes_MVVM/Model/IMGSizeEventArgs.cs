using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_Kepmeretezes_MVVM.Model
{
    public class IMGSizeEventArgs : EventArgs
    {
        public int Width { get; }
        public int Height { get; }

        public IMGSizeEventArgs(int height, int wight)
        {
            Width = wight;
            Height = height;
        }
    }
}
