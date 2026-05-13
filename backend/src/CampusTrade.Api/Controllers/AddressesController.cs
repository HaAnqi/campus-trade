using CampusTrade.Application.Abstractions;
using CampusTrade.Api.Auth;
using CampusTrade.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AddressesController(IAddressRepository addresses) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyAddresses(CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var result = await addresses.GetByUserIdAsync(userId, ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAddress(int id, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var address = await addresses.GetByIdAsync(id, ct);
        if (address == null || address.UserId != userId)
            return NotFound();
        return Ok(address);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAddress([FromBody] CreateAddressRequest req, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var address = new Address
        {
            UserId = userId,
            ReceiverName = req.ReceiverName,
            Phone = req.Phone,
            Province = req.Province,
            City = req.City,
            District = req.District,
            Detail = req.Detail,
            IsDefault = req.IsDefault,
            CreatedAt = DateTime.UtcNow
        };
        await addresses.AddAsync(address, ct);
        return CreatedAtAction(nameof(GetAddress), new { id = address.AddressId }, address);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] UpdateAddressRequest req, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var address = await addresses.GetByIdAsync(id, ct);
        if (address == null || address.UserId != userId)
            return NotFound();
        
        address.ReceiverName = req.ReceiverName ?? address.ReceiverName;
        address.Phone = req.Phone ?? address.Phone;
        address.Province = req.Province ?? address.Province;
        address.City = req.City ?? address.City;
        address.District = req.District ?? address.District;
        address.Detail = req.Detail ?? address.Detail;
        address.IsDefault = req.IsDefault;
        
        await addresses.UpdateAsync(address, ct);
        return Ok(address);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAddress(int id, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var address = await addresses.GetByIdAsync(id, ct);
        if (address == null || address.UserId != userId)
            return NotFound();
        
        await addresses.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpPost("{id:int}/default")]
    public async Task<IActionResult> SetDefault(int id, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var address = await addresses.GetByIdAsync(id, ct);
        if (address == null || address.UserId != userId)
            return NotFound();
        
        await addresses.SetDefaultAsync(userId, id, ct);
        return Ok();
    }
}

public class CreateAddressRequest
{
    public string ReceiverName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

public class UpdateAddressRequest
{
    public string? ReceiverName { get; set; }
    public string? Phone { get; set; }
    public string? Province { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? Detail { get; set; }
    public bool IsDefault { get; set; }
}
