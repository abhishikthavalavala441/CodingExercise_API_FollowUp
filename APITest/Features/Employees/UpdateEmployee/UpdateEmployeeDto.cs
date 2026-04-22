using System;

namespace APITest.Features.Employees.UpdateEmployee;

public record UpdateEmployeeDto(
    string Name,
    string Email,
    int Hours,
    decimal Rate
);
