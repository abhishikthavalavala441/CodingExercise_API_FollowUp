using System;
using APITest.Models;
using APITest.Services;
using MediatR;

namespace APITest.Features.Employees.UpdateEmployee;

public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, Employee>
{
    private readonly IDataService _dataService;

    public UpdateEmployeeHandler(IDataService dataService)
    {
        _dataService = dataService;
    }
    
    public async Task<Employee> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        // Validate ID input
        if (request.Id <= 0)
        {
            throw new ArgumentException("Employee ID must be a positive number.", nameof(request.Id));
        }

        // Validate employee input data
        if (request.Employee == null)
        {
            throw new ArgumentNullException(nameof(request.Employee), "Employee data cannot be null.");
        }

        ValidateEmployeeData(request.Employee);

        // Retrieve existing employee
        var existingEmployee = await _dataService.GetByIdAsync(request.Id);
        if (existingEmployee == null)
        {
            throw new InvalidOperationException($"Employee with id {request.Id} not found.");
        }
        
        // Update employee properties
        existingEmployee.Name = request.Employee.Name;
        existingEmployee.Email = request.Employee.Email;
        existingEmployee.Hours = request.Employee.Hours;
        existingEmployee.Rate = request.Employee.Rate;
        
        // Persist changes
        var updateSuccess = await _dataService.UpdateAsync(request.Id, existingEmployee);
        if (!updateSuccess)
        {
            throw new InvalidOperationException($"Failed to update employee with id {request.Id}. Please try again.");
        }
        
        return existingEmployee;
    }

    private void ValidateEmployeeData(UpdateEmployeeDto employee)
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
