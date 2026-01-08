using System.Text.Json.Serialization ;

namespace Sonny.Keygen.Models ;

/// <summary>
/// Keygen API response wrapper
/// </summary>
public class Document<T>
{
    [JsonPropertyName("data")]
    public T? Data { get ; set ; }

    [JsonPropertyName("errors")]
    public List<Error> Errors { get ; set ; } = new() ;

    [JsonPropertyName("included")]
    public List<Data>? Included { get ; set ; }
}

/// <summary>
/// Keygen API error
/// </summary>
public class Error
{
    [JsonPropertyName("title")]
    public string? Title { get ; set ; }

    [JsonPropertyName("detail")]
    public string? Detail { get ; set ; }

    [JsonPropertyName("code")]
    public string? Code { get ; set ; }
}

/// <summary>
/// Keygen API data object
/// </summary>
public class Data
{
    [JsonPropertyName("id")]
    public string? Id { get ; set ; }

    [JsonPropertyName("type")]
    public string? Type { get ; set ; }

    [JsonPropertyName("attributes")]
    public Attributes? Attributes { get ; set ; }

    [JsonPropertyName("relationships")]
    public Relationships? Relationships { get ; set ; }
}

/// <summary>
/// Keygen API attributes
/// </summary>
public class Attributes
{
    [JsonPropertyName("token")]
    public string? Token { get ; set ; }

    [JsonPropertyName("email")]
    public string? Email { get ; set ; }

    [JsonPropertyName("name")]
    public string? Name { get ; set ; }

    [JsonPropertyName("key")]
    public string? Key { get ; set ; }

    [JsonPropertyName("created")]
    public string? Created { get ; set ; }

    [JsonPropertyName("expiry")]
    public string? Expiry { get ; set ; }
}

/// <summary>
/// Document with array data
/// </summary>
public class DocumentArray<T>
{
    [JsonPropertyName("data")]
    public List<T>? Data { get ; set ; }

    [JsonPropertyName("errors")]
    public List<Error> Errors { get ; set ; } = new() ;

    [JsonPropertyName("included")]
    public List<Data>? Included { get ; set ; }
}

/// <summary>
/// Keygen API relationships
/// </summary>
public class Relationships
{
    [JsonPropertyName("policy")]
    public PolicyRelationship? Policy { get ; set ; }
}

/// <summary>
/// Policy relationship
/// </summary>
public class PolicyRelationship
{
    [JsonPropertyName("data")]
    public PolicyData? Data { get ; set ; }
}

/// <summary>
/// Policy data
/// </summary>
public class PolicyData
{
    [JsonPropertyName("id")]
    public string? Id { get ; set ; }

    [JsonPropertyName("type")]
    public string? Type { get ; set ; }
}
