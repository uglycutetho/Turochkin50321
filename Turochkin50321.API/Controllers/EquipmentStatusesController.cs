using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EquipmentStatusesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EquipmentStatusesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/EquipmentStatuses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipmentStatus>>> GetEquipmentStatuses()
    {
        return await _context.EquipmentStatuses
            .OrderBy(s => s.Id)
            .ToListAsync();
    }

    // GET: api/EquipmentStatuses/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EquipmentStatus>> GetEquipmentStatus(int id)
    {
        var status = await _context.EquipmentStatuses.FindAsync(id);

        if (status == null)
        {
            return NotFound();
        }

        return status;
    }

    // POST: api/EquipmentStatuses
    [HttpPost]
    public async Task<ActionResult<EquipmentStatus>> PostEquipmentStatus(
        EquipmentStatus status)
    {
        _context.EquipmentStatuses.Add(status);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetEquipmentStatus),
            new { id = status.Id },
            status);
    }

    // PUT: api/EquipmentStatuses/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEquipmentStatus(
        int id,
        EquipmentStatus status)
    {
        if (id != status.Id)
        {
            return BadRequest();
        }

        _context.Entry(status).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EquipmentStatusExists(id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/EquipmentStatuses/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipmentStatus(int id)
    {
        var status = await _context.EquipmentStatuses.FindAsync(id);

        if (status == null)
        {
            return NotFound();
        }

        _context.EquipmentStatuses.Remove(status);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(
                "Нельзя удалить статус, который используется оборудованием.");
        }

        return NoContent();
    }

    private bool EquipmentStatusExists(int id)
    {
        return _context.EquipmentStatuses.Any(s => s.Id == id);
    }
}