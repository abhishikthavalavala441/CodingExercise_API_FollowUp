using System;
using APITest.Models;
using MediatR;

namespace APITest.Features.Employees.UpdateEmployee;

public record UpdateEmployeeCommand(int Id, UpdateEmployeeDto Employee) : IRequest<Employee>;
