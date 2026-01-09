using Sonny.Keygen.Services ;
using Sonny.Keygen.UI.Views ;

namespace Sonny.Keygen.Test.Net48
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow
    {
        public MainWindow()
        {
            var mainWindow = new LoginView() ;
            mainWindow.ShowDialog() ;

            InitializeComponent() ;
        }
    }
}
