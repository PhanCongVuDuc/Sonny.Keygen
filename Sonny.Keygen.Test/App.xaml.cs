using System.Windows ;
using Sonny.Keygen.Services ;

namespace Sonny.Keygen.Test ;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e) ;

        // Configure KeygenConfig with all required values
        KeygenConfigBuilder.Create()
            .WithKeygenAccountId("your-account-id")
            .WithUserApiToken("your-user-token")
            .WithAdminToken("your-admin-token")
            .WithProductToken("your-product-token")
            .WithDeleteToken("your-delete-token")
            .WithTrialPolicyId("your-trial-policy-id")
            .WithKeygenPublicKey("your-public-key")
            .WithAuth0Domain("your-domain.auth0.com")
            .WithAuth0ClientId("your-client-id")
            .WithAuth0RedirectUri("your-app://callback")
            .Build() ;
    }
}
