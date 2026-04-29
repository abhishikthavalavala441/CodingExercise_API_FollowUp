using APITest.Models;
using APITest.Services;
using AutoMapper;
using MediatR;

namespace APITest.Features.Employees.CreateEmployee;

// Handles creation of a new employee.
// Input validation is handled by CreateEmployeeCommandValidator via the pipeline,
// so this handler only focuses on mapping and persisting the data.
public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, Employee>
{
    private readonly IDataService _dataService;
    private readonly IMapper _mapper;

    public CreateEmployeeHandler(IDataService dataService, IMapper mapper)
    {
        _dataService = dataService;
        _mapper = mapper;
    }

    public async Task<Employee> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        // Map the incoming DTO to an Employee model — Id is auto-assigned by the data service
        var employee = _mapper.Map<Employee>(request.Employee);
        return await _dataService.CreateAsync(employee);
    }
}
