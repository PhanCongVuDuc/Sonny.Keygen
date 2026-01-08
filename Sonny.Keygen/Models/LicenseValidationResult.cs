namespace Sonny.Keygen.Models ;

/// <summary>
/// Result of license validation (online or offline)
/// </summary>
public class LicenseValidationResult
{
    public bool IsValid { get ; set ; }
    public string? Error { get ; set ; }
    public DateTime? Created { get ; set ; }
    public DateTime? Expiry { get ; set ; }
}
