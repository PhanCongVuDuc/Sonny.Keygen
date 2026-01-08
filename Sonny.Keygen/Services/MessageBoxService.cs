using System.Windows ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Default implementation of IMessageBoxService using System.Windows.MessageBox
/// </summary>
public class MessageBoxService : IMessageBoxService
{
    public void ShowError(string message) =>
        MessageBox.Show(message,
            "",
            MessageBoxButton.OK,
            MessageBoxImage.Error) ;

    public void ShowInformation(string message) =>
        MessageBox.Show(message,
            "",
            MessageBoxButton.OK,
            MessageBoxImage.Information) ;

    public void ShowWarning(string message) =>
        MessageBox.Show(message,
            "",
            MessageBoxButton.OK,
            MessageBoxImage.Warning) ;
}
