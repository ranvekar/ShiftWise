using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShiftWise.Api.Data;
using ShiftWise.Api.Models;

namespace ShiftWise.Api.Controllers;

[ApiController]
[Route("api/shifts")]
public class ShiftsController : ControllerBase
{
    private readonly ShiftWiseDbContext _db;

    public ShiftsController(ShiftWiseDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Shift>>> GetAll()
    {
        var shifts = await _db.Shifts
            .AsNoTracking()
            .OrderBy(shift => shift.Id)
            .ToListAsync();

        return Ok(shifts);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Shift>> GetById(int id)
    {
        var shift = await _db.Shifts
            .AsNoTracking()
            .FirstOrDefaultAsync(shift => shift.Id == id);

        if (shift is null)
        {
            return NotFound();
        }

        return Ok(shift);
    }

    [HttpPost]
    public async Task<ActionResult<Shift>> Create(
        CreateShiftRequest request)
    {
        var shift = new Shift
        {
            Start = request.Start!.Value,
            End = request.End!.Value
        };

        _db.Shifts.Add(shift);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = shift.Id },
            shift);
    }
}