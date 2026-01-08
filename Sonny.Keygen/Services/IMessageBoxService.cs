namespace Sonny.Keygen.Services ;

/// <summary>
/// Interface for displaying message boxes
/// Allows easy replacement of message box library
/// </summary>
public interface IMessageBoxService
{
    /// <summary>
    /// Show error message box
    /// </summary>
    void ShowError(string message) ;

    /// <summary>
    /// Show information message box
    /// </summary>
    void ShowInformation(string message) ;

    /// <summary>
    /// Show warning message box
    /// </summary>
    void ShowWarning(string message) ;
}
