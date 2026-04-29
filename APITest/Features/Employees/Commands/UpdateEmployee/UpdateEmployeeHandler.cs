using APITest.Models;
using APITest.Services;
using AutoMapper;
using MediatR;

namespace APITest.Features.Employees.UpdateEmployee;

// Handles updating an existing employee.
// Input validation is handled by UpdateEmployeeCommandValidator via the pipeline,
// so this handler only focuses on existence check, mapping, and persisting changes.
public class UpdateEmployeeHandler : IRequestHandler<UpdateEmployeeCommand, Employee>
{
    private readonly IDataService _dataService;
    private readonly IMapper _mapper;

    public UpdateEmployeeHandler(IDataService dataService, IMapper mapper)
    {
        _dataService = dataService;
        _mapper = mapper;
    }

    public async Task<Employee> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        // Ensure the employee exists before attempting an update
        var existingEmployee = await _dataService.GetByIdAsync(request.Id);
        if (existingEmployee == null)
            throw new InvalidOperationException($"Employee with id {request.Id} not found.");

        // Apply updated values from the DTO onto the existing employee object (Id is preserved)
        _mapper.Map(request.Employee, existingEmployee);

        var updateSuccess = await _dataService.UpdateAsync(request.Id, existingEmployee);
        if (!updateSuccess)
            throw new InvalidOperationException($"Failed to update employee with id {request.Id}. Please try again.");

        return existingEmployee;
    }
}
