// Controllers/SlabsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PikeSlabApi.Data;
using PikeSlabApi.DTOs;
using PikeSlabApi.Models;

namespace PikeSlabApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SlabsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SlabsController(AppDbContext context)
    {
        _context = context;
    }

    // Part 3 Quick Fix: Explicitly mapped route with async execution
    [HttpGet("todays-slabs")]
    public async Task<IActionResult> GetTodaysSlabs()
    {
        var today = DateTime.Today.Date;

        var result = await _context.Slabs
            .Where(s => s.UpdatedAt.Date == today)
            .Select(s => new SlabDto
            {
                SlabId = s.SlabId,
                Status = s.Status,
                // Fixed table naming to match singular AppDbContext property
                LastEvents = _context.SlabStatusLogs.Count(l => l.SlabId == s.SlabId)
            })
            .ToListAsync(); // Keeps pipeline asynchronously clean

        return Ok(result);
    }

    // POST: api/slabs/ingest
    [HttpPost("ingest")]
    public async Task<IActionResult> Ingest([FromBody] SlabIngestDto dto)
    {
        if (!Enum.TryParse<SlabStatus>(dto.Status, true, out var parsedStatus))
        {
            return BadRequest("Invalid Status value.");
        }

        //try
        //{
        //    var slab = await _context.Slabs.FirstOrDefaultAsync(s => s.SlabId == dto.SlabId);

        //    if (slab == null)
        //    {
        //        slab = new Slab
        //        {
        //            SlabId = dto.SlabId,
        //            Weight = dto.Weight,
        //            Length = dto.Length,
        //            Width = dto.Width,
        //            Status = parsedStatus,
        //            UpdatedAt = DateTime.UtcNow
        //        };
        //        _context.Slabs.Add(slab);
        //    }
        //    else
        //    {
        //        slab.Weight = dto.Weight;
        //        slab.Length = dto.Length;
        //        slab.Width = dto.Width;
        //        slab.Status = parsedStatus;
        //        slab.UpdatedAt = DateTime.UtcNow;
        //        _context.Slabs.Update(slab);
        //    }

        //    await _context.SaveChangesAsync();
        //    return Ok(slab);
        //}
        //catch (DbUpdateConcurrencyException)
        //{
        //    return Conflict(new { message = $"Conflict detected for Slab {dto.SlabId}. Upstream data sync collision encountered." });
        //}

        try
        {
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_IngestSlab @p0, @p1, @p2, @p3, @p4",
                dto.SlabId, dto.Weight, dto.Length, dto.Width, parsedStatus);

            return Ok(new { message = "Successfully processed via SP" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    // GET: api/slabs/{slabId}
    [HttpGet("{slabId}")]
    public async Task<IActionResult> GetById(string slabId)
    {
        var slab = await _context.Slabs.FirstOrDefaultAsync(s => s.SlabId == slabId);
        if (slab == null) return NotFound();
        return Ok(slab);
    }

    // GET: api/slabs
    [HttpGet]
    public async Task<IActionResult> GetFiltered([FromQuery] string? status, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var query = _context.Slabs.AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<SlabStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(s => s.Status == parsedStatus);
        }

        if (from.HasValue)
        {
            query = query.Where(s => s.UpdatedAt.Date >= from.Value.Date);
        }

        if (to.HasValue)
        {
            query = query.Where(s => s.UpdatedAt.Date <= to.Value.Date);
        }


        return Ok(await query.ToListAsync());
    }

    // POST: api/slabs/simulate-concurrency
    [HttpPost("simulate-concurrency")]
    public async Task<IActionResult> SimulateConcurrency([FromQuery] string targetSlabId)
    {
        var httpClient = new HttpClient { BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}") };
        var statuses = new[] { "InProduction", "Rolled", "Shipped" };
        var tasks = new List<Task<HttpResponseMessage>>();

        for (int i = 0; i < 20; i++)
        {
            var payload = new SlabIngestDto
            {
                SlabId = targetSlabId,
                Weight = 20000 + (i * 10),
                Length = 11000 + i,
                Width = 1200,
                Status = statuses[i % statuses.Length]
            };

            tasks.Add(httpClient.PostAsJsonAsync("/api/slabs/ingest", payload));
        }

        var responses = await Task.WhenAll(tasks);

        int successCount = responses.Count(r => r.IsSuccessStatusCode);
        int conflictCount = responses.Count(r => r.StatusCode == System.Net.HttpStatusCode.Conflict);

        return Ok(new
        {
            TotalRequestsRun = 20,
            SuccessfulUpserts = successCount,
            ConflictsDeliberatelyHandled = conflictCount
        });
    }
}