namespace Sonny.Keygen ;

/// <summary>
/// Application-wide constants for UI labels, messages, and error texts
/// All text is in English for consistency
/// </summary>
public static class AppConstants
{
    #region Status Text

    /// <summary>
    /// Text displayed when information is not available
    /// </summary>
    public const string TextNotAvailable = "N/A" ;

    /// <summary>
    /// Text displayed when user has no license
    /// </summary>
    public const string TextNoLicense = "No License" ;

    /// <summary>
    /// Text displayed when license is valid
    /// </summary>
    public const string TextOfflineLicenseValid = "Valid Offline License" ;

    /// <summary>
    /// Text displayed for unlimited license expiry
    /// </summary>
    public const string TextUnlimited = "Unlimited" ;

    /// <summary>
    /// Text displayed for unknown values
    /// </summary>
    public const string TextUnknown = "Unknown" ;

    #endregion

    #region Date Format

    /// <summary>
    /// Date and time format string for displaying dates
    /// </summary>
    public const string DateFormat = "dd/MM/yyyy HH:mm" ;

    #endregion

    #region MessageBox Messages

    /// <summary>
    /// Message when unable to check account in system
    /// </summary>
    public const string MessageUnableToCheckAccount = "Unable to check account in the system.\n\n" ;

    /// <summary>
    /// Message prefix for error details
    /// </summary>
    public const string MessageErrorPrefix = "Error: " ;

    /// <summary>
    /// Welcome message when user successfully logs in
    /// </summary>
    public const string MessageWelcome = "Welcome to the application!\n\n" ;

    /// <summary>
    /// Message when trial license is activated
    /// </summary>
    public const string MessageTrialLicenseActivated = "Trial license has been activated.\n" ;

    /// <summary>
    /// Message when user is not logged in
    /// </summary>
    public const string MessageNotLoggedIn = "You are not logged in!" ;

    /// <summary>
    /// Message when logout fails
    /// </summary>
    public const string MessageLogoutFailed = "Logout failed: " ;

    /// <summary>
    /// Message when logout succeeds
    /// </summary>
    public const string MessageLogoutSuccess = "Logged out successfully!" ;

    /// <summary>
    /// Message when logout requires network connection
    /// </summary>
    public const string MessageRequiresNetwork = "Requires network connection. Please connect to the internet and try again." ;

    /// <summary>
    /// Message when login fails
    /// </summary>
    public const string MessageLoginFailed = "Login failed:\n" ;

    /// <summary>
    /// Message when email is not verified
    /// </summary>
    public const string MessageEmailNotVerified = "Your email has not been verified.\n\n" ;

    /// <summary>
    /// Message asking user to check inbox for email verification
    /// </summary>
    public const string MessageCheckInbox = "Please check your inbox and verify your email before logging in." ;

    /// <summary>
    /// Message when login succeeds but no email is found
    /// </summary>
    public const string MessageLoginSuccessNoEmail = "Login successful but no email found.\n\n" ;

    /// <summary>
    /// Message asking user to contact admin
    /// </summary>
    public const string MessageContactAdmin = "Please contact admin for support." ;

    /// <summary>
    /// Message when unable to create account
    /// </summary>
    public const string MessageUnableToCreateAccount = "Unable to create account in the system.\n\n" ;

    /// <summary>
    /// Message when account is created but trial license creation fails
    /// </summary>
    public const string MessageAccountCreatedButTrialFailed =
        "Account created but unable to create trial license.\n\n" ;

    /// <summary>
    /// Message when computer has already used trial license
    /// </summary>
    public const string MessageComputerAlreadyUsedTrial = "This computer has already used a trial license!\n\n" ;

    /// <summary>
    /// Message when account is created successfully
    /// </summary>
    public const string MessageAccountCreatedSuccess = "Account created successfully.\n" ;

    /// <summary>
    /// Message explaining trial license limit per computer
    /// </summary>
    public const string MessageTrialLimitPerComputer = "Each computer can only use 1 trial license.\n" ;

    /// <summary>
    /// Message asking user to purchase license
    /// </summary>
    public const string MessagePurchaseLicense = "Please purchase a license to continue using." ;

    /// <summary>
    /// Message when unable to activate machine
    /// </summary>
    public const string MessageUnableToActivateMachine = "Unable to activate machine.\n\n" ;

    #endregion

    #region Error Messages

    /// <summary>
    /// Error message when email is already registered
    /// </summary>
    public const string ErrorEmailAlreadyRegistered = "Email already registered" ;

    /// <summary>
    /// Detailed error message when email already exists in system
    /// </summary>
    public const string ErrorEmailExistsDetail =
        "This email already exists in the system. Please use a different email or log in." ;

    #endregion
}
