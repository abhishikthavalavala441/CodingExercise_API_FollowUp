using System;
using APITest.Services;
using MediatR;

namespace APITest.Features.Employees.GetAll;

public class GetTotalHoursHandler : IRequestHandler<GetTotalHoursQuery, int>
{
    private readonly IDataService _dataService;

    public GetTotalHoursHandler(IDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<int> Handle(GetTotalHoursQuery request, CancellationToken cancellationToken)
    {
        var employees = await _dataService.GetAllAsync();
        return employees.Sum(e => e.Hours);
    }
}
