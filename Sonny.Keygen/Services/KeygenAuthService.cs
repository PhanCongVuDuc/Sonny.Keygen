using System.Globalization ;
using RestSharp ;
using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Service for Keygen user management (user lookup, register, licenses)
/// Authentication is handled by Auth0, Keygen only stores email + license info
/// </summary>
public class KeygenAuthService
{
    private readonly RestClient _client = new($"https://api.keygen.sh/v1/accounts/{KeygenConfig.KeygenAccountId}") ;

    /// <summary>
    /// Get user by email from Keygen
    /// </summary>
    /// <returns>KeygenUserResult with UserId if found, null UserId if not found</returns>
    public async Task<KeygenUserResult> GetUserByEmailAsync(string email)
    {
        try {
            // Use email directly in URL path - Keygen API supports email as identifier
            var request = new RestRequest($"users/{Uri.EscapeDataString(email)}",
                Method.Get) ;

            request.AddHeader("Content-Type",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Accept",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Authorization",
                $"Bearer {KeygenConfig.UserApiToken}") ;

            var response = await _client.ExecuteAsync<Document<Data>>(request) ;

            // User not found - return success with null userId
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound) {
                return new KeygenUserResult { IsSuccess = true, UserId = null, Email = email } ;
            }

            if (response.Data == null) {
                throw new InvalidOperationException("Empty response from Keygen API") ;
            }

            // Check for errors
            if (response.Data.Errors.Count > 0) {
                var firstError = response.Data.Errors[0] ;
                // NOT_FOUND means user doesn't exist - return success with null userId
                if (firstError.Code == "NOT_FOUND") {
                    return new KeygenUserResult { IsSuccess = true, UserId = null, Email = email } ;
                }

                throw new InvalidOperationException(
                    $"Keygen API Error: {firstError.Title ?? "Failed to get user"} (Code: {firstError.Code})") ;
            }

            // Get data - single user object, not array
            var userData = response.Data.Data
                           ?? throw new InvalidOperationException(
                               "Invalid response from Keygen API: missing 'data' property") ;

            // Get user ID
            var userId = userData.Id
                         ?? throw new InvalidOperationException("Invalid response from Keygen API: user 'id' is null") ;

            // Get attributes
            var attrs = userData.Attributes ;
            var emailValue = attrs?.Email ?? email ;

            return new KeygenUserResult { IsSuccess = true, UserId = userId, Email = emailValue } ;
        }
        catch (Exception ex) {
            return new KeygenUserResult { IsSuccess = false, Error = ex.Message } ;
        }
    }

    /// <summary>
    /// Register new user (passwordless - no password needed since Auth0 handles authentication)
    /// </summary>
    public async Task<KeygenRegisterResult> RegisterAsync(string email)
    {
        try {
            var request = new RestRequest("users",
                Method.Post) ;

            request.AddHeader("Content-Type",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Accept",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Authorization",
                $"Bearer {KeygenConfig.AdminToken}") ;

            request.AddJsonBody(new
            {
                data = new { type = "users", attributes = new { email = email, password = (string?)null } }
            }) ;

            var response = await _client.ExecuteAsync<Document<Data>>(request) ;

            if (response.Data == null) {
                throw new InvalidOperationException("Empty response from Keygen API") ;
            }

            // Check for errors - handle EMAIL_TAKEN specially, throw others
            if (response.Data.Errors.Count > 0) {
                var firstError = response.Data.Errors[0] ;

                // Handle EMAIL_TAKEN error specifically - return friendly message
                if (firstError.Code == "EMAIL_TAKEN") {
                    return new KeygenRegisterResult
                    {
                        IsSuccess = false,
                        Error = AppConstants.ErrorEmailAlreadyRegistered,
                        Code = firstError.Code,
                        Detail = AppConstants.ErrorEmailExistsDetail
                    } ;
                }

                throw new InvalidOperationException(
                    $"Keygen API Error: {firstError.Title ?? "Registration failed"} (Code: {firstError.Code}){(firstError.Detail != null ? $". Detail: {firstError.Detail}" : "")}") ;
            }

            // Get data - throw if missing
            var userData = response.Data.Data
                           ?? throw new InvalidOperationException(
                               "Invalid response from Keygen API: missing 'data' property") ;

            // Get user ID - throw if missing
            var userId = userData.Id
                         ?? throw new InvalidOperationException("Invalid response from Keygen API: user 'id' is null") ;

            // Get attributes - throw if missing
            var attrs = userData.Attributes
                        ?? throw new InvalidOperationException(
                            "Invalid response from Keygen API: missing 'attributes' for user") ;

            // Get email - required, throw if missing
            var emailValue = attrs.Email
                             ?? throw new InvalidOperationException(
                                 "Invalid response from Keygen API: 'email' is null") ;

            return new KeygenRegisterResult { IsSuccess = true, UserId = userId, Email = emailValue } ;
        }
        catch (Exception ex) {
            return new KeygenRegisterResult
            {
                IsSuccess = false, Error = $"Exception: {ex.Message}", Detail = ex.StackTrace
            } ;
        }
    }

    /// <summary>
    /// Get user licenses by user ID
    /// </summary>
    public async Task<UserLicensesResult> GetUserLicensesByUserIdAsync(string userId)
    {
        try {
            var request = new RestRequest($"users/{userId}/licenses?include=policy",
                Method.Get) ;
            request.AddHeader("Authorization",
                $"Bearer {KeygenConfig.UserApiToken}") ;
            request.AddHeader("Content-Type",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Accept",
                KeygenConstants.ContentTypeJsonApi) ;

            var response = await _client.ExecuteAsync<DocumentArray<Data>>(request) ;

            if (! response.IsSuccessful) {
                throw new System.Net.Http.HttpRequestException(
                    $"HTTP {response.StatusCode}: {response.StatusDescription}") ;
            }

            if (response.Data == null) {
                throw new InvalidOperationException("Empty response from Keygen API") ;
            }

            // Check for errors - throw if any
            if (response.Data.Errors.Count > 0) {
                var firstError = response.Data.Errors[0] ;
                throw new InvalidOperationException(
                    $"Keygen API Error: {firstError.Title ?? "Failed to get licenses"}") ;
            }

            // Get data - throw if missing
            var licensesData = response.Data.Data
                               ?? throw new InvalidOperationException(
                                   "Invalid response from Keygen API: missing 'data' array") ;

            var licenses = new List<LicenseInfo>() ;

            // Parse licenses
            foreach (var licenseData in licensesData) {
                if (licenseData.Attributes == null) {
                    continue ; // Skip invalid license
                }

                var licenseId = licenseData.Id ;
                var licenseKey = licenseData.Attributes.Key ;

                // Parse created date
                DateTime? created = null ;
                if (! string.IsNullOrEmpty(licenseData.Attributes.Created)
                    && DateTime.TryParse(licenseData.Attributes.Created,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out var createdDate)) {
                    created = createdDate ;
                }

                // Parse expiry date
                DateTime? expiry = null ;
                if (! string.IsNullOrEmpty(licenseData.Attributes.Expiry)
                    && DateTime.TryParse(licenseData.Attributes.Expiry,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out var expiryDate)) {
                    expiry = expiryDate ;
                }

                // Get policy info from relationships

                licenses.Add(new LicenseInfo
                {
                    LicenseId = licenseId,
                    LicenseKey = licenseKey,
                    Created = created,
                    Expiry = expiry,
                    PolicyName = licenseData.Attributes.Name ?? AppConstants.TextUnknown
                }) ;
            }

            return new UserLicensesResult { IsSuccess = true, Licenses = licenses } ;
        }
        catch (Exception ex) {
            return new UserLicensesResult { IsSuccess = false, Error = ex.Message } ;
        }
    }
}
