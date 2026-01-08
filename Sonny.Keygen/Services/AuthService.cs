using System.IO ;
using System.Security.Claims ;
using System.Text.Json ;
using Auth0.OidcClient ;
using Duende.IdentityModel.OidcClient.Browser ;
using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

public class AuthService
{
    private static string TokenFilePath {
        get
        {
            // Save token in user's AppData\Roaming folder
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) ;
            var appFolder = Path.Combine(appDataPath,
                "Sonny") ;

            // Create folder if it doesn't exist
            if (! Directory.Exists(appFolder)) {
                Directory.CreateDirectory(appFolder) ;
            }

            return Path.Combine(appFolder,
                "auth_token.json") ;
        }
    }

    private readonly Auth0Client _client ;

    public AuthService()
    {
        var clientOptions = new Auth0ClientOptions
        {
            Domain = KeygenConfig.Auth0Domain,
            ClientId = KeygenConfig.Auth0ClientId,
            RedirectUri = KeygenConfig.Auth0RedirectUri,
            Scope = "openid profile email",
            Browser = new CustomWebViewBrowser()
        } ;
        clientOptions.PostLogoutRedirectUri = clientOptions.RedirectUri ;
        _client = new Auth0Client(clientOptions) ;
    }

    public async Task<LoginResult> LoginAsync()
    {
        var loginResult = await _client.LoginAsync() ;
        if (loginResult.IsError) {
            return new LoginResult
            {
                IsSuccess = false, Error = loginResult.Error, ErrorDescription = loginResult.ErrorDescription
            } ;
        }

        // Extract user info
        var email = loginResult.User.FindFirst("email")
                        ?.Value
                    ?? "N/A" ;
        var name = loginResult.User.FindFirst("name")
                       ?.Value
                   ?? "N/A" ;

        // Check email_verified claim
        var emailVerifiedClaim = loginResult.User.FindFirst("email_verified")
            ?.Value ;
        var emailVerified = emailVerifiedClaim != null
                            && emailVerifiedClaim.Equals("true",
                                StringComparison.OrdinalIgnoreCase) ;

        // Save token for auto-login next time
        if (! string.IsNullOrEmpty(loginResult.AccessToken)) {
            await SaveTokenAsync(loginResult.AccessToken) ;
        }

        return new LoginResult
        {
            IsSuccess = true,
            Email = email,
            Name = name,
            EmailVerified = emailVerified,
            User = loginResult.User
        } ;
    }

    public async Task<LogoutResult> LogoutAsync()
    {
        try {
            var logoutResult = await _client.LogoutAsync() ;

            if (logoutResult != BrowserResultType.Success) {
                return new LogoutResult { IsSuccess = false, Error = logoutResult.ToString() } ;
            }

            // Delete saved token on logout
            DeleteTokenFile() ;

            return new LogoutResult { IsSuccess = true } ;
        }
        catch (Exception ex) {
            return new LogoutResult { IsSuccess = false, Error = ex.Message } ;
        }
    }

    /// <summary>
    /// Try to auto-login using saved token from previous session
    /// Returns null if no token exists or token is invalid
    /// </summary>
    public async Task<LoginResult?> TryAutoLoginAsync()
    {
        try {
            // Check if token file exists
            if (! File.Exists(TokenFilePath)) {
                return null ; // No saved token
            }

            // Read token from file
#if NET8_0_OR_GREATER
            var tokenJson = await File.ReadAllTextAsync(TokenFilePath) ;
#else
            var tokenJson = await Task.Run(() => File.ReadAllText(TokenFilePath)) ;
#endif
            var tokenData = JsonSerializer.Deserialize<TokenData>(tokenJson) ;

            if (tokenData == null
                || string.IsNullOrEmpty(tokenData.AccessToken)) {
                return null ; // Invalid token data
            }

            // Use Auth0 client's GetUserInfoAsync to get user info from token
            var userInfo = await _client.GetUserInfoAsync(tokenData.AccessToken) ;

            if (userInfo == null
                || userInfo.IsError) {
                // Token invalid or expired, delete file
                DeleteTokenFile() ;
                return null ;
            }

            // Extract user info from claims
            var email = userInfo.Claims.FirstOrDefault(c => c.Type == "email")
                            ?.Value
                        ?? "N/A" ;
            var name = userInfo.Claims.FirstOrDefault(c => c.Type == "name")
                           ?.Value
                       ?? "N/A" ;

            // Check email_verified claim
            var emailVerifiedClaim = userInfo.Claims.FirstOrDefault(c => c.Type == "email_verified")
                ?.Value ;
            var emailVerified = emailVerifiedClaim != null
                                && emailVerifiedClaim.Equals("true",
                                    StringComparison.OrdinalIgnoreCase) ;

            // Create ClaimsPrincipal from claims
            var identity = new ClaimsIdentity(userInfo.Claims,
                "auth0") ;
            var user = new ClaimsPrincipal(identity) ;

            return new LoginResult
            {
                IsSuccess = true,
                Email = email,
                Name = name,
                EmailVerified = emailVerified,
                User = user
            } ;
        }
        catch {
            // If any error, delete token file and return null
            try {
                if (File.Exists(TokenFilePath)) {
                    File.Delete(TokenFilePath) ;
                }
            }
            catch {
                // Ignore delete errors
            }

            return null ;
        }
    }

    /// <summary>
    /// Save token to file for auto-login
    /// </summary>
    private async Task SaveTokenAsync(string accessToken)
    {
        try {
            var tokenData = new TokenData { AccessToken = accessToken } ;
            var json = JsonSerializer.Serialize(tokenData) ;
#if NET8_0_OR_GREATER
            await File.WriteAllTextAsync(TokenFilePath,
                json) ;
#else
            await Task.Run(() => File.WriteAllText(TokenFilePath,
                json)) ;
#endif
        }
        catch {
            // Ignore save errors
        }
    }

    /// <summary>
    /// Delete saved token file
    /// </summary>
    private static void DeleteTokenFile()
    {
        try {
            if (File.Exists(TokenFilePath)) {
                File.Delete(TokenFilePath) ;
            }
        }
        catch {
            // Ignore delete errors
        }
    }

    private sealed class TokenData
    {
        public string? AccessToken { get ; set ; }
    }
}
