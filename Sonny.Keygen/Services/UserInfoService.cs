using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Handles user info loading and formatting for display
/// </summary>
public class UserInfoService
{
    private readonly KeygenAuthService _keygenAuthService ;
    private readonly OfflineLicenseManager _offlineLicenseManager ;

    public UserInfoService(KeygenAuthService keygenAuthService,
        OfflineLicenseManager offlineLicenseManager)
    {
        _keygenAuthService = keygenAuthService ;
        _offlineLicenseManager = offlineLicenseManager ;
    }

    /// <summary>
    /// Load user info from API and format for display
    /// </summary>
    public async Task<UserInfoResult> LoadAndFormatUserInfoAsync(string email,
        string userId)
    {
        // Get license info
        var licensesResult = await _keygenAuthService.GetUserLicensesByUserIdAsync(userId) ;
        LicenseInfo? licenseInfo = null ;

        if (licensesResult.IsSuccess
            && licensesResult.Licenses.Count > 0) {
            // Get the most recent license
            licenseInfo = licensesResult.Licenses
                .OrderByDescending(l => l.Created ?? DateTime.MinValue)
                .First() ;
        }

        // Format license info
        if (licenseInfo != null) {
            var startDate = licenseInfo.Created?.ToString(AppConstants.DateFormat) ;
            var expiryDate = licenseInfo.Expiry.HasValue
                ? licenseInfo.Expiry.Value.ToString(AppConstants.DateFormat)
                : AppConstants.TextUnlimited ;

            // Save license key for offline use
            if (! string.IsNullOrEmpty(licenseInfo.LicenseKey)) {
                _offlineLicenseManager.SaveLicenseKey(licenseInfo.LicenseKey) ;

                await _offlineLicenseManager.ValidateOnlineAsync(licenseInfo.LicenseId!,
                    licenseInfo.LicenseKey) ;
            }

            return new UserInfoResult
            {
                Email = email,
                LicenseType = licenseInfo.PolicyName ?? AppConstants.TextUnknown,
                LicenseStartDate = startDate ?? AppConstants.TextNotAvailable,
                LicenseExpiryDate = expiryDate
            } ;
        }

        return new UserInfoResult
        {
            Email = email,
            LicenseType = AppConstants.TextNoLicense,
            LicenseStartDate = AppConstants.TextNotAvailable,
            LicenseExpiryDate = AppConstants.TextNotAvailable
        } ;
    }

    /// <summary>
    /// Format license info from LicenseInfo object for display
    /// </summary>
    public UserInfoResult FormatLicenseInfo(string email,
        LicenseInfo? licenseInfo)
    {
        if (licenseInfo == null) {
            return new UserInfoResult
            {
                Email = email,
                LicenseType = AppConstants.TextNoLicense,
                LicenseStartDate = AppConstants.TextNotAvailable,
                LicenseExpiryDate = AppConstants.TextNotAvailable
            } ;
        }

        var startDate = licenseInfo.Created?.ToString(AppConstants.DateFormat) ;
        var expiryDate = licenseInfo.Expiry.HasValue
            ? licenseInfo.Expiry.Value.ToString(AppConstants.DateFormat)
            : AppConstants.TextUnlimited ;

        return new UserInfoResult
        {
            Email = email,
            LicenseType = licenseInfo.PolicyName ?? AppConstants.TextUnknown,
            LicenseStartDate = startDate ?? AppConstants.TextNotAvailable,
            LicenseExpiryDate = expiryDate
        } ;
    }
}
