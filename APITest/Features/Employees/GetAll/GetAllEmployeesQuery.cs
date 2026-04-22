using System;
using APITest.Models;
using MediatR;

namespace APITest.Features.Employees.GetAll;

public record GetAllEmployeesQuery : IRequest<IEnumerable<Employee>>;
