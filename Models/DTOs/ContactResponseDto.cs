using Newtonsoft.Json;

namespace AyarPlusContactAPI.Models.DTOs;

/// <summary>
/// DTO for contact response matching the provided JSON structure
/// </summary>
public class ContactResponseDto
{
    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("company_id")]
    public int? CompanyId { get; set; }
    
    [JsonProperty("user_id")]
    public int? UserId { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("tax_number")]
    public string? TaxNumber { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("address")]
    public string? Address { get; set; }

    [JsonProperty("city")]
    public string? City { get; set; }

    [JsonProperty("zip_code")]
    public string? ZipCode { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("website")]
    public string? Website { get; set; }

    [JsonProperty("currency_code")]
    public string? CurrencyCode { get; set; }

    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("created_from")]
    public string? CreatedFrom { get; set; }

    [JsonProperty("created_by")]
    public int? CreatedBy { get; set; }

    [JsonProperty("file_number")]
    public string? FileNumber { get; set; }

    [JsonProperty("front")]
    public string? Front { get; set; }

    [JsonProperty("back")]
    public string? Back { get; set; }

    [JsonProperty("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Wrapper for single contact response
/// </summary>
public class ContactRootObject
{
    [JsonProperty("data")]
    public ContactResponseDto? Data { get; set; }
}
