using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Turochkin50321.API.Data;
using Turochkin50321.Domain.Models;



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

    // GET: api/XRay
    [HttpGet]
    public async Task<ActionResult<ResponseData<ListModel<XRay>>>> GetXRay(
        string? category,
        int pageNo = 1,
        int pageSize = 3)
    {
        var result = new ResponseData<ListModel<XRay>>();

        var data = _context.XRays
            .Include(x => x.Category)
            .Where(x => String.IsNullOrEmpty(category)
                     || x.Category.NormalizedName.Equals(category));

        int totalPages =
            (int)Math.Ceiling(data.Count() / (double)pageSize);

        if (pageNo > totalPages)
            pageNo = totalPages;

        var listData = new ListModel<XRay>()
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

    // GET: api/XRay/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseData<XRay>>> GetXRay(int id)
    {
        var xray = await _context.XRays
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (xray == null)
        {
            return new ResponseData<XRay>
            {
                Success = false,
                ErrorMessage = "Не найден"
            };
        }

        return new ResponseData<XRay>
        {
            Data = xray,
            Success = true
        };
    }

    // PUT: api/XRay/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutXRay(int? id, XRay xray)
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
    public async Task<ActionResult<XRay>> PostXRay(XRay xray)
    {
        _context.XRays.Add(xray);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetXRay", new { id = xray.Id }, xray);
    }

    // DELETE: api/XRay/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteXRay(int? id)
    {
        var xray = await _context.XRays.FindAsync(id);
        if (xray == null)
        {
            return NotFound();
        }

        _context.XRays.Remove(xray);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool XRayExists(int? id)
    {
        return _context.XRays.Any(e => e.Id == id);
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
}
