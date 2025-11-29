using Microsoft.AspNetCore.Mvc;
using AyarPlusContactAPI.Models.DTOs;
using AyarPlusContactAPI.Services;

namespace AyarPlusContactAPI.Controllers;

/// <summary>
/// RESTful API controller for Contact management
/// </summary>
[ApiController]
[Route("api/contacts")]
[Produces("application/json")]
public class ContactsController : ControllerBase
{
    private readonly IContactService _contactService;
    private readonly ILogger<ContactsController> _logger;

    public ContactsController(IContactService contactService, ILogger<ContactsController> logger)
    {
        _contactService = contactService;
        _logger = logger;
    }

    /// <summary>
    /// Get all contacts with pagination
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="per_page">Items per page (default: 15)</param>
    /// <param name="type">Filter by contact type</param>
    /// <param name="search">Search in name, email, or phone</param>
    /// <returns>Paginated list of contacts</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponseDto<ContactResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedResponseDto<ContactResponseDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int per_page = 15,
        [FromQuery] string? type = null,
        [FromQuery] string? search = null)
    {
        if (page < 1)
        {
            return BadRequest(new { message = "Page must be greater than 0" });
        }

        if (per_page < 1 || per_page > 100)
        {
            return BadRequest(new { message = "Per page must be between 1 and 100" });
        }

        var result = await _contactService.GetAllAsync(page, per_page, type, search);
        return Ok(result);
    }

    /// <summary>
    /// Get a single contact by ID
    /// </summary>
    /// <param name="id">Contact ID</param>
    /// <returns>Contact details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ContactRootObject), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContactRootObject>> GetById(int id)
    {
        var contact = await _contactService.GetByIdAsync(id);
        
        if (contact == null)
        {
            return NotFound(new { message = $"Contact with ID {id} not found" });
        }

        return Ok(new ContactRootObject { Data = contact });
    }

    /// <summary>
    /// Create a new contact
    /// Supports both application/json and multipart/form-data
    /// </summary>
    /// <param name="dto">Contact data</param>
    /// <returns>Created contact</returns>
    [HttpPost]
    [Consumes("application/json", "multipart/form-data")]
    [ProducesResponseType(typeof(ContactRootObject), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContactRootObject>> Create([FromForm] ContactRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var contact = await _contactService.CreateAsync(dto);
            return CreatedAtAction(
                nameof(GetById),
                new { id = contact.Id },
                new ContactRootObject { Data = contact });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating contact");
            return StatusCode(500, new { message = "An error occurred while creating the contact" });
        }
    }

    /// <summary>
    /// Update an existing contact
    /// Supports both application/json and multipart/form-data
    /// </summary>
    /// <param name="id">Contact ID</param>
    /// <param name="dto">Updated contact data</param>
    /// <returns>Updated contact</returns>
    [HttpPut("{id}")]
    [Consumes("application/json", "multipart/form-data")]
    [ProducesResponseType(typeof(ContactRootObject), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContactRootObject>> Update(int id, [FromForm] ContactRequestDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var contact = await _contactService.UpdateAsync(id, dto);
            
            if (contact == null)
            {
                return NotFound(new { message = $"Contact with ID {id} not found" });
            }

            return Ok(new ContactRootObject { Data = contact });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating contact {ContactId}", id);
            return StatusCode(500, new { message = "An error occurred while updating the contact" });
        }
    }

    /// <summary>
    /// Delete a contact (soft delete)
    /// </summary>
    /// <param name="id">Contact ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _contactService.DeleteAsync(id);
        
        if (!result)
        {
            return NotFound(new { message = $"Contact with ID {id} not found" });
        }

        return NoContent();
    }
}
