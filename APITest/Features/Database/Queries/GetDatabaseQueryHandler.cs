using MediatR;
using APITest.Models;
using APITest.Services;

namespace APITest.Features.Database.Queries;

public class GetDatabaseQueryHandler : IRequestHandler<GetDatabaseQuery, SampleDatabase>
{
    private readonly IDataService _dataService;

    public GetDatabaseQueryHandler(IDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<SampleDatabase> Handle(GetDatabaseQuery request, CancellationToken cancellationToken)
    {
        return await _dataService.GetDatabaseAsync();
    }
}
