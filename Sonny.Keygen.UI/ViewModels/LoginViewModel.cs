using CommunityToolkit.Mvvm.ComponentModel ;
using CommunityToolkit.Mvvm.Input ;
using Sonny.Keygen.Models ;
using Sonny.Keygen.Services ;

namespace Sonny.Keygen.UI.ViewModels ;

public partial class LoginViewModel : ObservableObject
{
    // Services
    private readonly AuthService _authService = new() ;
    private readonly OfflineLicenseManager _offlineLicenseManager = new() ;
    private readonly LoginOrchestrator _loginOrchestrator ;
    private readonly AutoLoginService _autoLoginService ;
    private readonly UserInfoService _userInfoService ;
    private readonly IMessageBoxService _messageBoxService = new MessageBoxService() ;

    /// <summary>
    ///     Default constructor - creates all services internally
    /// </summary>
    public LoginViewModel()
    {
        var keygenAuthService = new KeygenAuthService() ;
        var licenseService = new LicenseService() ;
        var machineService = new MachineService() ;

        _loginOrchestrator = new LoginOrchestrator(_authService,
            keygenAuthService,
            licenseService,
            machineService,
            _messageBoxService) ;

        _autoLoginService = new AutoLoginService(_authService,
            keygenAuthService,
            _offlineLicenseManager) ;

        _userInfoService = new UserInfoService(keygenAuthService,
            _offlineLicenseManager) ;
    }

    /// <summary>
    ///     Constructor with initial user info - used when called from external app
    /// </summary>
    /// <param name="userInfo">Initial user info to display</param>
    public LoginViewModel(UserInfoResult userInfo) : this() => DisplayUserInfo(userInfo) ;

    // Observable properties
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof( LoginCommand ))]
    private string _email = "" ;

    [ObservableProperty]
    private string _licenseType = "" ;

    [ObservableProperty]
    private string _licenseStartDate = "" ;

    [ObservableProperty]
    private string _licenseExpiryDate = "" ;

    private bool CanLoginAsync() => string.IsNullOrEmpty(Email) ;

    [RelayCommand(CanExecute = nameof( CanLoginAsync ))]
    private async Task LoginAsync()
    {
        if (! OfflineLicenseManager.IsNetworkAvailable()) {
            _messageBoxService.ShowError(AppConstants.MessageRequiresNetwork) ;
            return ;
        }

        var loginResult = await _loginOrchestrator.LoginAsync() ;

        if (! loginResult.IsSuccess) {
            return ;
        }

        // Load and display user info
        var userInfo = await _userInfoService.LoadAndFormatUserInfoAsync(loginResult.Email!,
            loginResult.UserId!) ;
        DisplayUserInfo(userInfo) ;

        // Show welcome message for new users
        if (loginResult.ShowWelcomeMessage) {
            _messageBoxService.ShowInformation($"{AppConstants.MessageWelcome}"
                                               + $"Email: {loginResult.Email}\n"
                                               + $"{AppConstants.MessageTrialLicenseActivated}") ;
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        // Check network availability - cannot logout offline
        if (!OfflineLicenseManager.IsNetworkAvailable())
        {
            _messageBoxService.ShowError(AppConstants.MessageRequiresNetwork);
            return;
        }

        if (string.IsNullOrEmpty(LicenseExpiryDate)) {
            _messageBoxService.ShowInformation(AppConstants.MessageNotLoggedIn) ;
            return ;
        }

        var result = await _authService.LogoutAsync() ;

        if (! result.IsSuccess) {
            _messageBoxService.ShowError($"{AppConstants.MessageLogoutFailed}{result.Error}") ;
        }
        else {
            // Clear offline license file
            _offlineLicenseManager.ClearLocalLicense() ;

            // Clear license info
            ClearLicenseInfo() ;

            _messageBoxService.ShowInformation(AppConstants.MessageLogoutSuccess) ;
        }
    }


    /// <summary>
    /// Initialize ViewModel - called when Window is loaded
    /// </summary>
    public async Task InitializeAsync()
    {
        var autoLoginResult = await _autoLoginService.TryAutoLoginAsync() ;

        if (! autoLoginResult.IsSuccess) {
            // No auto-login possible - show no license
            DisplayLicenseInfo(AppConstants.TextNoLicense) ;
            return ;
        }

        // Display user info based on auto-login result
        if (! string.IsNullOrEmpty(autoLoginResult.Email)
            && ! string.IsNullOrEmpty(autoLoginResult.UserId)) {
            // Online auto-login - load full user info
            var userInfo = await _userInfoService.LoadAndFormatUserInfoAsync(autoLoginResult.Email!,
                autoLoginResult.UserId!) ;
            DisplayUserInfo(userInfo) ;
        }
        else if (autoLoginResult.LicenseInfo != null) {
            // Offline auto-login - format license info
            var userInfo = _userInfoService.FormatLicenseInfo("",
                autoLoginResult.LicenseInfo) ;
            DisplayUserInfo(userInfo) ;
        }
        else {
            DisplayLicenseInfo(AppConstants.TextNoLicense) ;
        }
    }

    private void DisplayUserInfo(UserInfoResult userInfo)
    {
        Email = userInfo.Email ;
        LicenseType = userInfo.LicenseType ;
        LicenseStartDate = userInfo.LicenseStartDate ;
        LicenseExpiryDate = userInfo.LicenseExpiryDate ;
    }

    private void DisplayLicenseInfo(string licenseType,
        string? startDate = null,
        string? expiryDate = null)
    {
        LicenseType = licenseType ;
        LicenseStartDate = startDate ?? AppConstants.TextNotAvailable ;
        LicenseExpiryDate = expiryDate ?? AppConstants.TextNotAvailable ;
    }

    private void ClearLicenseInfo()
    {
        Email = "" ;
        LicenseType = "" ;
        LicenseStartDate = "" ;
        LicenseExpiryDate = "" ;
    }
}
