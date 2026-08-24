using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EquipmentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EquipmentsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Equipments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Equipment>>> GetEquipments()
    {
        return await _context.Equipments
            .Include(e => e.EquipmentModel)
            .ThenInclude(m => m.ManufacturerEntity)
            .Include(e => e.EquipmentModel)
            .ThenInclude(m => m.Category)
            .Include(e => e.EquipmentStatus)
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    // GET: api/Equipments/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Equipment>> GetEquipment(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.EquipmentModel)
            .ThenInclude(m => m.ManufacturerEntity)
            .Include(e => e.EquipmentModel)
            .ThenInclude(m => m.Category)
            .Include(e => e.EquipmentStatus)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound();
        }

        return equipment;
    }

    // POST: api/Equipments
    [HttpPost]
    public async Task<ActionResult<Equipment>> PostEquipment(Equipment equipment)
    {
        if (await _context.Equipments
            .AnyAsync(e => e.SerialNumber == equipment.SerialNumber))
        {
            return Conflict(
                "Аппарат с таким серийным номером уже зарегистрирован.");
        }

        var modelExists = await _context.XRays
            .AnyAsync(m => m.Id == equipment.EquipmentModelId);

        if (!modelExists)
        {
            return BadRequest("Указанная модель оборудования не найдена.");
        }

        var status = await _context.EquipmentStatuses
            .FirstOrDefaultAsync(s =>
                s.Id == equipment.EquipmentStatusId);

        if (status == null)
        {
            return BadRequest("Указанный статус не найден.");
        }

        if (!status.IsActive)
        {
            return BadRequest(
                "Нельзя назначить неактивный статус.");
        }

        equipment.InventoryNumber = null;

        _context.Equipments.Add(equipment);

        await _context.SaveChangesAsync();

        equipment.InventoryNumber =
            $"INV-{DateTime.Now.Year}-{equipment.Id:D4}";

        // Автоматически создаём первое событие жизненного цикла
        var lifecycleEvent = new LifecycleEvent
        {
            EquipmentId = equipment.Id,
            EventDate = DateTime.Now,
            EventType = "Регистрация",
            Description =
                $"Оборудование зарегистрировано в системе. " +
                $"Присвоен инвентарный номер {equipment.InventoryNumber}.",
            EquipmentStatusId = equipment.EquipmentStatusId
        };

        _context.LifecycleEvents.Add(lifecycleEvent);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetEquipment),
            new { id = equipment.Id },
            equipment);
    }

    // PUT: api/Equipments/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEquipment(
    int id,
    Equipment equipment)
    {
        if (id != equipment.Id)
        {
            return BadRequest();
        }

        var existingEquipment =
            await _context.Equipments.FindAsync(id);

        if (existingEquipment == null)
        {
            return NotFound();
        }

        var serialNumberExists = await _context.Equipments
            .AnyAsync(e =>
                e.SerialNumber == equipment.SerialNumber
                && e.Id != id);

        if (serialNumberExists)
        {
            return Conflict(
                "Аппарат с таким серийным номером уже зарегистрирован.");
        }

        var modelExists = await _context.XRays
            .AnyAsync(m => m.Id == equipment.EquipmentModelId);

        if (!modelExists)
        {
            return BadRequest(
                "Указанная модель оборудования не найдена.");
        }

        var newStatus = await _context.EquipmentStatuses
            .FirstOrDefaultAsync(s =>
                s.Id == equipment.EquipmentStatusId);

        if (newStatus == null)
        {
            return BadRequest("Указанный статус не найден.");
        }

        if (!newStatus.IsActive)
        {
            return BadRequest(
                "Нельзя назначить неактивный статус.");
        }

        // Запоминаем старый статус ДО изменения
        var oldStatusId =
            existingEquipment.EquipmentStatusId;

        EquipmentStatus? oldStatus = null;

        if (oldStatusId != equipment.EquipmentStatusId)
        {
            oldStatus = await _context.EquipmentStatuses
                .FindAsync(oldStatusId);
        }

        existingEquipment.EquipmentModelId =
            equipment.EquipmentModelId;

        existingEquipment.SerialNumber =
            equipment.SerialNumber;

        // InventoryNumber не изменяем

        existingEquipment.EquipmentStatusId =
            equipment.EquipmentStatusId;

        existingEquipment.DeliveryDate =
            equipment.DeliveryDate;

        existingEquipment.CommissioningDate =
            equipment.CommissioningDate;

        existingEquipment.Location =
            equipment.Location;

        existingEquipment.Notes =
            equipment.Notes;

        // Если статус изменился — записываем событие
        if (oldStatusId != equipment.EquipmentStatusId)
        {
            var lifecycleEvent = new LifecycleEvent
            {
                EquipmentId = existingEquipment.Id,
                EventDate = DateTime.Now,
                EventType = "Изменение статуса",
                Description =
                    $"Статус изменён с " +
                    $"«{oldStatus?.Name ?? "Неизвестно"}» " +
                    $"на «{newStatus.Name}».",
                EquipmentStatusId =
                    equipment.EquipmentStatusId
            };

            _context.LifecycleEvents.Add(lifecycleEvent);
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/Equipments/5/decommission
    [HttpPost("{id}/decommission")]
    public async Task<IActionResult> DecommissionEquipment(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.EquipmentStatus)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (equipment == null)
        {
            return NotFound("Оборудование не найдено.");
        }

        var decommissionedStatus = await _context.EquipmentStatuses
            .FirstOrDefaultAsync(s => s.Name == "Списано");

        if (decommissionedStatus == null)
        {
            return BadRequest(
                "Статус «Списано» не найден в справочнике.");
        }

        if (equipment.EquipmentStatusId == decommissionedStatus.Id)
        {
            return BadRequest(
                "Оборудование уже списано.");
        }

        var oldStatusName =
            equipment.EquipmentStatus?.Name ?? "Неизвестно";

        equipment.EquipmentStatusId =
            decommissionedStatus.Id;

        var lifecycleEvent = new LifecycleEvent
        {
            EquipmentId = equipment.Id,
            EventDate = DateTime.Now,
            EventType = "Списание",
            Description =
                $"Оборудование списано. Предыдущий статус: «{oldStatusName}».",
            EquipmentStatusId = decommissionedStatus.Id
        };

        _context.LifecycleEvents.Add(lifecycleEvent);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Equipments/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipment(int id)
    {
        var equipment =
            await _context.Equipments.FindAsync(id);

        if (equipment == null)
        {
            return NotFound();
        }

        // Если у оборудования уже есть история жизненного цикла,
        // физическое удаление запрещаем
        var hasLifecycleEvents =
            await _context.LifecycleEvents
                .AnyAsync(e => e.EquipmentId == id);

        if (hasLifecycleEvents)
        {
            return Conflict(
                "Нельзя удалить оборудование, для которого уже существует история жизненного цикла. " +
                "Для завершения эксплуатации используйте соответствующий статус.");
        }

        _context.Equipments.Remove(equipment);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(
                "Оборудование связано с другими данными системы и не может быть удалено.");
        }

        return NoContent();
    }
}