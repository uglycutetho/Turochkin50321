using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Entities;

namespace Turochkin50321.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EquipmentRequestsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EquipmentRequestsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/EquipmentRequests
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipmentRequest>>>
        GetEquipmentRequests()
    {
        var requests = await _context.EquipmentRequests
            .Include(r => r.Items)
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync();

        return Ok(requests);
    }


    // GET: api/EquipmentRequests/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EquipmentRequest>>
        GetEquipmentRequest(int id)
    {
        var request = await _context.EquipmentRequests
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request == null)
        {
            return NotFound();
        }

        return Ok(request);
    }


    // POST: api/EquipmentRequests
    [HttpPost]
    public async Task<ActionResult<EquipmentRequest>>
        PostEquipmentRequest(EquipmentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Organization))
        {
            return BadRequest(
                "Необходимо указать организацию.");
        }

        if (string.IsNullOrWhiteSpace(request.ContactPerson))
        {
            return BadRequest(
                "Необходимо указать контактное лицо.");
        }

        if (string.IsNullOrWhiteSpace(request.Phone))
        {
            return BadRequest(
                "Необходимо указать номер телефона.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return BadRequest(
                "Необходимо указать e-mail.");
        }

        request.Items ??= new List<EquipmentRequestItem>();

        foreach (var item in request.Items)
        {
            if (item.EquipmentModelId <= 0)
            {
                return BadRequest(
                    "Указана некорректная модель оборудования.");
            }

            if (item.Quantity <= 0)
            {
                return BadRequest(
                    "Количество оборудования должно быть больше нуля.");
            }

            var equipmentModel =
                await _context.XRays
                    .FirstOrDefaultAsync(m =>
                        m.Id == item.EquipmentModelId);

            if (equipmentModel == null)
            {
                return BadRequest(
                    $"Модель оборудования с Id = {item.EquipmentModelId} не найдена.");
            }

            item.EquipmentModelName =
                equipmentModel.Name;
        }

        request.CreatedDate = DateTime.Now;
        request.Status = "Новая";

        _context.EquipmentRequests.Add(request);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetEquipmentRequest),
            new { id = request.Id },
            request);
    }


    // PUT: api/EquipmentRequests/5/status
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] string status)
    {
        var request =
            await _context.EquipmentRequests
                .FirstOrDefaultAsync(r => r.Id == id);

        if (request == null)
        {
            return NotFound();
        }

        var allowedStatuses = new[]
        {
        "Новая",
        "Закрыта"
    };

        if (!allowedStatuses.Contains(status))
        {
            return BadRequest(
                "Указан недопустимый статус заявки.");
        }

        request.Status = status;

        await _context.SaveChangesAsync();

        return NoContent();
    }


    // DELETE: api/EquipmentRequests/5
    [HttpDelete("{id}")]
    public async Task<IActionResult>
        DeleteEquipmentRequest(int id)
    {
        var request =
            await _context.EquipmentRequests
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == id);

        if (request == null)
        {
            return NotFound();
        }

        _context.EquipmentRequests.Remove(request);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}