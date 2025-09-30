using System.Configuration;
using System.Data;
using System.Windows;
using WPF_Kepmeretezes_MVVM.Model;
using WPF_Kepmeretezes_MVVM.ViewModel;

namespace WPF_Kepmeretezes_MVVM
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        private MainWindow _mw;
        private IMGModel _model;
        private ImageViewModel _vm;

        public App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _model = new IMGModel();
            _vm = new ImageViewModel();
            _mw = new MainWindow();
            _mw.DataContext = _vm;
            _mw.Show();
        }
    }

}
