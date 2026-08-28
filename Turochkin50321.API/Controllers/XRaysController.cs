using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Models;
using Turochkin50321.Domain.Entities;



[Route("api/[controller]")]
[ApiController]
public class XRaysController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public XRaysController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET: api/XRays
    [HttpGet]
    public async Task<ActionResult<ResponseData<ListModel<EquipmentModel>>>> GetXRay(
        string? category,
        int pageNo = 1,
        int pageSize = 3)
    {
        var result = new ResponseData<ListModel<EquipmentModel>>();

        var data = _context.XRays
    .Include(x => x.Category)
    .Include(x => x.ManufacturerEntity)
    .Where(x => String.IsNullOrEmpty(category)
             || x.Category.NormalizedName.Equals(category));

        int totalPages =
            (int)Math.Ceiling(data.Count() / (double)pageSize);

        if (pageNo > totalPages)
            pageNo = totalPages;

        var listData = new ListModel<EquipmentModel>()
        {
            Items = await data
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(),

            CurrentPage = pageNo,
            TotalPages = totalPages
        };

        result.Data = listData;

        if (data.Count() == 0)
        {
            result.Success = false;
            result.ErrorMessage =
                "Нет объектов выбранной категории";
        }

        return result;
    }

    // GET: api/XRays/all
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<EquipmentModel>>> GetAllEquipmentModels()
    {
        return await _context.XRays
            .Include(x => x.Category)
            .Include(x => x.ManufacturerEntity)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    // GET: api/XRay/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseData<EquipmentModel>>> GetXRay(int id)
    {
        var xray = await _context.XRays
    .Include(x => x.Category)
    .Include(x => x.ManufacturerEntity)
    .FirstOrDefaultAsync(x => x.Id == id);

        if (xray == null)
        {
            return new ResponseData<EquipmentModel>
            {
                Success = false,
                ErrorMessage = "Не найден"
            };
        }

        return new ResponseData<EquipmentModel>
        {
            Data = xray,
            Success = true
        };
    }

    // PUT: api/XRay/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutXRay(int? id, EquipmentModel xray)
    {
        if (id != xray.Id)
        {
            return BadRequest();
        }

        _context.Entry(xray).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!XRayExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/XRay
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<EquipmentModel>> PostXRay(EquipmentModel xray)
    {
        _context.XRays.Add(xray);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetXRay", new { id = xray.Id }, xray);
    }

    // DELETE: api/XRay/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteXRay(int id)
    {
        var xray = await _context.XRays
            .FirstOrDefaultAsync(x => x.Id == id);

        if (xray == null)
        {
            return NotFound(
                "Модель оборудования не найдена.");
        }


        // Проверяем, есть ли зарегистрированные аппараты этой модели
        var hasRegisteredEquipment =
            await _context.Equipments
                .AnyAsync(e => e.EquipmentModelId == id);

        if (hasRegisteredEquipment)
        {
            return Conflict(
                "Невозможно удалить модель оборудования, " +
                "поскольку существуют зарегистрированные аппараты этой модели.");
        }


        try
        {
            _context.XRays.Remove(xray);

            await _context.SaveChangesAsync();

            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict(
                "Невозможно удалить модель оборудования, " +
                "поскольку она используется другими объектами системы.");
        }
    }

    [HttpPost("{id}")]
    public async Task<IActionResult> SaveImage(int id, IFormFile image)
    {
        var xray = await _context.XRays.FindAsync(id);
        if(xray == null)
        {
            return NotFound();
        }

        var imagesPath = Path.Combine(_env.WebRootPath, "Images");
        var randomName = Path.GetRandomFileName();
        var extension = Path.GetExtension(image.FileName);
        var fileName = Path.ChangeExtension(randomName, extension);
        var filePath = Path.Combine(imagesPath, fileName);
        using var stream = System.IO.File.OpenWrite(filePath);
        await image.CopyToAsync(stream);
        var host = "https://" + Request.Host;
        var url = $"{host}/Images/{fileName}";
        xray.Image = url;
        await _context.SaveChangesAsync();
        return Ok();
    }

    private bool XRayExists(int? id)
    {
        return id.HasValue &&
               _context.XRays.Any(e => e.Id == id.Value);
    }

}


