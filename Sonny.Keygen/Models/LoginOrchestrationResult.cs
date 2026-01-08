namespace Sonny.Keygen.Models ;

/// <summary>
/// Result of login orchestration process
/// </summary>
public class LoginOrchestrationResult
{
    public bool IsSuccess { get ; set ; }
    public string? Email { get ; set ; }
    public string? UserId { get ; set ; }
    public string? Error { get ; set ; }
    public bool ShowWelcomeMessage { get ; set ; }
}
