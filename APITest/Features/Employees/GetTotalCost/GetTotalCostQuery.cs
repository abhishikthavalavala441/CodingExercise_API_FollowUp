using System;
using MediatR;

namespace APITest.Features.Employees.GetAll;

public record GetTotalCostQuery : IRequest<decimal>;
