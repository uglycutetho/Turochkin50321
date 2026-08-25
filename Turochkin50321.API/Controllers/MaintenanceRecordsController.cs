using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MaintenanceRecordsController : ControllerBase
{
    private readonly AppDbContext _context;

    public MaintenanceRecordsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/MaintenanceRecords
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MaintenanceRecord>>>
        GetMaintenanceRecords()
    {
        return await _context.MaintenanceRecords
            .Include(m => m.Equipment)
                .ThenInclude(e => e.EquipmentModel)
            .OrderByDescending(m => m.MaintenanceDate)
            .ToListAsync();
    }

    // GET: api/MaintenanceRecords/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MaintenanceRecord>>
        GetMaintenanceRecord(int id)
    {
        var record = await _context.MaintenanceRecords
            .Include(m => m.Equipment)
                .ThenInclude(e => e.EquipmentModel)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (record == null)
        {
            return NotFound();
        }

        return record;
    }

    // GET: api/MaintenanceRecords/equipment/5
    [HttpGet("equipment/{equipmentId}")]
    public async Task<ActionResult<IEnumerable<MaintenanceRecord>>>
        GetMaintenanceRecordsByEquipment(int equipmentId)
    {
        var equipmentExists =
            await _context.Equipments.AnyAsync(e => e.Id == equipmentId);

        if (!equipmentExists)
        {
            return NotFound("Оборудование не найдено.");
        }

        return await _context.MaintenanceRecords
            .Where(m => m.EquipmentId == equipmentId)
            .OrderByDescending(m => m.MaintenanceDate)
            .ToListAsync();
    }

    // POST: api/MaintenanceRecords
    [HttpPost]
    public async Task<ActionResult<MaintenanceRecord>>
        PostMaintenanceRecord(MaintenanceRecord record)
    {
        var equipment = await _context.Equipments
            .Include(e => e.EquipmentStatus)
            .FirstOrDefaultAsync(e => e.Id == record.EquipmentId);

        if (equipment == null)
        {
            return BadRequest("Указанное оборудование не найдено.");
        }

        if (equipment.EquipmentStatus?.Name == "Списано")
        {
            return BadRequest(
                "Нельзя зарегистрировать техническое обслуживание для списанного оборудования.");
        }

        if (record.MaintenanceDate == default)
        {
            return BadRequest(
                "Необходимо указать дату технического обслуживания.");
        }

        if (string.IsNullOrWhiteSpace(record.MaintenanceType))
        {
            return BadRequest(
                "Необходимо указать вид технического обслуживания.");
        }

        if (string.IsNullOrWhiteSpace(record.Description))
        {
            return BadRequest(
                "Необходимо указать выполненные работы.");
        }

        if (string.IsNullOrWhiteSpace(record.Result))
        {
            return BadRequest(
                "Необходимо указать результат технического обслуживания.");
        }

        _context.MaintenanceRecords.Add(record);

        var lifecycleEvent = new LifecycleEvent
        {
            EquipmentId = equipment.Id,
            EventDate = record.MaintenanceDate,
            EventType = "Техническое обслуживание",
            Description =
                $"{record.MaintenanceType}. " +
                $"{record.Description} " +
                $"Результат: {record.Result}.",
            EquipmentStatusId = equipment.EquipmentStatusId
        };

        _context.LifecycleEvents.Add(lifecycleEvent);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetMaintenanceRecord),
            new { id = record.Id },
            record);
    }

    // PUT: api/MaintenanceRecords/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMaintenanceRecord(
    int id,
    MaintenanceRecord record)
    {
        if (id != record.Id)
        {
            return BadRequest();
        }

        var existingRecord =
            await _context.MaintenanceRecords.FindAsync(id);

        if (existingRecord == null)
        {
            return NotFound();
        }

        var equipment = await _context.Equipments
            .Include(e => e.EquipmentStatus)
            .FirstOrDefaultAsync(e => e.Id == record.EquipmentId);

        if (equipment == null)
        {
            return BadRequest(
                "Указанное оборудование не найдено.");
        }

        if (equipment.EquipmentStatus?.Name == "Списано")
        {
            return BadRequest(
                "Нельзя изменять техническое обслуживание для списанного оборудования.");
        }

        // Запоминаем старые данные, чтобы найти событие
        var oldEquipmentId = existingRecord.EquipmentId;
        var oldMaintenanceDate = existingRecord.MaintenanceDate;

        existingRecord.EquipmentId =
            record.EquipmentId;

        existingRecord.MaintenanceDate =
            record.MaintenanceDate;

        existingRecord.MaintenanceType =
            record.MaintenanceType;

        existingRecord.Description =
            record.Description;

        existingRecord.Result =
            record.Result;

        existingRecord.NextMaintenanceDate =
            record.NextMaintenanceDate;

        existingRecord.Technician =
            record.Technician;

        existingRecord.Notes =
            record.Notes;

        // Ищем ранее созданное событие жизненного цикла
        var lifecycleEvent =
            await _context.LifecycleEvents
                .FirstOrDefaultAsync(e =>
                    e.EquipmentId == oldEquipmentId &&
                    e.EventType == "Техническое обслуживание" &&
                    e.EventDate == oldMaintenanceDate);

        if (lifecycleEvent != null)
        {
            lifecycleEvent.EquipmentId =
                record.EquipmentId;

            lifecycleEvent.EventDate =
                record.MaintenanceDate;

            lifecycleEvent.Description =
                $"{record.MaintenanceType}. " +
                $"{record.Description} " +
                $"Результат: {record.Result}.";

            lifecycleEvent.EquipmentStatusId =
                equipment.EquipmentStatusId;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/MaintenanceRecords/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaintenanceRecord(int id)
    {
        var record =
            await _context.MaintenanceRecords.FindAsync(id);

        if (record == null)
        {
            return NotFound();
        }

        var lifecycleEvent =
            await _context.LifecycleEvents
                .FirstOrDefaultAsync(e =>
                    e.EquipmentId == record.EquipmentId &&
                    e.EventType == "Техническое обслуживание" &&
                    e.EventDate == record.MaintenanceDate);

        if (lifecycleEvent != null)
        {
            _context.LifecycleEvents.Remove(lifecycleEvent);
        }

        _context.MaintenanceRecords.Remove(record);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}