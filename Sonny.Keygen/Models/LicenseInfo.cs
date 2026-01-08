namespace Sonny.Keygen.Models ;

public class LicenseInfo
{
    public string? LicenseId { get ; set ; }
    public string? LicenseKey { get ; set ; }
    public DateTime? Created { get ; set ; }
    public DateTime? Expiry { get ; set ; }
    public string? PolicyName { get ; set ; }
}
