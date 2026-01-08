using System.Security.Claims ;

namespace Sonny.Keygen.Models ;

public class LoginResult
{
    public bool IsSuccess { get ; set ; }
    public string? Error { get ; set ; }
    public string? ErrorDescription { get ; set ; }
    public string? Email { get ; set ; }
    public string? Name { get ; set ; }
    public bool EmailVerified { get ; set ; }
    public ClaimsPrincipal? User { get ; set ; }
}
