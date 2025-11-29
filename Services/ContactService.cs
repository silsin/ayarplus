using Microsoft.EntityFrameworkCore;
using AyarPlusContactAPI.Data;
using AyarPlusContactAPI.Models.DTOs;
using AyarPlusContactAPI.Models.Entities;

namespace AyarPlusContactAPI.Services;

/// <summary>
/// Service implementation for Contact operations
/// </summary>
public class ContactService : IContactService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ContactService> _logger;

    public ContactService(
        ApplicationDbContext context,
        IWebHostEnvironment environment,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ContactService> logger)
    {
        _context = context;
        _environment = environment;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<PaginatedResponseDto<ContactResponseDto>> GetAllAsync(
        int page, 
        int perPage, 
        string? type = null, 
        string? search = null)
    {
        var query = _context.Contacts.AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(c => c.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(c => 
                c.Name.Contains(search) || 
                (c.Email != null && c.Email.Contains(search)) ||
                (c.Phone != null && c.Phone.Contains(search)));
        }

        // Get total count
        var total = await query.CountAsync();

        // Calculate pagination
        var lastPage = (int)Math.Ceiling(total / (double)perPage);
        var from = total > 0 ? ((page - 1) * perPage) + 1 : (int?)null;
        var to = total > 0 ? Math.Min(page * perPage, total) : (int?)null;

        // Get paginated data
        var contacts = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * perPage)
            .Take(perPage)
            .ToListAsync();

        // Map to DTOs
        var data = contacts.Select(MapToDto).ToList();

        // Build pagination links
        var request = _httpContextAccessor.HttpContext?.Request;
        var baseUrl = request != null 
            ? $"{request.Scheme}://{request.Host}{request.Path}" 
            : "/api/contacts";

        var links = new PaginationLinks
        {
            First = $"{baseUrl}?page=1&per_page={perPage}",
            Last = $"{baseUrl}?page={lastPage}&per_page={perPage}",
            Prev = page > 1 ? $"{baseUrl}?page={page - 1}&per_page={perPage}" : null,
            Next = page < lastPage ? $"{baseUrl}?page={page + 1}&per_page={perPage}" : null
        };

        var meta = new PaginationMeta
        {
            CurrentPage = page,
            From = from,
            LastPage = lastPage,
            Path = baseUrl,
            PerPage = perPage,
            To = to,
            Total = total
        };

        return new PaginatedResponseDto<ContactResponseDto>
        {
            Data = data,
            Links = links,
            Meta = meta
        };
    }

    public async Task<ContactResponseDto?> GetByIdAsync(int id)
    {
        var contact = await _context.Contacts.FindAsync(id);
        return contact != null ? MapToDto(contact) : null;
    }

    public async Task<ContactResponseDto> CreateAsync(ContactRequestDto dto)
    {
        var contact = new Contact
        {
            CompanyId = dto.CompanyId,
            UserId = dto.UserId,
            Type = dto.Type,
            Name = dto.Name,
            Email = dto.Email,
            TaxNumber = dto.TaxNumber,
            Phone = dto.Phone,
            Address = dto.Address,
            City = dto.City,
            ZipCode = dto.ZipCode,
            State = dto.State,
            Country = dto.Country,
            Website = dto.Website,
            CurrencyCode = dto.CurrencyCode,
            Reference = dto.Reference,
            CreatedFrom = dto.CreatedFrom,
            CreatedBy = dto.CreatedBy,
            FileNumber = dto.FileNumber
        };

        // Handle file uploads
        if (dto.FrontFile != null)
        {
            contact.Front = await SaveFileAsync(dto.FrontFile, "contacts");
        }
        else if (!string.IsNullOrWhiteSpace(dto.Front))
        {
            contact.Front = dto.Front;
        }

        if (dto.BackFile != null)
        {
            contact.Back = await SaveFileAsync(dto.BackFile, "contacts");
        }
        else if (!string.IsNullOrWhiteSpace(dto.Back))
        {
            contact.Back = dto.Back;
        }

        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();

        return MapToDto(contact);
    }

    public async Task<ContactResponseDto?> UpdateAsync(int id, ContactRequestDto dto)
    {
        var contact = await _context.Contacts.FindAsync(id);
        if (contact == null)
        {
            return null;
        }

        // Update properties
        contact.CompanyId = dto.CompanyId;
        contact.UserId = dto.UserId;
        contact.Type = dto.Type;
        contact.Name = dto.Name;
        contact.Email = dto.Email;
        contact.TaxNumber = dto.TaxNumber;
        contact.Phone = dto.Phone;
        contact.Address = dto.Address;
        contact.City = dto.City;
        contact.ZipCode = dto.ZipCode;
        contact.State = dto.State;
        contact.Country = dto.Country;
        contact.Website = dto.Website;
        contact.CurrencyCode = dto.CurrencyCode;
        contact.Reference = dto.Reference;
        contact.CreatedFrom = dto.CreatedFrom;
        contact.CreatedBy = dto.CreatedBy;
        contact.FileNumber = dto.FileNumber;

        // Handle file uploads
        if (dto.FrontFile != null)
        {
            // Delete old file if exists
            if (!string.IsNullOrWhiteSpace(contact.Front))
            {
                DeleteFile(contact.Front);
            }
            contact.Front = await SaveFileAsync(dto.FrontFile, "contacts");
        }
        else if (!string.IsNullOrWhiteSpace(dto.Front))
        {
            contact.Front = dto.Front;
        }

        if (dto.BackFile != null)
        {
            // Delete old file if exists
            if (!string.IsNullOrWhiteSpace(contact.Back))
            {
                DeleteFile(contact.Back);
            }
            contact.Back = await SaveFileAsync(dto.BackFile, "contacts");
        }
        else if (!string.IsNullOrWhiteSpace(dto.Back))
        {
            contact.Back = dto.Back;
        }

        await _context.SaveChangesAsync();

        return MapToDto(contact);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var contact = await _context.Contacts.FindAsync(id);
        if (contact == null)
        {
            return false;
        }

        _context.Contacts.Remove(contact); // This will trigger soft delete
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<string?> SaveFileAsync(IFormFile file, string folder)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".pdf" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        
        if (!allowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException($"File type {extension} is not allowed. Allowed types: {string.Join(", ", allowedExtensions)}");
        }

        // Validate file size (max 5MB)
        if (file.Length > 5 * 1024 * 1024)
        {
            throw new InvalidOperationException("File size cannot exceed 5MB");
        }

        // Create uploads directory if it doesn't exist
        var uploadsPath = Path.Combine(_environment.ContentRootPath, "uploads", folder);
        Directory.CreateDirectory(uploadsPath);

        // Generate unique filename
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsPath, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Return relative path
        return $"/uploads/{folder}/{fileName}";
    }

    private void DeleteFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        try
        {
            var fullPath = Path.Combine(_environment.ContentRootPath, filePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting file: {FilePath}", filePath);
        }
    }

    private static ContactResponseDto MapToDto(Contact contact)
    {
        return new ContactResponseDto
        {
            Id = contact.Id,
            CompanyId = contact.CompanyId,
            UserId = contact.UserId,
            Type = contact.Type,
            Name = contact.Name,
            Email = contact.Email,
            TaxNumber = contact.TaxNumber,
            Phone = contact.Phone,
            Address = contact.Address,
            City = contact.City,
            ZipCode = contact.ZipCode,
            State = contact.State,
            Country = contact.Country,
            Website = contact.Website,
            CurrencyCode = contact.CurrencyCode,
            Reference = contact.Reference,
            CreatedFrom = contact.CreatedFrom,
            CreatedBy = contact.CreatedBy,
            FileNumber = contact.FileNumber,
            Front = contact.Front,
            Back = contact.Back,
            CreatedAt = contact.CreatedAt,
            UpdatedAt = contact.UpdatedAt
        };
    }
}
