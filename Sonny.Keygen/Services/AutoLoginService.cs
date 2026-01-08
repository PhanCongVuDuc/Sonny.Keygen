using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Handles auto-login logic for both online and offline scenarios
/// </summary>
public class AutoLoginService(
    AuthService authService,
    KeygenAuthService keygenAuthService,
    OfflineLicenseManager offlineLicenseManager)
{
    /// <summary>
    /// Try to auto-login based on network availability
    /// </summary>
    public async Task<AutoLoginResult> TryAutoLoginAsync()
    {
        if (OfflineLicenseManager.IsNetworkAvailable()) {
            // Step 1: Try auto-login with saved Auth0 token to get email
            var loginResult = await authService.TryAutoLoginAsync() ;

            if (loginResult is not { IsSuccess: true }
                || ! loginResult.EmailVerified) {
                // No saved token or token expired - wait for user to login
                return new AutoLoginResult { IsSuccess = false } ;
            }

            var email = loginResult.Email ;
            if (string.IsNullOrEmpty(email)
                || email == "N/A") {
                return new AutoLoginResult { IsSuccess = false } ;
            }

            // Online: Get user from Keygen API
            return await TryOnlineAutoLoginAsync(email) ;
        }

        // Offline: Use local license file
        return TryOfflineAutoLoginAsync() ;
    }

    /// <summary>
    /// Try online auto-login - get user info from Keygen API
    /// </summary>
    private async Task<AutoLoginResult> TryOnlineAutoLoginAsync(string email)
    {
        var userResult = await keygenAuthService.GetUserByEmailAsync(email) ;

        if (! userResult.IsSuccess
            || string.IsNullOrEmpty(userResult.UserId)) {
            return new AutoLoginResult { IsSuccess = false } ;
        }

        // Get license info
        var licensesResult = await keygenAuthService.GetUserLicensesByUserIdAsync(userResult.UserId) ;
        LicenseInfo? licenseInfo = null ;

        if (licensesResult.IsSuccess
            && licensesResult.Licenses.Count > 0) {
            // Get the most recent license
            licenseInfo = licensesResult.Licenses
                .OrderByDescending(l => l.Created ?? DateTime.MinValue)
                .First() ;
        }

        return new AutoLoginResult
        {
            IsSuccess = true, Email = email, UserId = userResult.UserId, LicenseInfo = licenseInfo
        } ;
    }

    /// <summary>
    /// Try offline auto-login - use local license file
    /// </summary>
    private AutoLoginResult TryOfflineAutoLoginAsync()
    {
        // Check if we have local license file
        if (! offlineLicenseManager.HasLocalLicense()) {
            return new AutoLoginResult { IsSuccess = false } ;
        }

        // Try to get license key from cache or file
        var licenseKey = offlineLicenseManager.LoadLicenseKey() ;

        if (string.IsNullOrEmpty(licenseKey)) {
            return new AutoLoginResult { IsSuccess = false } ;
        }

        // Validate license file
        var fingerprint = MachineFingerprintService.GetMachineFingerprint() ;
        var validationResult = offlineLicenseManager.ValidateOffline(licenseKey,
            fingerprint) ;

        if (validationResult.IsValid) {
            // Validation successful - get license info from dataset
            var licenseInfo = new LicenseInfo
            {
                Created = validationResult.Created,
                Expiry = validationResult.Expiry,
                PolicyName = AppConstants.TextOfflineLicenseValid
            } ;

            return new AutoLoginResult { IsSuccess = true, LicenseInfo = licenseInfo, IsOfflineLicense = true } ;
        }

        return new AutoLoginResult { IsSuccess = false } ;
    }
}
