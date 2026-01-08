namespace Sonny.Keygen.Services ;

/// <summary>
/// Centralized configuration for all API keys, tokens, and service constants.
/// Values must be configured before using the services.
/// Use KeygenConfigBuilder to set these values.
/// </summary>
public static class KeygenConfig
{
    // Keygen API Configuration
    /// <summary>
    /// Keygen account ID
    /// </summary>
    public static string KeygenAccountId { get ; set ; } = string.Empty ;

    // Keygen API Tokens
    /// <summary>
    /// Token for user operations (query users by email)
    /// </summary>
    public static string UserApiToken { get ; set ; } = string.Empty ;

    /// <summary>
    /// Token for admin operations (register users, get licenses)
    /// </summary>
    public static string AdminToken { get ; set ; } = string.Empty ;

    /// <summary>
    /// Token for product operations (create licenses)
    /// </summary>
    public static string ProductToken { get ; set ; } = string.Empty ;

    /// <summary>
    /// Token for delete operations
    /// </summary>
    public static string DeleteToken { get ; set ; } = string.Empty ;

    // Keygen Policy IDs
    /// <summary>
    /// Trial policy ID
    /// </summary>
    public static string TrialPolicyId { get ; set ; } = string.Empty ;

    // Keygen Public Key (for Ed25519 signature verification)
    /// <summary>
    /// Keygen Ed25519 public key (hex format) for signature verification
    /// </summary>
    public static string KeygenPublicKey { get ; set ; } = string.Empty ;

    // Auth0 Configuration
    /// <summary>
    /// Auth0 domain
    /// </summary>
    public static string Auth0Domain { get ; set ; } = string.Empty ;

    /// <summary>
    /// Auth0 client ID
    /// </summary>
    public static string Auth0ClientId { get ; set ; } = string.Empty ;

    /// <summary>
    /// Auth0 redirect URI
    /// </summary>
    public static string Auth0RedirectUri { get ; set ; } = string.Empty ;
}
