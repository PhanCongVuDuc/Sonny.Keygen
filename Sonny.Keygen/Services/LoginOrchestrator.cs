using Sonny.Keygen.Models ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Orchestrates the complete login flow: Auth0 → Keygen → License creation → Machine activation
/// </summary>
public class LoginOrchestrator(
    AuthService authService,
    KeygenAuthService keygenAuthService,
    LicenseService licenseService,
    MachineService machineService,
    IMessageBoxService messageBoxService)
{
    /// <summary>
    /// Main login orchestration method
    /// </summary>
    public async Task<LoginOrchestrationResult> LoginAsync()
    {
        // Step 1: Auth0 login and validate
        var email = await PerformAuth0LoginAsync() ;
        if (email == null) {
            return new LoginOrchestrationResult { IsSuccess = false } ;
        }

        // Step 2: Check user exists in Keygen
        var userResult = await keygenAuthService.GetUserByEmailAsync(email) ;

        if (! userResult.IsSuccess) {
            messageBoxService.ShowError(
                $"{AppConstants.MessageUnableToCheckAccount}{AppConstants.MessageErrorPrefix}{userResult.Error}") ;
            return new LoginOrchestrationResult { IsSuccess = false, Error = userResult.Error } ;
        }

        string? userId ;

        if (string.IsNullOrEmpty(userResult.UserId)) {
            // Step 3: New user - register and create trial license
            userId = await HandleNewUserRegistrationAsync(email) ;
            if (userId == null) {
                return new LoginOrchestrationResult { IsSuccess = false } ;
            }
        }
        else {
            // Existing user - just login
            userId = userResult.UserId ;
        }

        return new LoginOrchestrationResult
        {
            IsSuccess = true,
            Email = email,
            UserId = userId,
            ShowWelcomeMessage = string.IsNullOrEmpty(userResult.UserId)
        } ;
    }

    /// <summary>
    /// Perform Auth0 login and validate email
    /// </summary>
    /// <returns>Email if success, null if failed</returns>
    private async Task<string?> PerformAuth0LoginAsync()
    {
        await authService.LogoutAsync() ;
        var loginResult = await authService.LoginAsync() ;

        if (! loginResult.IsSuccess) {
            var errorDetails = $"Error: {loginResult.Error}\n" ;
            if (! string.IsNullOrEmpty(loginResult.ErrorDescription)) {
                errorDetails += $"Description: {loginResult.ErrorDescription}\n" ;
            }

            messageBoxService.ShowError($"{AppConstants.MessageLoginFailed}{errorDetails}") ;
            return null ;
        }

        if (! loginResult.EmailVerified) {
            messageBoxService.ShowWarning($"{AppConstants.MessageEmailNotVerified}"
                                          + $"{AppConstants.MessageCheckInbox}") ;
            return null ;
        }

        if (string.IsNullOrEmpty(loginResult.Email)
            || loginResult.Email == "N/A") {
            messageBoxService.ShowWarning(
                $"{AppConstants.MessageLoginSuccessNoEmail}{AppConstants.MessageContactAdmin}") ;
            return null ;
        }

        return loginResult.Email ;
    }

    /// <summary>
    /// Handle new user registration: create user, trial license, and activate machine
    /// </summary>
    /// <returns>UserId if success, null if failed</returns>
    private async Task<string?> HandleNewUserRegistrationAsync(string email)
    {
        // Register user in Keygen
        var registerResult = await keygenAuthService.RegisterAsync(email) ;

        if (! registerResult.IsSuccess) {
            return await HandleRegistrationErrorAsync(email,
                registerResult) ;
        }

        var userId = registerResult.UserId! ;

        // Create and activate trial license
        var activationSuccess = await CreateAndActivateTrialLicenseAsync(email,
            userId) ;

        return activationSuccess ? userId : null ;
    }

    private async Task<string?> HandleRegistrationErrorAsync(string email,
        KeygenRegisterResult registerResult)
    {
        // Handle EMAIL_TAKEN - user exists but wasn't found (edge case)
        if (registerResult.Code == "EMAIL_TAKEN") {
            var retryUserResult = await keygenAuthService.GetUserByEmailAsync(email) ;
            if (retryUserResult.IsSuccess
                && ! string.IsNullOrEmpty(retryUserResult.UserId)) {
                return retryUserResult.UserId ;
            }
        }

        messageBoxService.ShowError(
            $"{AppConstants.MessageUnableToCreateAccount}{AppConstants.MessageErrorPrefix}{registerResult.Error}") ;
        return null ;
    }

    private async Task<bool> CreateAndActivateTrialLicenseAsync(string email,
        string userId)
    {
        var licenseResult = await licenseService.CreateTrialLicenseAsync(userId) ;

        if (! licenseResult.IsSuccess) {
            messageBoxService.ShowWarning($"{AppConstants.MessageAccountCreatedButTrialFailed}"
                                          + $"Email: {email}\n"
                                          + $"{AppConstants.MessageErrorPrefix}{licenseResult.Error}") ;
            // Account created but trial failed - still return true so user info can be loaded
            return true ;
        }

        // Activate machine with license
        var machineFingerprint = MachineFingerprintService.GetMachineFingerprint() ;
        var activationResult = await machineService.ActivateMachineAsync(licenseResult.LicenseId!,
            licenseResult.LicenseKey!,
            machineFingerprint) ;

        if (! activationResult.IsSuccess
            || activationResult.MachineAlreadyHasTrial) {
            await HandleMachineActivationFailureAsync(email,
                licenseResult.LicenseId!,
                activationResult) ;
            return false ;
        }

        return true ;
    }

    private async Task HandleMachineActivationFailureAsync(string email,
        string licenseId,
        ActivateMachineResult activationResult)
    {
        await licenseService.DeleteLicenseAsync(licenseId) ;

        if (activationResult.MachineAlreadyHasTrial) {
            messageBoxService.ShowInformation($"{AppConstants.MessageComputerAlreadyUsedTrial}"
                                              + $"Email: {email}\n\n"
                                              + $"{AppConstants.MessageAccountCreatedSuccess}"
                                              + $"{AppConstants.MessageTrialLimitPerComputer}"
                                              + $"{AppConstants.MessagePurchaseLicense}") ;
        }
        else {
            messageBoxService.ShowWarning(
                $"{AppConstants.MessageUnableToActivateMachine}{AppConstants.MessageErrorPrefix}{activationResult.Error}") ;
        }
    }
}
