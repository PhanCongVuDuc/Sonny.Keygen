using System.Globalization ;
using System.IO ;
using System.Text ;
using System.Text.Json ;
using System.Text.RegularExpressions ;
#if NET8_0_OR_GREATER
using NSec.Cryptography ;
#endif
using Org.BouncyCastle.Crypto.Digests ;
using Org.BouncyCastle.Crypto.Engines ;
using Org.BouncyCastle.Crypto.Modes ;
using Org.BouncyCastle.Crypto.Parameters ;
using Org.BouncyCastle.Crypto.Signers ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Service for handling offline license files
/// - Verify Ed25519 signature
/// - Decrypt AES-256-GCM
/// - Save/Load from local storage
/// </summary>
public class LicenseFileService
{

    // Offline license TTL: 30 days
    private const int OfflineTtlSeconds = 30 * 24 * 60 * 60 ;

    private static readonly string s_licenseFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Sonny",
        "license.lic") ;

    private static readonly string s_licenseKeyFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Sonny",
        "license_key.txt") ;

    /// <summary>
    /// Convert hex string to byte array (compatible with .NET Framework 4.8)
    /// </summary>
    private static byte[] FromHexString(string hex)
    {
#if NET8_0_OR_GREATER
        return Convert.FromHexString(hex) ;
#else
        var bytes = new byte[hex.Length / 2] ;
        for (var i = 0; i < bytes.Length; i++) {
            bytes[i] = Convert.ToByte(hex.Substring(i * 2,
                    2),
                16) ;
        }

        return bytes ;
#endif
    }

    /// <summary>
    /// Certificate structure from license file
    /// </summary>
    private sealed class Certificate
    {
        public string Alg { get ; set ; } = "" ;
        public string Enc { get ; set ; } = "" ;
        public string Sig { get ; set ; } = "" ;
    }

    /// <summary>
    /// Meta information from decrypted license
    /// </summary>
    public class LicenseMeta
    {
        public string? Issued { get ; set ; }
        public string? Expiry { get ; set ; }
        public int Ttl { get ; set ; }
    }

    /// <summary>
    /// License data from decrypted file
    /// </summary>
    public class LicenseData
    {
        public string? Id { get ; set ; }
        public string? Type { get ; set ; }
        public JsonElement? Attributes { get ; set ; }
    }

    /// <summary>
    /// Full dataset from decrypted license file
    /// </summary>
    public class LicenseDataset
    {
        public LicenseData? License { get ; set ; }
        public LicenseMeta? Meta { get ; set ; }
        public DateTime Issued { get ; set ; }
        public DateTime Expiry { get ; set ; }
        public string? MachineFingerprint { get ; set ; }

        public bool IsExpired => DateTime.UtcNow > Expiry ;
        public bool IsTtlExpired => DateTime.UtcNow > Issued.AddSeconds(Meta?.Ttl ?? OfflineTtlSeconds) ;
    }

    /// <summary>
    /// Result of license file validation
    /// </summary>
    public class ValidationResult
    {
        public bool IsValid { get ; set ; }
        public string? Error { get ; set ; }
        public LicenseDataset? Dataset { get ; set ; }
    }

    /// <summary>
    /// Save license file certificate to local storage
    /// </summary>
    public static void SaveLicenseFile(string certificate)
    {
        var directory = Path.GetDirectoryName(s_licenseFilePath) ;
        if (! string.IsNullOrEmpty(directory)
            && ! Directory.Exists(directory)) {
            Directory.CreateDirectory(directory) ;
        }

        File.WriteAllText(s_licenseFilePath,
            certificate) ;
    }

    /// <summary>
    /// Load license file certificate from local storage
    /// </summary>
    public static string? LoadLicenseFile()
    {
        if (! File.Exists(s_licenseFilePath)) {
            return null ;
        }

        return File.ReadAllText(s_licenseFilePath) ;
    }

    /// <summary>
    /// Check if license file exists locally
    /// </summary>
    public bool HasLocalLicenseFile() => File.Exists(s_licenseFilePath) ;

    /// <summary>
    /// Delete local license file
    /// </summary>
    public void DeleteLicenseFile()
    {
        if (File.Exists(s_licenseFilePath)) {
            File.Delete(s_licenseFilePath) ;
        }

        if (File.Exists(s_licenseKeyFilePath)) {
            File.Delete(s_licenseKeyFilePath) ;
        }
    }

    /// <summary>
    /// Save license key to file for offline use
    /// </summary>
    public void SaveLicenseKey(string licenseKey)
    {
        var directory = Path.GetDirectoryName(s_licenseKeyFilePath) ;
        if (! string.IsNullOrEmpty(directory)
            && ! Directory.Exists(directory)) {
            Directory.CreateDirectory(directory) ;
        }

        File.WriteAllText(s_licenseKeyFilePath,
            licenseKey) ;
    }

    /// <summary>
    /// Load license key from file
    /// </summary>
    public string? LoadLicenseKey()
    {
        if (! File.Exists(s_licenseKeyFilePath)) {
            return null ;
        }

        return File.ReadAllText(s_licenseKeyFilePath) ;
    }

    /// <summary>
    /// Validate license file offline:
    /// 1. Parse certificate
    /// 2. Verify Ed25519 signature
    /// 3. Decrypt AES-256-GCM
    /// 4. Check TTL and expiry
    /// 5. Check machine fingerprint
    /// </summary>
    public ValidationResult ValidateOffline(string licenseKey,
        string machineFingerprint)
    {
        try {
            // Load license file
            var certificate = LoadLicenseFile() ;
            if (string.IsNullOrEmpty(certificate)) {
                return new ValidationResult { IsValid = false, Error = "No license file found" } ;
            }

            // Parse certificate
            var cert = ParseCertificate(certificate) ;
            if (cert == null) {
                return new ValidationResult { IsValid = false, Error = "Invalid license file format" } ;
            }

            // Verify signature
            if (! VerifySignature(cert)) {
                return new ValidationResult { IsValid = false, Error = "Invalid license file signature" } ;
            }

            // Decrypt
            var dataset = Decrypt(cert,
                licenseKey) ;
            if (dataset == null) {
                return new ValidationResult { IsValid = false, Error = "Failed to decrypt license file" } ;
            }

            // Check TTL (30 days from issued)
            if (dataset.IsTtlExpired) {
                return new ValidationResult
                {
                    IsValid = false,
                    Error = "License file has expired. Please connect to internet to renew.",
                    Dataset = dataset
                } ;
            }

            // Check license expiry
            if (dataset.IsExpired) {
                return new ValidationResult { IsValid = false, Error = "License has expired", Dataset = dataset } ;
            }

            // Check machine fingerprint if present
            if (! string.IsNullOrEmpty(dataset.MachineFingerprint)
                && dataset.MachineFingerprint != machineFingerprint) {
                return new ValidationResult
                {
                    IsValid = false, Error = "License file is not valid for this machine", Dataset = dataset
                } ;
            }

            return new ValidationResult { IsValid = true, Dataset = dataset } ;
        }
        catch (Exception ex) {
            return new ValidationResult { IsValid = false, Error = $"Validation error: {ex.Message}" } ;
        }
    }

    /// <summary>
    /// Parse license file certificate
    /// </summary>
    private static Certificate? ParseCertificate(string certificate)
    {
        try {
            // Remove header/footer and newlines
            var encoded = Regex.Replace(certificate,
                @"(^-----BEGIN LICENSE FILE-----[\r\n]+|[\r\n]+|-----END LICENSE FILE-----[\r\n]*$)",
                "") ;

            // Decode base64
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded)) ;

            // Parse JSON
            return JsonSerializer.Deserialize<Certificate>(decoded,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ;
        }
        catch {
            return null ;
        }
    }

    /// <summary>
    /// Verify Ed25519 signature
    /// </summary>
    private bool VerifySignature(Certificate cert)
    {
        try {
            if (cert.Alg != "aes-256-gcm+ed25519"
                && cert.Alg != "base64+ed25519") {
                System.Diagnostics.Debug.WriteLine($"VerifySignature: Invalid algorithm: {cert.Alg}") ;
                return false ;
            }

            var sig = Convert.FromBase64String(cert.Sig) ;
            var data = Encoding.UTF8.GetBytes($"license/{cert.Enc}") ;

// #if NET8_0_OR_GREATER
//             // Use NSec.Cryptography for .NET 8
//             var ed25519 = SignatureAlgorithm.Ed25519 ;
//             var pub = PublicKey.Import(ed25519,
//                 Convert.FromHexString(KeygenConfig.KeygenPublicKey),
//                 KeyBlobFormat.RawPublicKey) ;
//
//             var result = ed25519.Verify(pub,
//                 data,
//                 sig) ;
//             return result ;
// #else
            // Use BouncyCastle for .NET Framework 4.8
            var publicKeyBytes = FromHexString(KeygenConfig.KeygenPublicKey) ;
            var publicKey = new Ed25519PublicKeyParameters(publicKeyBytes,
                0) ;
            var verifier = new Ed25519Signer() ;
            verifier.Init(false,
                publicKey) ;
            verifier.BlockUpdate(data,
                0,
                data.Length) ;
            return verifier.VerifySignature(sig) ;
// #endif
        }
        catch (Exception) {
            return false ;
        }
    }

    /// <summary>
    /// Decrypt AES-256-GCM encrypted license data
    /// </summary>
    private static LicenseDataset? Decrypt(Certificate cert,
        string licenseKey)
    {
        try {
            if (cert.Alg != "aes-256-gcm+ed25519") {
                // If not encrypted, just decode base64
                if (cert.Alg == "base64+ed25519") {
                    var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(cert.Enc)) ;
                    return ParseDataset(decoded) ;
                }

                return null ;
            }

            // Split encrypted data: ciphertext.iv.tag
// #if NET8_0_OR_GREATER
//             var parts = cert.Enc.Split('.',
//                 3) ;
// #else
            // Use BouncyCastle for .NET Framework 4.8
            var parts = cert.Enc.Split(['.'],
                3) ;
// #endif
            if (parts.Length != 3) {
                return null ;
            }

            var ciphertext = Convert.FromBase64String(parts[0]) ;
            var iv = Convert.FromBase64String(parts[1]) ;
            var tag = Convert.FromBase64String(parts[2]) ;

            // Hash license key to get decryption secret (SHA256)
            var licenseKeyBytes = Encoding.UTF8.GetBytes(licenseKey) ;
// #if NET8_0_OR_GREATER
//             var sha256 = new Sha256() ;
//             var secret = sha256.Hash(licenseKeyBytes) ;
// #else
            var sha256 = new Sha256Digest() ;
            sha256.BlockUpdate(licenseKeyBytes,
                0,
                licenseKeyBytes.Length) ;
            var secret = new byte[sha256.GetDigestSize()] ;
            sha256.DoFinal(secret,
                0) ;
// #endif

            // Init AES-GCM
            var parameters = new AeadParameters(new KeyParameter(secret),
                128,
                iv) ;
            var aes = new AesEngine() ;
            var cipher = new GcmBlockCipher(aes) ;
            cipher.Init(false,
                parameters) ;

            // Concat auth tag to ciphertext
            var input = new byte[ciphertext.Length + tag.Length] ;
            Array.Copy(ciphertext,
                0,
                input,
                0,
                ciphertext.Length) ;
            Array.Copy(tag,
                0,
                input,
                ciphertext.Length,
                tag.Length) ;

            var output = new byte[cipher.GetOutputSize(input.Length)] ;

            // Decrypt
            var len = cipher.ProcessBytes(input,
                0,
                input.Length,
                output,
                0) ;
            cipher.DoFinal(output,
                len) ;

            // Convert to string and parse
            var plaintext = Encoding.UTF8.GetString(output) ;
            return ParseDataset(plaintext) ;
        }
        catch {
            return null ;
        }
    }

    /// <summary>
    /// Parse decrypted JSON to LicenseDataset
    /// </summary>
    private static LicenseDataset? ParseDataset(string json)
    {
        try {
            using var doc = JsonDocument.Parse(json) ;
            var root = doc.RootElement ;

            var dataset = new LicenseDataset() ;

            // Parse meta
            if (root.TryGetProperty("meta",
                    out var meta)) {
                dataset.Meta = new LicenseMeta
                {
                    Issued = meta.TryGetProperty("issued",
                        out var issued)
                        ? issued.GetString()
                        : null,
                    Expiry = meta.TryGetProperty("expiry",
                        out var expiry)
                        ? expiry.GetString()
                        : null,
                    Ttl = meta.TryGetProperty("ttl",
                        out var ttl)
                        ? ttl.GetInt32()
                        : OfflineTtlSeconds
                } ;

                // Parse dates
                if (DateTime.TryParse(dataset.Meta.Issued,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out var issuedDate)) {
                    dataset.Issued = issuedDate.ToUniversalTime() ;
                }

                if (DateTime.TryParse(dataset.Meta.Expiry,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out var expiryDate)) {
                    dataset.Expiry = expiryDate.ToUniversalTime() ;
                }
            }

            // Parse data (license)
            if (root.TryGetProperty("data",
                    out var data)) {
                dataset.License = new LicenseData
                {
                    Id = data.TryGetProperty("id",
                        out var id)
                        ? id.GetString()
                        : null,
                    Type = data.TryGetProperty("type",
                        out var type)
                        ? type.GetString()
                        : null,
                    Attributes = data.TryGetProperty("attributes",
                        out var attrs)
                        ? attrs.Clone()
                        : null
                } ;
            }

            // Parse included (may contain machine with fingerprint)
            if (root.TryGetProperty("included",
                    out var included)
                && included.ValueKind == JsonValueKind.Array) {
                foreach (var item in included.EnumerateArray()) {
                    if (item.TryGetProperty("type",
                            out var itemType)
                        && itemType.GetString() == "machines"
                        && item.TryGetProperty("attributes",
                            out var machineAttrs)
                        && machineAttrs.TryGetProperty("fingerprint",
                            out var fp)) {
                        dataset.MachineFingerprint = fp.GetString() ;
                        break ;
                    }
                }
            }

            return dataset ;
        }
        catch {
            return null ;
        }
    }
}
