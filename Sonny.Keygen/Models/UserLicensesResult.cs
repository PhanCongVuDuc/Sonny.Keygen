namespace Sonny.Keygen.Models ;

public class UserLicensesResult
{
    public bool IsSuccess { get ; set ; }
    public string? Error { get ; set ; }
    public List<LicenseInfo> Licenses { get ; set ; } = [] ;
}
