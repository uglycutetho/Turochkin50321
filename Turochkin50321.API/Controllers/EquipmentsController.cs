using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;
using Turochkin50321.Domain.Models;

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
    public async Task<ActionResult<ResponseData<ListModel<Equipment>>>>
        GetEquipments(
            string? search,
            int? statusId,
            int? manufacturerId,
            int? categoryId,
            int pageNo = 1,
            int pageSize = 5)
    {
        var query = _context.Equipments
            .Include(e => e.EquipmentModel)
                .ThenInclude(m => m.ManufacturerEntity)
            .Include(e => e.EquipmentModel)
                .ThenInclude(m => m.Category)
            .Include(e => e.EquipmentStatus)
            .AsQueryable();

        // Поиск
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();

            query = query.Where(e =>
                e.SerialNumber.ToLower().Contains(search) ||

                (e.InventoryNumber != null &&
                 e.InventoryNumber.ToLower().Contains(search)) ||

                (e.EquipmentModel != null &&
                 e.EquipmentModel.Name.ToLower().Contains(search)));
        }

        // Фильтр по статусу
        if (statusId.HasValue)
        {
            query = query.Where(e =>
                e.EquipmentStatusId == statusId.Value);
        }
        // Фильтр по производителю
        if (manufacturerId.HasValue)
        {
            query = query.Where(e =>
                e.EquipmentModel != null &&
                e.EquipmentModel.ManufacturerId == manufacturerId.Value);
        }

        // Фильтр по категории
        if (categoryId.HasValue)
        {
            query = query.Where(e =>
                e.EquipmentModel != null &&
                e.EquipmentModel.CategoryId == categoryId.Value);
        }

        // Общее количество записей после фильтрации
        var totalCount =
            await query.CountAsync();

        var totalPages =
            (int)Math.Ceiling(
                totalCount / (double)pageSize);

        // Защита от некорректного номера страницы
        if (pageNo < 1)
        {
            pageNo = 1;
        }

        if (totalPages > 0 &&
            pageNo > totalPages)
        {
            pageNo = totalPages;
        }

        // Получаем только нужную страницу
        var equipments = await query
            .OrderBy(e => e.Id)
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new ResponseData<ListModel<Equipment>>
        {
            Success = true,

            Data = new ListModel<Equipment>
            {
                Items = equipments,
                CurrentPage = pageNo,
                TotalPages = totalPages
            }
        };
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

        // Проверяем наличие технического обслуживания
        var hasMaintenance =
            await _context.MaintenanceRecords
                .AnyAsync(m => m.EquipmentId == id);

        if (hasMaintenance)
        {
            return Conflict(
                "Нельзя удалить оборудование, для которого уже зарегистрировано техническое обслуживание.");
        }

        // Проверяем наличие ремонтов
        var hasRepairs =
            await _context.RepairRecords
                .AnyAsync(r => r.EquipmentId == id);

        if (hasRepairs)
        {
            return Conflict(
                "Нельзя удалить оборудование, для которого уже зарегистрированы ремонты.");
        }

        // Получаем всю историю жизненного цикла
        var lifecycleEvents =
            await _context.LifecycleEvents
                .Where(e => e.EquipmentId == id)
                .OrderBy(e => e.EventDate)
                .ThenBy(e => e.Id)
                .ToListAsync();

        // Разрешаем удаление только если история отсутствует
        // или содержит только первоначальную регистрацию
        var significantEvents = lifecycleEvents
            .Where(e =>
                e.EventType != "Регистрация")
            .ToList();

        if (significantEvents.Any())
        {
            return Conflict(
                "Нельзя удалить оборудование, для которого уже существует история жизненного цикла. " +
                "Для завершения эксплуатации используйте соответствующий статус.");
        }

        // Удаляем первоначальное событие регистрации
        if (lifecycleEvents.Any())
        {
            _context.LifecycleEvents.RemoveRange(lifecycleEvents);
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