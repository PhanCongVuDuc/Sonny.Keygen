using System.Net.NetworkInformation ;
using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Manages hybrid online/offline license validation
/// - Online: Validate with Keygen API, checkout new license file
/// - Offline: Validate using local license file
/// </summary>
public class OfflineLicenseManager
{
    private readonly LicenseService _licenseService = new() ;
    private readonly LicenseFileService _licenseFileService = new() ;

    /// <summary>
    /// Validate license online and checkout new license file
    /// </summary>
    public async Task ValidateOnlineAsync(string licenseId,
        string licenseKey)
    {
        try {
            // Validation successful - checkout new license file for offline use
            var checkoutResult = await _licenseService.CheckoutLicenseFileAsync(licenseId,
                licenseKey) ;

            if (checkoutResult.IsSuccess
                && ! string.IsNullOrEmpty(checkoutResult.Certificate)) {
                // Save license file locally
                LicenseFileService.SaveLicenseFile(checkoutResult.Certificate) ;
            }
        }
        catch (Exception) {
            // ignore
        }
    }

    /// <summary>
    /// Validate license offline using local license file
    /// </summary>
    public LicenseValidationResult ValidateOffline(string licenseKey,
        string fingerprint)
    {
        if (! _licenseFileService.HasLocalLicenseFile()) {
            return new LicenseValidationResult
            {
                IsValid = false, Error = "No license file found. Please connect to internet to activate."
            } ;
        }

        var result = _licenseFileService.ValidateOffline(licenseKey,
            fingerprint) ;

        if (! result.IsValid) {
            return new LicenseValidationResult { IsValid = false, Error = result.Error } ;
        }

        return new LicenseValidationResult
        {
            IsValid = true, Created = result.Dataset?.Issued, Expiry = result.Dataset?.Expiry
        } ;
    }

    /// <summary>
    /// Check if network is available
    /// </summary>
    public static bool IsNetworkAvailable()
    {
        try {
            // Quick check using NetworkInterface
            if (! NetworkInterface.GetIsNetworkAvailable()) {
                return false ;
            }

            // Try to ping Keygen API
            using var ping = new Ping() ;
            var reply = ping.Send("api.keygen.sh",
                3000) ;
            return reply.Status == IPStatus.Success ;
        }
        catch {
            return false ;
        }
    }

    /// <summary>
    /// Delete local license file (on logout)
    /// </summary>
    public void ClearLocalLicense() => _licenseFileService.DeleteLicenseFile() ;

    /// <summary>
    /// Check if local license file exists
    /// </summary>
    public bool HasLocalLicense() => _licenseFileService.HasLocalLicenseFile() ;

    /// <summary>
    /// Load license key from file
    /// </summary>
    public string? LoadLicenseKey() => _licenseFileService.LoadLicenseKey() ;

    /// <summary>
    /// Save license key to file
    /// </summary>
    public void SaveLicenseKey(string licenseKey) => _licenseFileService.SaveLicenseKey(licenseKey) ;
}
