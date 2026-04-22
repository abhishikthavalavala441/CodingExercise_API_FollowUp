using System;
using APITest.Models;
using APITest.Services;
using MediatR;

namespace APITest.Features.Employees.CreateEmployee;

public class CraeteEmployeeHandler : IRequestHandler<CreateEmployeeCommand, Employee>
{
    private readonly IDataService _dataService;

    public CraeteEmployeeHandler(IDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<Employee> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        // Validate employee input data
        if (request.Employee == null)
        {
            throw new ArgumentNullException(nameof(request.Employee), "Employee data cannot be null.");
        }

        ValidateEmployeeData(request.Employee);

        var allEmployees = await _dataService.GetAllAsync();
        var employee = new Employee
        {
            Id = allEmployees.Count > 0 ? allEmployees.Max(e => e.Id) + 1 : 1,
            Name = request.Employee.Name,
            Email = request.Employee.Email,
            Hours = request.Employee.Hours,
            Rate = request.Employee.Rate
        };

        return await _dataService.CreateAsync(employee);
    }

    private void ValidateEmployeeData(CreateEmployeeDto employee)
    {
        // Validate Name
        if (string.IsNullOrWhiteSpace(employee.Name))
        {
            throw new ArgumentException("Employee name cannot be empty or whitespace.", nameof(employee.Name));
        }

        if (employee.Name.Length > 100)
        {
            throw new ArgumentException("Employee name cannot exceed 100 characters.", nameof(employee.Name));
        }

        // Validate Email
        if (string.IsNullOrWhiteSpace(employee.Email))
        {
            throw new ArgumentException("Employee email cannot be empty or whitespace.", nameof(employee.Email));
        }

        if (!IsValidEmail(employee.Email))
        {
            throw new ArgumentException("Employee email format is invalid.", nameof(employee.Email));
        }

        // Validate Hours
        if (employee.Hours < 0)
        {
            throw new ArgumentException("Employee hours cannot be negative.", nameof(employee.Hours));
        }

        if (employee.Hours > 168)
        {
            throw new ArgumentException("Employee hours cannot exceed 168 (hours in a week).", nameof(employee.Hours));
        }

        // Validate Rate
        if (employee.Rate < 0)
        {
            throw new ArgumentException("Employee rate cannot be negative.", nameof(employee.Rate));
        }

        if (employee.Rate > 10000)
        {
            throw new ArgumentException("Employee rate seems unusually high. Please verify.", nameof(employee.Rate));
        }
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
