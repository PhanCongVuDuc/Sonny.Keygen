using System.Security.Cryptography ;
using System.Text ;
using Hardware.Info ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Machine fingerprint service - handles machine fingerprint generation
/// Uses Hardware.Info library for reliable hardware information
/// </summary>
public static class MachineFingerprintService
{
    private static readonly HardwareInfo s_hardwareInfo = new() ;
    private static string? s_cachedFingerprint ;
    private static readonly object s_fingerprintLock = new() ;

    /// <summary>
    /// Get machine fingerprint (hardware ID)
    /// Uses Hardware.Info library for reliable hardware information
    /// Falls back to CPU ID + MAC Address if motherboard serial is not available
    /// Cached after first calculation for performance
    /// </summary>
    public static string GetMachineFingerprint()
    {
        // Check cache first (fast path)
        if (s_cachedFingerprint != null) {
            return s_cachedFingerprint ;
        }

        // Double-check locking pattern for thread-safety
        lock (s_fingerprintLock) {
            if (s_cachedFingerprint != null) {
                return s_cachedFingerprint ;
            }

            // Calculate fingerprint
            string fingerprint ;
            try {
                var hardwareId = GetHardwareFingerprint() ;

                // Hash using SHA3_512 (same as Keygen example)
                fingerprint = SerialNumber.GetHash(hardwareId) ;
            }
            catch {
                // On exception, use fallback with simple hash
                var fallback = $"{Environment.MachineName}_{Environment.UserName}_{Environment.ProcessorCount}" ;
                try {
                    fingerprint = SerialNumber.GetHash(fallback) ;
                }
                catch {
                    // If even GetHash fails, use SHA256
#if NET8_0_OR_GREATER
                    var hash = SHA256.HashData(Encoding.UTF8.GetBytes(fallback)) ;
                    fingerprint = BitConverter.ToString(hash)
                        .Replace("-",
                            "")
                        .ToLower() ;
#else
                    using var sha256 = SHA256.Create() ;
                    var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(fallback)) ;
                    fingerprint = BitConverter.ToString(hash)
                        .Replace("-",
                            "")
                        .ToLower() ;
#endif
                }
            }

            // Cache the result
            s_cachedFingerprint = fingerprint ;
            return fingerprint ;
        }
    }

    /// <summary>
    /// Get hardware fingerprint using Hardware.Info library
    /// Tries: Motherboard Serial -> CPU ID -> MAC Address -> Machine Name
    /// </summary>
    private static string GetHardwareFingerprint()
    {
        var sb = new StringBuilder() ;

        try {
            // Refresh hardware info
            s_hardwareInfo.RefreshMotherboardList() ;
            s_hardwareInfo.RefreshCPUList() ;
            s_hardwareInfo.RefreshNetworkAdapterList() ;

            // Try to get Motherboard Serial Number (most reliable)
            var motherboardSerial = s_hardwareInfo.MotherboardList
                .Select(x => x.SerialNumber)
                .FirstOrDefault(x => ! string.IsNullOrEmpty(x)) ;
            if (motherboardSerial != null) {
                sb.Append(motherboardSerial) ;
            }

            // If no valid motherboard serial, try CPU ProcessorId
            if (sb.Length == 0) {
                var processorId = s_hardwareInfo.CpuList
                    .Select(cpu => cpu.ProcessorId)
                    .FirstOrDefault(id => ! string.IsNullOrEmpty(id) && id != "0") ;
                if (processorId != null) {
                    sb.Append(processorId) ;
                }
            }

            // Add MAC Address as additional identifier
            var macAddress = s_hardwareInfo.NetworkAdapterList
                .Select(adapter => adapter.MACAddress)
                .FirstOrDefault(addr => ! string.IsNullOrEmpty(addr)
                                        && addr != "00:00:00:00:00:00"
                                        && addr != "00-00-00-00-00-00") ;
            if (macAddress != null) {
                sb.Append(macAddress.Replace(":",
                        "")
                    .Replace("-",
                        "")) ;
            }
        }
        catch {
            // If Hardware.Info fails, use basic fallback
        }

        // If we have hardware data, use it
        return sb.Length > 0
            ? sb.ToString()
            :
            // Ultimate fallback
            $"{Environment.MachineName}_{Environment.UserName}_{Environment.ProcessorCount}" ;
    }
}
