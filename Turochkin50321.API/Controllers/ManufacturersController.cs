using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ManufacturersController : ControllerBase
{
    private readonly AppDbContext _context;

    public ManufacturersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Manufacturer>>> GetManufacturers()
    {
        return await _context.Manufacturers.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Manufacturer>> GetManufacturer(int id)
    {
        var manufacturer = await _context.Manufacturers.FindAsync(id);

        if (manufacturer == null)
        {
            return NotFound();
        }

        return manufacturer;
    }

    [HttpPost]
    public async Task<ActionResult<Manufacturer>> PostManufacturer(Manufacturer manufacturer)
    {
        _context.Manufacturers.Add(manufacturer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetManufacturer),
            new { id = manufacturer.Id },
            manufacturer);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutManufacturer(int id, Manufacturer manufacturer)
    {
        if (id != manufacturer.Id)
        {
            return BadRequest();
        }

        _context.Entry(manufacturer).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ManufacturerExists(id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteManufacturer(int id)
    {
        var manufacturer = await _context.Manufacturers.FindAsync(id);

        if (manufacturer == null)
        {
            return NotFound();
        }

        _context.Manufacturers.Remove(manufacturer);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ManufacturerExists(int id)
    {
        return _context.Manufacturers.Any(e => e.Id == id);
    }
}