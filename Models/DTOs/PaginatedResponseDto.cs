using Newtonsoft.Json;

namespace AyarPlusContactAPI.Models.DTOs;

/// <summary>
/// Pagination links
/// </summary>
public class PaginationLinks
{
    [JsonProperty("first")]
    public string? First { get; set; }

    [JsonProperty("last")]
    public string? Last { get; set; }

    [JsonProperty("prev")]
    public string? Prev { get; set; }

    [JsonProperty("next")]
    public string? Next { get; set; }
}

/// <summary>
/// Pagination metadata
/// </summary>
public class PaginationMeta
{
    [JsonProperty("current_page")]
    public int CurrentPage { get; set; }

    [JsonProperty("from")]
    public int? From { get; set; }

    [JsonProperty("last_page")]
    public int LastPage { get; set; }

    [JsonProperty("path")]
    public string? Path { get; set; }

    [JsonProperty("per_page")]
    public int PerPage { get; set; }

    [JsonProperty("to")]
    public int? To { get; set; }

    [JsonProperty("total")]
    public int Total { get; set; }
}

/// <summary>
/// Generic paginated response
/// </summary>
/// <typeparam name="T">Type of data items</typeparam>
public class PaginatedResponseDto<T>
{
    [JsonProperty("data")]
    public List<T> Data { get; set; } = new();

    [JsonProperty("links")]
    public PaginationLinks Links { get; set; } = new();

    [JsonProperty("meta")]
    public PaginationMeta Meta { get; set; } = new();
}
