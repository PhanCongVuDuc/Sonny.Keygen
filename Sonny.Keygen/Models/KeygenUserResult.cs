namespace Sonny.Keygen.Models ;

public class KeygenUserResult
{
    public bool IsSuccess { get ; set ; }
    public string? Error { get ; set ; }
    public string? UserId { get ; set ; }
    public string? Email { get ; set ; }
}
