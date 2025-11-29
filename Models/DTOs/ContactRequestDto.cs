using System.ComponentModel.DataAnnotations;

namespace AyarPlusContactAPI.Models.DTOs;

/// <summary>
/// DTO for creating or updating a contact
/// </summary>
public class ContactRequestDto
{
    public int? CompanyId { get; set; }
    
    public int? UserId { get; set; }

    [MaxLength(50)]
    public string? Type { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? Email { get; set; }

    [MaxLength(100)]
    public string? TaxNumber { get; set; }

    [MaxLength(50)]
    [Phone(ErrorMessage = "Invalid phone format")]
    public string? Phone { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(20)]
    public string? ZipCode { get; set; }

    [MaxLength(100)]
    public string? State { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(255)]
    [Url(ErrorMessage = "Invalid website URL")]
    public string? Website { get; set; }

    [MaxLength(3)]
    public string? CurrencyCode { get; set; }

    [MaxLength(255)]
    public string? Reference { get; set; }

    [MaxLength(100)]
    public string? CreatedFrom { get; set; }

    public int? CreatedBy { get; set; }

    [MaxLength(100)]
    public string? FileNumber { get; set; }

    /// <summary>
    /// Front image file (for multipart/form-data requests)
    /// </summary>
    public IFormFile? FrontFile { get; set; }

    /// <summary>
    /// Back image file (for multipart/form-data requests)
    /// </summary>
    public IFormFile? BackFile { get; set; }

    /// <summary>
    /// Front image path (for application/json requests)
    /// </summary>
    [MaxLength(500)]
    public string? Front { get; set; }

    /// <summary>
    /// Back image path (for application/json requests)
    /// </summary>
    [MaxLength(500)]
    public string? Back { get; set; }
}
