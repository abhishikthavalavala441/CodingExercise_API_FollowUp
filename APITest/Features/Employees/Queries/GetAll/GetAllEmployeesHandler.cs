using System;
using APITest.Models;
using APITest.Services;
using MediatR;

namespace APITest.Features.Employees.GetAll;

public class GetAllEmployeesHandler : IRequestHandler<GetAllEmployeesQuery, IEnumerable<Employee>>
{
    private readonly IDataService _dataService;

    public GetAllEmployeesHandler(IDataService dataService)
    {
        _dataService = dataService;
    }
    public async Task<IEnumerable<Employee>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
    {
        return await _dataService.GetAllAsync();
    }
}
