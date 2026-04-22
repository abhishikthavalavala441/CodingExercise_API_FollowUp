using System;
using APITest.Models;
using APITest.Services;
using MediatR;

namespace APITest.Features.Employees.GetById;

public class GetEmployeeByIdHandler : IRequestHandler<GetEmployeeByIdQuery, Employee>
{
    private readonly IDataService _dataService;

    public GetEmployeeByIdHandler(IDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<Employee> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        // Validate ID input
        if (request.Id <= 0)
        {
            throw new ArgumentException("Employee ID must be a positive number.", nameof(request.Id));
        }

        // Retrieve employee by ID
        var employee = await _dataService.GetByIdAsync(request.Id);
        if (employee == null)
        {
            throw new InvalidOperationException($"Employee with id {request.Id} not found.");
        }

        return employee;
    }
}
