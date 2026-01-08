namespace Sonny.Keygen.Models ;

/// <summary>
/// Result of user info loading process
/// </summary>
public class UserInfoResult
{
    public string Email { get ; set ; } = "" ;
    public string LicenseType { get ; set ; } = "" ;
    public string LicenseStartDate { get ; set ; } = "" ;
    public string LicenseExpiryDate { get ; set ; } = "" ;
}
