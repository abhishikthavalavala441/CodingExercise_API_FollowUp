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
}
