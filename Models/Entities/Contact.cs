using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AyarPlusContactAPI.Models.Common;

namespace AyarPlusContactAPI.Models.Entities;

/// <summary>
/// Contact entity representing a customer or vendor
/// </summary>
[Table("Contacts")]
public class Contact : ISoftDeletable
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int? CompanyId { get; set; }
    
    public int? UserId { get; set; }

    [MaxLength(50)]
    public string? Type { get; set; }

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    [EmailAddress]
    public string? Email { get; set; }

    [MaxLength(100)]
    public string? TaxNumber { get; set; }

    [MaxLength(50)]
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
    /// File path for front image
    /// </summary>
    [MaxLength(500)]
    public string? Front { get; set; }

    /// <summary>
    /// File path for back image
    /// </summary>
    [MaxLength(500)]
    public string? Back { get; set; }

    // Audit fields
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }

    // Soft delete fields
    public bool IsDeleted { get; set; } = false;
    
    public DateTime? DeletedAt { get; set; }
}
