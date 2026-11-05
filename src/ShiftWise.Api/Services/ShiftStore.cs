using ShiftWise.Api.Models;

namespace ShiftWise.Api.Services;

public class ShiftStore
{
    private readonly object _lock = new();
    private readonly List<Shift> _shifts = [];
    private int _nextId = 1;

    public Shift[] GetAll()
    {
        lock (_lock)
        {
            return _shifts.ToArray();
        }
    }

    public Shift? GetById(int id)
    {
        lock (_lock)
        {
            return _shifts.FirstOrDefault(shift => shift.Id == id);
        }
    }

    public Shift Add(DateTimeOffset start, DateTimeOffset end)
    {
        lock (_lock)
        {
            var shift = new Shift
            {
                Id = _nextId++,
                Start = start,
                End = end
            };

            _shifts.Add(shift);
            return shift;
        }
    }
}