using ShiftWise.Api.Models;

namespace ShiftWise.Api.Services;

public class EmployeeStore
{
    private readonly object _lock = new();
    private readonly List<Employee> _employees =
    [
        new Employee { Id = 1, Name = "Anna" },
        new Employee { Id = 2, Name = "Ben" }
    ];

    private int _nextId = 3;

    public Employee[] GetAll()
    {
        lock (_lock)
        {
            return _employees.ToArray();
        }
    }

    public Employee? GetById(int id)
    {
        lock (_lock)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }
    }

    public Employee Add(string name)
    {
        lock (_lock)
        {
            var employee = new Employee
            {
                Id = _nextId++,
                Name = name.Trim()
            };

            _employees.Add(employee);
            return employee;
        }
    }
}