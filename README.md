# Sonny.Keygen

A WPF desktop application for license management using Keygen API with Auth0 authentication. Supports hybrid
online/offline licensing with automatic trial license activation.

## Demo

📹 [Watch Demo Video](https://youtu.be/AFQTlWYu41U)

## Technology Stack

- **.NET 4.8** and **.NET 8.0** - Target frameworks (multi-targeting)
- **WPF** - Windows Presentation Foundation for UI
- **C#** - Programming language

## Projects

- **Sonny.Keygen** - Core library containing business logic, services, and models. Handles authentication, license management, machine activation, and API integration with Keygen and Auth0.

- **Sonny.Keygen.UI** - WPF user interface project. Contains ViewModels and Views, references the core library for all business operations.

## Key Libraries

- **Auth0.OidcClient.WPF** (4.4.0) - OIDC authentication
- **CommunityToolkit.Mvvm** (8.4.0) - MVVM pattern support
- **RestSharp** (112.0.0) - HTTP client for API calls
- **Portable.BouncyCastle** (1.9.0) - Cryptographic operations
- **NSec.Cryptography** (22.4.0) - Modern cryptography library
- **Hardware.Info** (10.0.0) - Hardware fingerprinting
- **System.Management** (10.0.1) - System information access

## Features

- **User Authentication** - OIDC authentication via Auth0
- **License Management** - Integration with Keygen API for license operations
- **Machine Activation** - Automatic machine fingerprinting and activation
- **Hybrid Licensing** - Online and offline license validation
- **Auto-Login** - Token persistence for seamless user experience
- **Trial License** - Automatic trial license creation for new users
- **Offline Support** - License file checkout with 30-day TTL for offline use
- **User Registration** - Automatic user registration and license lookup

## Configuration

Before using the library, you must configure `KeygenConfig` with your API keys and credentials.

### Basic Setup

```csharp
using Sonny.Keygen.Services;

KeygenConfigBuilder
    .Create()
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
    .Build();
```

### Required Configuration Values

- **KeygenAccountId** - Your Keygen account ID
- **UserApiToken** - Token for user operations (query users by email)
- **AdminToken** - Token for admin operations (register users, get licenses)
- **ProductToken** - Token for product operations (create licenses)
- **DeleteToken** - Token for delete operations
- **TrialPolicyId** - Trial policy ID
- **KeygenPublicKey** - Ed25519 public key (hex format) for signature verification
- **Auth0Domain** - Your Auth0 domain (e.g., "your-domain.auth0.com")
- **Auth0ClientId** - Your Auth0 client ID
- **Auth0RedirectUri** - Your app's redirect URI (e.g., "app://callback")

**Note:** Configuration must be done before instantiating any services that use `KeygenConfig`.

## License

This project is open source and available for use.

