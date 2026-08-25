using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RepairRecordsController : ControllerBase
{
    private readonly AppDbContext _context;

    public RepairRecordsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/RepairRecords
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RepairRecord>>> GetRepairRecords()
    {
        return await _context.RepairRecords
            .Include(r => r.Equipment)
                .ThenInclude(e => e.EquipmentModel)
            .Include(r => r.PreviousEquipmentStatus)
            .OrderByDescending(r => r.RepairDate)
            .ToListAsync();
    }

    // GET: api/RepairRecords/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RepairRecord>> GetRepairRecord(int id)
    {
        var record = await _context.RepairRecords
            .Include(r => r.Equipment)
                .ThenInclude(e => e.EquipmentModel)
            .Include(r => r.PreviousEquipmentStatus)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            return NotFound();
        }

        return record;
    }

    // GET: api/RepairRecords/equipment/5
    [HttpGet("equipment/{equipmentId}")]
    public async Task<ActionResult<IEnumerable<RepairRecord>>>
        GetRepairRecordsByEquipment(int equipmentId)
    {
        var equipmentExists =
            await _context.Equipments.AnyAsync(e => e.Id == equipmentId);

        if (!equipmentExists)
        {
            return NotFound("Оборудование не найдено.");
        }

        return await _context.RepairRecords
            .Where(r => r.EquipmentId == equipmentId)
            .Include(r => r.PreviousEquipmentStatus)
            .OrderByDescending(r => r.RepairDate)
            .ToListAsync();
    }

    // POST: api/RepairRecords
    [HttpPost]
    public async Task<ActionResult<RepairRecord>>
        PostRepairRecord(RepairRecord record)
    {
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
                "Нельзя зарегистрировать ремонт для списанного оборудования.");
        }

        // Проверяем, нет ли уже незавершённого ремонта
        var activeRepairExists = await _context.RepairRecords
            .AnyAsync(r =>
                r.EquipmentId == record.EquipmentId &&
                r.Result == "В процессе");

        if (activeRepairExists)
        {
            return Conflict(
                "Для данного оборудования уже зарегистрирован незавершённый ремонт.");
        }

        // Если оборудование уже находится в ремонте,
        // новый ремонт создавать нельзя
        if (equipment.EquipmentStatus?.Name == "В ремонте")
        {
            return Conflict(
                "Оборудование уже находится в ремонте. " +
                "Сначала завершите существующий ремонт.");
        }

        if (record.RepairDate == default)
        {
            return BadRequest(
                "Необходимо указать дату начала ремонта.");
        }

        if (string.IsNullOrWhiteSpace(record.RepairType))
        {
            return BadRequest(
                "Необходимо указать вид ремонта.");
        }

        if (string.IsNullOrWhiteSpace(record.Description))
        {
            return BadRequest(
                "Необходимо указать описание неисправности.");
        }

        if (string.IsNullOrWhiteSpace(record.Result))
        {
            return BadRequest(
                "Необходимо указать результат ремонта.");
        }

        var repairStatus = await _context.EquipmentStatuses
            .FirstOrDefaultAsync(s => s.Name == "В ремонте");

        if (repairStatus == null)
        {
            return BadRequest(
                "Статус «В ремонте» не найден в справочнике.");
        }

        // Запоминаем статус оборудования ДО начала ремонта
        record.PreviousEquipmentStatusId =
            equipment.EquipmentStatusId;

        var previousStatusName =
            equipment.EquipmentStatus?.Name ?? "Неизвестно";

        _context.RepairRecords.Add(record);

        // Если ремонт начат и ещё выполняется
        if (record.Result == "В процессе")
        {
            // Переводим оборудование в статус "В ремонте"
            equipment.EquipmentStatusId =
                repairStatus.Id;

            // Отдельно фиксируем изменение статуса
            var statusEvent = new LifecycleEvent
            {
                EquipmentId = equipment.Id,
                EventDate = DateTime.Now,
                EventType = "Изменение статуса",
                Description =
                    $"В связи с началом ремонта статус оборудования изменён " +
                    $"с «{previousStatusName}» на «В ремонте».",
                EquipmentStatusId = repairStatus.Id
            };

            _context.LifecycleEvents.Add(statusEvent);
        }

        // Фиксируем сам факт ремонта
        var repairEvent = new LifecycleEvent
        {
            EquipmentId = equipment.Id,
            EventDate = record.RepairDate,
            EventType = "Ремонт",
            Description =
                $"{record.RepairType}. " +
                $"{record.Description} " +
                $"Результат: {record.Result}.",
            EquipmentStatusId =
                record.Result == "В процессе"
                    ? repairStatus.Id
                    : equipment.EquipmentStatusId
        };

        _context.LifecycleEvents.Add(repairEvent);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetRepairRecord),
            new { id = record.Id },
            record);
    }

    // PUT: api/RepairRecords/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRepairRecord(
        int id,
        RepairRecord record)
    {
        if (id != record.Id)
        {
            return BadRequest();
        }

        var existingRecord = await _context.RepairRecords
            .FirstOrDefaultAsync(r => r.Id == id);

        if (existingRecord == null)
        {
            return NotFound();
        }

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
                "Нельзя изменять ремонт списанного оборудования.");
        }

        var repairStatus = await _context.EquipmentStatuses
            .FirstOrDefaultAsync(s => s.Name == "В ремонте");

        if (repairStatus == null)
        {
            return BadRequest(
                "Статус «В ремонте» не найден в справочнике.");
        }

        var oldEquipmentId = existingRecord.EquipmentId;
        var oldRepairDate = existingRecord.RepairDate;
        var previousStatusId = existingRecord.PreviousEquipmentStatusId;

        existingRecord.EquipmentId = record.EquipmentId;
        existingRecord.RepairDate = record.RepairDate;
        existingRecord.RepairType = record.RepairType;
        existingRecord.Description = record.Description;
        existingRecord.WorkPerformed = record.WorkPerformed;
        existingRecord.Result = record.Result;
        existingRecord.CompletionDate = record.CompletionDate;
        existingRecord.Technician = record.Technician;
        existingRecord.Cost = record.Cost;
        existingRecord.Notes = record.Notes;

        // PreviousEquipmentStatusId не разрешаем менять вручную

        var lifecycleEvent = await _context.LifecycleEvents
            .FirstOrDefaultAsync(e =>
                e.EquipmentId == oldEquipmentId &&
                e.EventType == "Ремонт" &&
                e.EventDate == oldRepairDate);

        if (record.Result == "В процессе")
        {
            equipment.EquipmentStatusId = repairStatus.Id;
        }
        else if (record.Result == "Завершён успешно")
        {
            if (!record.CompletionDate.HasValue)
            {
                existingRecord.CompletionDate = DateTime.Today;
            }

            if (previousStatusId.HasValue)
            {
                var previousStatus = await _context.EquipmentStatuses
                    .FirstOrDefaultAsync(
                        s => s.Id == previousStatusId.Value);

                equipment.EquipmentStatusId =
                    previousStatusId.Value;

                var statusEvent = new LifecycleEvent
                {
                    EquipmentId = equipment.Id,

                    // Событие смены статуса фиксируем
                    // в фактический момент выполнения операции
                    EventDate = DateTime.Now,

                    EventType = "Изменение статуса",

                    Description =
                        $"Ремонт завершён. Статус оборудования изменён " +
                        $"с «В ремонте» на «{previousStatus?.Name ?? "Неизвестно"}».",

                    EquipmentStatusId =
                        previousStatusId.Value
                };

                _context.LifecycleEvents.Add(statusEvent);
            }
        }

        if (lifecycleEvent != null)
        {
            lifecycleEvent.EquipmentId = record.EquipmentId;
            lifecycleEvent.EventDate = record.RepairDate;
            lifecycleEvent.Description =
                $"{record.RepairType}. " +
                $"{record.Description} " +
                $"Результат: {record.Result}.";

            lifecycleEvent.EquipmentStatusId =
                equipment.EquipmentStatusId;
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/RepairRecords/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRepairRecord(int id)
    {
        var record =
            await _context.RepairRecords.FindAsync(id);

        if (record == null)
        {
            return NotFound();
        }

        var lifecycleEvent =
            await _context.LifecycleEvents
                .FirstOrDefaultAsync(e =>
                    e.EquipmentId == record.EquipmentId &&
                    e.EventType == "Ремонт" &&
                    e.EventDate == record.RepairDate);

        if (lifecycleEvent != null)
        {
            _context.LifecycleEvents.Remove(lifecycleEvent);
        }

        _context.RepairRecords.Remove(record);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}