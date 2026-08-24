using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LifecycleEventsController : ControllerBase
{
    private readonly AppDbContext _context;

    public LifecycleEventsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/LifecycleEvents
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LifecycleEvent>>> GetLifecycleEvents()
    {
        return await _context.LifecycleEvents
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Equipment)
                .ThenInclude(eq => eq.EquipmentModel)
            .OrderByDescending(e => e.EventDate)
            .ToListAsync();
    }

    // GET: api/LifecycleEvents/5
    [HttpGet("{id}")]
    public async Task<ActionResult<LifecycleEvent>> GetLifecycleEvent(int id)
    {
        var lifecycleEvent = await _context.LifecycleEvents
            .Include(e => e.EquipmentStatus)
            .Include(e => e.Equipment)
                .ThenInclude(eq => eq.EquipmentModel)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (lifecycleEvent == null)
        {
            return NotFound();
        }

        return lifecycleEvent;
    }

    // GET: api/LifecycleEvents/equipment/5
    [HttpGet("equipment/{equipmentId}")]
    public async Task<ActionResult<IEnumerable<LifecycleEvent>>>
        GetLifecycleEventsByEquipment(int equipmentId)
    {
        var equipmentExists = await _context.Equipments
            .AnyAsync(e => e.Id == equipmentId);

        if (!equipmentExists)
        {
            return NotFound("Оборудование не найдено.");
        }

        return await _context.LifecycleEvents
            .Where(e => e.EquipmentId == equipmentId)
            .Include(e => e.EquipmentStatus)
            .OrderByDescending(e => e.EventDate)
            .ToListAsync();
    }
}