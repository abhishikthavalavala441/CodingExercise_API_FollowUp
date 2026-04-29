using APITest.Features.Employees.CreateEmployee;
using APITest.Features.Employees.DeleteEmployee;
using APITest.Features.Employees.GetAll;
using APITest.Features.Employees.GetById;
using APITest.Features.Employees.UpdateEmployee;
using APITest.Models;
using APITest.Services;
using AutoMapper;
using Moq;

namespace APITest.Tests;

public class CurrentHandlersTests
{
    [Fact]
    public async Task GetAllEmployees_ReturnsAllEmployees()
    {
        var employees = new List<Employee>
        {
            new() { Id = 1, Name = "Alex", Email = "alex@example.com", Hours = 40, Rate = 25m },
            new() { Id = 2, Name = "Jordan", Email = "jordan@example.com", Hours = 35, Rate = 30m }
        };
        var data = new Mock<IDataService>();
        data.Setup(x => x.GetAllAsync()).ReturnsAsync(employees);
        var handler = new GetAllEmployeesHandler(data.Object);

        var result = await handler.Handle(new GetAllEmployeesQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetEmployeeById_ThrowsOnInvalidId()
    {
        var data = new Mock<IDataService>();
        var handler = new GetEmployeeByIdHandler(data.Object);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.Handle(new GetEmployeeByIdQuery(0), CancellationToken.None));
    }

    [Fact]
    public async Task GetTotalCost_ComputesCostFromHoursAndRate()
    {
        var employees = new List<Employee>
        {
            new() { Id = 1, Name = "A", Email = "a@a.com", Hours = 10, Rate = 20m },
            new() { Id = 2, Name = "B", Email = "b@b.com", Hours = 5, Rate = 30m }
        };
        var data = new Mock<IDataService>();
        data.Setup(x => x.GetAllAsync()).ReturnsAsync(employees);
        var handler = new GetTotalCostHandler(data.Object);

        var result = await handler.Handle(new GetTotalCostQuery(), CancellationToken.None);

        Assert.Equal(350m, result);
    }

    [Fact]
    public async Task CreateEmployee_MapsAndPersistsEmployee()
    {
        var dto = new CreateEmployeeDto("New User", "new@example.com", 8, 50m);
        var mapped = new Employee { Name = dto.Name, Email = dto.Email, Hours = dto.Hours, Rate = dto.Rate };
        var created = new Employee { Id = 99, Name = dto.Name, Email = dto.Email, Hours = dto.Hours, Rate = dto.Rate };
        var data = new Mock<IDataService>();
        var mapper = new Mock<IMapper>();
        mapper.Setup(x => x.Map<Employee>(dto)).Returns(mapped);
        data.Setup(x => x.CreateAsync(mapped)).ReturnsAsync(created);
        var handler = new CreateEmployeeHandler(data.Object, mapper.Object);

        var result = await handler.Handle(new CreateEmployeeCommand(dto), CancellationToken.None);

        Assert.Equal(99, result.Id);
        data.Verify(x => x.CreateAsync(mapped), Times.Once);
    }

    [Fact]
    public async Task DeleteEmployee_ThrowsWhenNotFound()
    {
        var data = new Mock<IDataService>();
        data.Setup(x => x.GetByIdAsync(123)).ReturnsAsync((Employee?)null);
        var handler = new DeleteEmployeeHandler(data.Object);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.Handle(new DeleteEmployeeCommand(123), CancellationToken.None));
    }
}

public class CurrentValidatorTests
{
    [Fact]
    public async Task CreateEmployeeCommandValidator_AllowsValidPayload()
    {
        var validator = new CreateEmployeeCommandValidator();
        var command = new CreateEmployeeCommand(
            new CreateEmployeeDto("Valid User", "valid@example.com", 40, 100m));

        var result = await validator.ValidateAsync(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task UpdateEmployeeCommandValidator_RejectsInvalidEmail()
    {
        var validator = new UpdateEmployeeCommandValidator();
        var command = new UpdateEmployeeCommand(
            1,
            new UpdateEmployeeDto("Valid Name", "not-an-email", 40, 100m));

        var result = await validator.ValidateAsync(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.EndsWith("Email"));
    }
}
