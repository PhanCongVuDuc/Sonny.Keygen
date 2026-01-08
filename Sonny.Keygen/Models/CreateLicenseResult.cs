namespace Sonny.Keygen.Models ;

public class CreateLicenseResult
{
    public bool IsSuccess { get ; set ; }
    public string? Error { get ; set ; }
    public string? LicenseId { get ; set ; }
    public string? LicenseKey { get ; set ; }
}
