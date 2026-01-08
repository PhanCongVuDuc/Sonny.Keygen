using RestSharp ;
using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Machine service - handles machine activation
/// Based on example-csharp-licensing-Docker LicenseActivation class
/// </summary>
public class MachineService
{
    private readonly RestClient _client = new($"https://api.keygen.sh/v1/accounts/{KeygenConfig.KeygenAccountId}") ;

    /// <summary>
    /// Activate machine with license
    /// </summary>
    public async Task<ActivateMachineResult> ActivateMachineAsync(string licenseId,
        string licenseKey,
        string machineFingerprint)
    {
        try {
            var request = new RestRequest("machines",
                Method.Post) ;
            request.AddHeader("Authorization",
                $"License {licenseKey}") ;
            request.AddHeader("Content-Type",
                KeygenConstants.ContentTypeJsonApi) ;
            request.AddHeader("Accept",
                KeygenConstants.ContentTypeJsonApi) ;

            request.AddJsonBody(new
            {
                data = new
                {
                    type = "machines",
                    attributes = new { fingerprint = machineFingerprint },
                    relationships = new { license = new { data = new { type = "licenses", id = licenseId } } }
                }
            }) ;

            var response = await _client.ExecuteAsync<Document<Data>>(request) ;

            if (response.Data == null) {
                return new ActivateMachineResult { IsSuccess = false, Error = "Empty response from Keygen API" } ;
            }

            // Check for errors first
            if (response.Data.Errors.Count > 0) {
                var firstError = response.Data.Errors[0] ;

                // If fingerprint is already taken, machine is already activated - treat as success
                if (firstError.Code == "FINGERPRINT_TAKEN") {
                    return new ActivateMachineResult
                    {
                        IsSuccess = true,
                        MachineId = null,
                        Fingerprint = machineFingerprint,
                        MachineAlreadyHasTrial = true
                    } ;
                }

                // For other errors, throw exception
                throw new InvalidOperationException(
                    $"Keygen API Error: {firstError.Title ?? "Failed to activate machine"} (Code: {firstError.Code}){(firstError.Detail != null ? $". Detail: {firstError.Detail}" : "")}") ;
            }

            // If HTTP status is not success, return error
            if (response.StatusCode != System.Net.HttpStatusCode.Created
                && response.StatusCode != System.Net.HttpStatusCode.OK) {
                return new ActivateMachineResult
                {
                    IsSuccess = false, Error = $"HTTP {response.StatusCode}: {response.StatusDescription}"
                } ;
            }

            // Get data - throw if missing
            var machineData = response.Data.Data
                              ?? throw new InvalidOperationException(
                                  "Invalid response from Keygen API: missing 'data' property") ;

            // Get machine ID - throw if missing
            var machineId = machineData.Id
                            ?? throw new InvalidOperationException(
                                "Invalid response from Keygen API: machine 'id' is null") ;

            return new ActivateMachineResult
            {
                IsSuccess = true, MachineId = machineId, Fingerprint = machineFingerprint
            } ;
        }
        catch (Exception ex) {
            return new ActivateMachineResult { IsSuccess = false, Error = $"Exception: {ex.Message}" } ;
        }
    }
}
