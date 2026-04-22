using System;
using APITest.Services;
using MediatR;

namespace APITest.Features.Employees.GetAll;

public class GetTotalCostHandler : IRequestHandler<GetTotalCostQuery, decimal>
{
    private readonly IDataService _dataService;

    public GetTotalCostHandler(IDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<decimal> Handle(GetTotalCostQuery request, CancellationToken cancellationToken)
    {
        var employees = await _dataService.GetAllAsync();
        return employees.Sum(e => e.Hours * e.Rate);
    }
}
