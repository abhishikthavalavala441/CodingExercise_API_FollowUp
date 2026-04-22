using System;
using APITest.Models;
using MediatR;

namespace APITest.Features.Employees.CreateEmployee;

public record CreateEmployeeCommand(CreateEmployeeDto Employee) : IRequest<Employee>;

