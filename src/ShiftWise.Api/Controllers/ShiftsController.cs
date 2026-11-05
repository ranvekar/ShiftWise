using Microsoft.AspNetCore.Mvc;
using ShiftWise.Api.Models;
using ShiftWise.Api.Services;

namespace ShiftWise.Api.Controllers;

[ApiController]
[Route("api/shifts")]
public class ShiftsController : ControllerBase
{
    private readonly ShiftStore _store;

    public ShiftsController(ShiftStore store)
    {
        _store = store;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Shift>> GetAll()
    {
        return Ok(_store.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<Shift> GetById(int id)
    {
        var shift = _store.GetById(id);

        if (shift is null)
        {
            return NotFound();
        }

        return Ok(shift);
    }

    [HttpPost]
    public ActionResult<Shift> Create(CreateShiftRequest request)
    {
        var shift = _store.Add(
            request.Start!.Value,
            request.End!.Value);

        return CreatedAtAction(
            nameof(GetById),
            new { id = shift.Id },
            shift);
    }
}