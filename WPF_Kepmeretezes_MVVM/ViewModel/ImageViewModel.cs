using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_Kepmeretezes_MVVM.Model;

namespace WPF_Kepmeretezes_MVVM.ViewModel
{
    public class ImageViewModel : ViewModelbase
    {
        private IMGModel _model;

        private int _height;
        private int _width;

        public int Height
        {
            get
            {
                return _height;
            }
            set
            {
                if (_height != value)
                {
                    _height = value;
                    _model.SetHeight(value);
                    OnPropertyChanged(nameof(Height));
                    OnPropertyChanged(nameof(SizeCategory));
                }
            }
        }


        public int Width
        {
            get
            {
                return _width;
            }
            set
            {
                if (_width != value)
                {
                    _width = value;
                    _model.SetWidth(value);
                    OnPropertyChanged(nameof(Width));
                    OnPropertyChanged(nameof(SizeCategory));
                }
            }
        }

        public string SizeCategory
        {
            get
            {
                if (Width <= 75 || Height <= 75)
                {
                    return "Very Small";
                }
                if (Width <= 150 || Height <= 150) 
                { 
                    return "Small"; 
                }
                if (Width <= 300 || Height <= 300)
                {
                    return "Medium";
                }
                if (Width <= 400 || Height <= 400)
                {
                    return "Large";
                }
                if (Width > 400 || Height > 400)
                {
                    return "Very Large";
                }
                return "Custom";
            }
        }

        public ImageViewModel()
        {
            _model = new IMGModel();
            _model.SizeEventArgs += _model_SizeEventArgs;

            Height = 100;
            Width = 100;

        }

        private void _model_SizeEventArgs(object? sender, IMGSizeEventArgs e)
        {
            _height = e.Height;
            _width = e.Width;

            OnPropertyChanged(nameof(Height));
            OnPropertyChanged(nameof(Width));
        }
    }
}
