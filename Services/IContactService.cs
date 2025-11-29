using AyarPlusContactAPI.Models.DTOs;
using AyarPlusContactAPI.Models.Entities;

namespace AyarPlusContactAPI.Services;

/// <summary>
/// Service interface for Contact operations
/// </summary>
public interface IContactService
{
    Task<PaginatedResponseDto<ContactResponseDto>> GetAllAsync(int page, int perPage, string? type = null, string? search = null);
    Task<ContactResponseDto?> GetByIdAsync(int id);
    Task<ContactResponseDto> CreateAsync(ContactRequestDto dto);
    Task<ContactResponseDto?> UpdateAsync(int id, ContactRequestDto dto);
    Task<bool> DeleteAsync(int id);
    Task<string?> SaveFileAsync(IFormFile file, string folder);
}
