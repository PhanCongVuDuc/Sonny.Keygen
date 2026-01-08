using System.Windows ;
using Sonny.Keygen.UI.Views ;

namespace Sonny.Keygen.Test ;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        var mainWindow = new LoginView() ;
        mainWindow.ShowDialog() ;

        InitializeComponent() ;
    }
}
