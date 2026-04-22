using System;

namespace APITest.Features.Employees.CreateEmployee;

public record CreateEmployeeDto(
    string Name,
    string Email,
    int Hours,
    decimal Rate
);
