using System;
using MediatR;

namespace APITest.Features.Employees.GetAll;

public record GetTotalHoursQuery : IRequest<int>;
