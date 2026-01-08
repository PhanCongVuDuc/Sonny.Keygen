using System.Globalization ;
using RestSharp ;
using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// License service - handles license creation and deletion
/// Based on example-csharp-licensing-Docker structure
/// </summary>
public class LicenseService
{
    private readonly RestClient _client = new($"https://api.keygen.sh/v1/accounts/{KeygenConfig.KeygenAccountId}") ;

    /// <summary>
    /// Create a trial license for a user
    /// </summary>
    public async Task<CreateLicenseResult> CreateTrialLicenseAsync(string userId)
    {
        try {
            var request = new RestRequest("licenses",
                Method.Post) ;

            request.AddHeader("Content-Type",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Accept",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Authorization",
                $"Bearer {KeygenConfig.ProductToken}") ;

            request.AddJsonBody(new
            {
                data = new
                {
                    type = "licenses",
                    attributes = new { name = "Trial License" },
                    relationships = new
                    {
                        policy = new { data = new { type = "policies", id = KeygenConfig.TrialPolicyId } },
                        user = new { data = new { type = "users", id = userId } }
                    }
                }
            }) ;

            var response = await _client.ExecuteAsync<Document<Data>>(request) ;

            if (response.Data == null) {
                return new CreateLicenseResult { IsSuccess = false, Error = "Empty response from Keygen API" } ;
            }

            // Check for errors - throw if any
            if (response.Data.Errors.Count > 0) {
                var firstError = response.Data.Errors[0] ;
                throw new InvalidOperationException(
                    $"Keygen API Error: {firstError.Title ?? "Failed to create license"} (Code: {firstError.Code}){(firstError.Detail != null ? $". Detail: {firstError.Detail}" : "")}") ;
            }

            // Get data - throw if missing
            var licenseData = response.Data.Data
                              ?? throw new InvalidOperationException(
                                  "Invalid response from Keygen API: missing 'data' property") ;

            // Get license ID - throw if missing
            var licenseId = licenseData.Id
                            ?? throw new InvalidOperationException(
                                "Invalid response from Keygen API: license 'id' is null") ;

            // Get attributes - throw if missing
            var attrs = licenseData.Attributes
                        ?? throw new InvalidOperationException(
                            "Invalid response from Keygen API: missing 'attributes'") ;

            // Get license key - throw if missing
            var licenseKey = attrs.Key
                             ?? throw new InvalidOperationException(
                                 "Invalid response from Keygen API: license 'key' is null") ;

            // Expiry is required for trial license - throw if missing or null
            if (string.IsNullOrEmpty(attrs.Expiry)) {
                throw new InvalidOperationException(
                    "Invalid response from Keygen API: missing or null 'expiry' for trial license") ;
            }

            if (! DateTime.TryParse(attrs.Expiry,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out var expiry)
                && ! DateTime.TryParse(attrs.Expiry,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out expiry)) {
                throw new FormatException($"Invalid expiry date format: {attrs.Expiry}") ;
            }

            return new CreateLicenseResult { IsSuccess = true, LicenseId = licenseId, LicenseKey = licenseKey } ;
        }
        catch (Exception ex) {
            return new CreateLicenseResult { IsSuccess = false, Error = $"Exception: {ex.Message}" } ;
        }
    }

    /// <summary>
    /// Delete a license by ID
    /// </summary>
    public async Task<bool> DeleteLicenseAsync(string licenseId)
    {
        try {
            var request = new RestRequest($"licenses/{licenseId}",
                Method.Delete) ;
            request.AddHeader("Authorization",
                $"Bearer {KeygenConfig.DeleteToken}") ;
            request.AddHeader("Content-Type",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Accept",
                KeygenConstants.ContentTypeJsonApi) ;

            var response = await _client.ExecuteAsync(request) ;

            return response.StatusCode is System.Net.HttpStatusCode.NoContent or System.Net.HttpStatusCode.OK ;
        }
        catch {
            return false ;
        }
    }

    /// <summary>
    /// Checkout license file for offline use (TTL = 30 days)
    /// </summary>
    public async Task<CheckoutLicenseResult> CheckoutLicenseFileAsync(string licenseId,
        string licenseKey)
    {
        try {
            var request = new RestRequest($"licenses/{licenseId}/actions/check-out",
                Method.Post) ;

            request.AddHeader("Content-Type",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Accept",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Authorization",
                $"License {licenseKey}") ;

            // TTL = 30 days (2592000 seconds), include entitlements for offline use
            request.AddJsonBody(new
            {
                meta = new
                {
                    ttl = 30 * 24 * 60 * 60, // 30 days
                    include = new[] { "entitlements" },
                    encrypt = true
                }
            }) ;

            var response = await _client.ExecuteAsync<CheckoutResponse>(request) ;

            if (response.Data == null) {
                return new CheckoutLicenseResult { IsSuccess = false, Error = "Empty response from Keygen API" } ;
            }

            if (response.Data.Errors?.Count > 0) {
                var firstError = response.Data.Errors[0] ;
                return new CheckoutLicenseResult
                {
                    IsSuccess = false, Error = $"{firstError.Title}: {firstError.Detail} ({firstError.Code})"
                } ;
            }

            var certificate = response.Data.Data?.Attributes?.Certificate ;
            if (string.IsNullOrEmpty(certificate)) {
                return new CheckoutLicenseResult { IsSuccess = false, Error = "No certificate in response" } ;
            }

            return new CheckoutLicenseResult { IsSuccess = true, Certificate = certificate } ;
        }
        catch (Exception ex) {
            return new CheckoutLicenseResult { IsSuccess = false, Error = $"Exception: {ex.Message}" } ;
        }
    }

    private sealed class CheckoutResponse
    {
        public CheckoutData? Data { get ; set ; }
        public List<ApiError>? Errors { get ; set ; }
    }

    private sealed class CheckoutData
    {
        public CheckoutAttributes? Attributes { get ; set ; }
    }

    private sealed class CheckoutAttributes
    {
        public string? Certificate { get ; set ; }
    }

    private sealed class ApiError
    {
        public string? Title { get ; set ; }
        public string? Detail { get ; set ; }
        public string? Code { get ; set ; }
    }
}

/// <summary>
/// Result of license file checkout
/// </summary>
public class CheckoutLicenseResult
{
    public bool IsSuccess { get ; set ; }
    public string? Certificate { get ; set ; }
    public string? Error { get ; set ; }
}
