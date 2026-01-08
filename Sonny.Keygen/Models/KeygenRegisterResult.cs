namespace Sonny.Keygen.Models ;

public class KeygenRegisterResult
{
    public bool IsSuccess { get ; set ; }
    public string? Error { get ; set ; }
    public string? Code { get ; set ; }
    public string? Detail { get ; set ; }
    public string? UserId { get ; set ; }
    public string? Email { get ; set ; }
}
