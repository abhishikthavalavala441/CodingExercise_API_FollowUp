using System;
using MediatR;

namespace APITest.Features.Employees.DeleteEmployee;

public record DeleteEmployeeCommand(int Id) : IRequest<Unit>;
