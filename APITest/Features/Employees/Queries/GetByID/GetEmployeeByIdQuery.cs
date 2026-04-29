using System;
using APITest.Models;
using MediatR;

namespace APITest.Features.Employees.GetById;

public record GetEmployeeByIdQuery(int Id) : IRequest<Employee>;
