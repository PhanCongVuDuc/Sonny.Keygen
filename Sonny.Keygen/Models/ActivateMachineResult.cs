namespace Sonny.Keygen.Models ;

public class ActivateMachineResult
{
    public bool IsSuccess { get ; set ; }
    public string? Error { get ; set ; }
    public string? MachineId { get ; set ; }
    public string? Fingerprint { get ; set ; }

    /// <summary>
    /// True if machine fingerprint is already taken (machine already has trial license)
    /// </summary>
    public bool MachineAlreadyHasTrial { get ; set ; }
}
