namespace Sonny.Keygen.Services ;

/// <summary>
/// Builder for configuring KeygenConfig with fluent API.
/// Allows users to customize configuration values before using the services.
/// </summary>
public class KeygenConfigBuilder
{
    private string? _keygenAccountId ;
    private string? _userApiToken ;
    private string? _adminToken ;
    private string? _productToken ;
    private string? _deleteToken ;
    private string? _trialPolicyId ;
    private string? _keygenPublicKey ;
    private string? _auth0Domain ;
    private string? _auth0ClientId ;
    private string? _auth0RedirectUri ;

    /// <summary>
    /// Create a new KeygenConfigBuilder instance
    /// </summary>
    public static KeygenConfigBuilder Create() => new() ;

    private KeygenConfigBuilder()
    {
    }

    /// <summary>
    /// Set Keygen account ID
    /// </summary>
    /// <param name="value">Account ID (should be a valid GUID format)</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithKeygenAccountId(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("KeygenAccountId cannot be null or empty",
                nameof( value )) ;
        }

        _keygenAccountId = value ;
        return this ;
    }

    /// <summary>
    /// Set token for user operations (query users by email)
    /// </summary>
    /// <param name="value">User API token</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithUserApiToken(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("UserApiToken cannot be null or empty",
                nameof( value )) ;
        }

        _userApiToken = value ;
        return this ;
    }

    /// <summary>
    /// Set token for admin operations (register users, get licenses)
    /// </summary>
    /// <param name="value">Admin token</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithAdminToken(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("AdminToken cannot be null or empty",
                nameof( value )) ;
        }

        _adminToken = value ;
        return this ;
    }

    /// <summary>
    /// Set token for product operations (create licenses)
    /// </summary>
    /// <param name="value">Product token</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithProductToken(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("ProductToken cannot be null or empty",
                nameof( value )) ;
        }

        _productToken = value ;
        return this ;
    }

    /// <summary>
    /// Set token for delete operations
    /// </summary>
    /// <param name="value">Delete token</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithDeleteToken(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("DeleteToken cannot be null or empty",
                nameof( value )) ;
        }

        _deleteToken = value ;
        return this ;
    }

    /// <summary>
    /// Set trial policy ID
    /// </summary>
    /// <param name="value">Trial policy ID (should be a valid GUID format)</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithTrialPolicyId(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("TrialPolicyId cannot be null or empty",
                nameof( value )) ;
        }

        _trialPolicyId = value ;
        return this ;
    }

    /// <summary>
    /// Set Keygen Ed25519 public key (hex format) for signature verification
    /// </summary>
    /// <param name="value">Public key in hex format</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithKeygenPublicKey(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("KeygenPublicKey cannot be null or empty",
                nameof( value )) ;
        }

        _keygenPublicKey = value ;
        return this ;
    }

    /// <summary>
    /// Set Auth0 domain
    /// </summary>
    /// <param name="value">Auth0 domain (e.g., "your-domain.auth0.com")</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithAuth0Domain(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("Auth0Domain cannot be null or empty",
                nameof( value )) ;
        }

        _auth0Domain = value ;
        return this ;
    }

    /// <summary>
    /// Set Auth0 client ID
    /// </summary>
    /// <param name="value">Auth0 client ID</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithAuth0ClientId(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("Auth0ClientId cannot be null or empty",
                nameof( value )) ;
        }

        _auth0ClientId = value ;
        return this ;
    }

    /// <summary>
    /// Set Auth0 redirect URI
    /// </summary>
    /// <param name="value">Auth0 redirect URI (e.g., "app://callback")</param>
    /// <exception cref="ArgumentException">Thrown when value is null or empty</exception>
    public KeygenConfigBuilder WithAuth0RedirectUri(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) {
            throw new ArgumentException("Auth0RedirectUri cannot be null or empty",
                nameof( value )) ;
        }

        _auth0RedirectUri = value ;
        return this ;
    }

    /// <summary>
    /// Apply all configured values to KeygenConfig and return the builder instance.
    /// Only values that were explicitly set will be applied.
    /// </summary>
    public KeygenConfigBuilder Build()
    {
        if (_keygenAccountId != null) {
            KeygenConfig.KeygenAccountId = _keygenAccountId ;
        }

        if (_userApiToken != null) {
            KeygenConfig.UserApiToken = _userApiToken ;
        }

        if (_adminToken != null) {
            KeygenConfig.AdminToken = _adminToken ;
        }

        if (_productToken != null) {
            KeygenConfig.ProductToken = _productToken ;
        }

        if (_deleteToken != null) {
            KeygenConfig.DeleteToken = _deleteToken ;
        }

        if (_trialPolicyId != null) {
            KeygenConfig.TrialPolicyId = _trialPolicyId ;
        }

        if (_keygenPublicKey != null) {
            KeygenConfig.KeygenPublicKey = _keygenPublicKey ;
        }

        if (_auth0Domain != null) {
            KeygenConfig.Auth0Domain = _auth0Domain ;
        }

        if (_auth0ClientId != null) {
            KeygenConfig.Auth0ClientId = _auth0ClientId ;
        }

        if (_auth0RedirectUri != null) {
            KeygenConfig.Auth0RedirectUri = _auth0RedirectUri ;
        }

        return this ;
    }
}
