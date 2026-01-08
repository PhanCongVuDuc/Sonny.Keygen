namespace Sonny.Keygen.Models ;

/// <summary>
/// Result of auto-login process
/// </summary>
public class AutoLoginResult
{
    public bool IsSuccess { get ; set ; }
    public string? Email { get ; set ; }
    public string? UserId { get ; set ; }
    public bool IsOfflineLicense { get ; set ; }
    public LicenseInfo? LicenseInfo { get ; set ; }
}
