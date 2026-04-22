using System;
using APITest.Services;
using MediatR;

namespace APITest.Features.Employees.DeleteEmployee;

public class DeleteEmployeeHandler : IRequestHandler<DeleteEmployeeCommand, Unit>
{
    private readonly IDataService _dataService;

    public DeleteEmployeeHandler(IDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<Unit> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        // Validate ID input
        if (request.Id <= 0)
        {
            throw new ArgumentException("Employee ID must be a positive number.", nameof(request.Id));
        }

        // Check if employee exists
        var existingEmployee = await _dataService.GetByIdAsync(request.Id);
        if (existingEmployee == null)
        {
            throw new InvalidOperationException($"Employee with id {request.Id} not found.");
        }

        // Delete the employee
        var deleteSuccess = await _dataService.DeleteAsync(request.Id);
        if (!deleteSuccess)
        {
            throw new InvalidOperationException($"Failed to delete employee with id {request.Id}. Please try again.");
        }

        return Unit.Value;
    }
}
