using System.Net;
using System.Net.Http.Json;
using APITest.Features.Employees.CreateEmployee;
using APITest.Features.Employees.UpdateEmployee;
using APITest.Models;
using APITest.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace APITest.Tests;

public class EmployeesApiIntegrationTests : IClassFixture<EmployeesApiFactory>
{
    private readonly HttpClient _client;

    public EmployeesApiIntegrationTests(EmployeesApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostEmployees_ReturnsCreated_AndPersistsEmployee()
    {
        var beforeHours = await _client.GetFromJsonAsync<int>("/employees/total-hours");
        var beforeCost = await _client.GetFromJsonAsync<decimal>("/employees/total-cost");

        var createDto = new CreateEmployeeDto("New Employee", "new@example.com", 10, 50m);
        var post = await _client.PostAsJsonAsync("/employees", createDto);

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var created = await post.Content.ReadFromJsonAsync<Employee>();
        Assert.NotNull(created);
        Assert.True(created!.Id > 0);

        var fetched = await _client.GetFromJsonAsync<Employee>($"/employees/{created.Id}");
        Assert.NotNull(fetched);
        Assert.Equal("New Employee", fetched!.Name);

        var afterHours = await _client.GetFromJsonAsync<int>("/employees/total-hours");
        var afterCost = await _client.GetFromJsonAsync<decimal>("/employees/total-cost");
        Assert.Equal(beforeHours + 10, afterHours);
        Assert.Equal(beforeCost + 500m, afterCost);
    }

    [Fact]
    public async Task PutEmployeesById_UpdatesEmployee_AndTotalsReflectChange()
    {
        var create = await _client.PostAsJsonAsync("/employees",
            new CreateEmployeeDto("Before Update", "before@example.com", 8, 25m));
        var created = await create.Content.ReadFromJsonAsync<Employee>();
        Assert.NotNull(created);

        var beforeHours = await _client.GetFromJsonAsync<int>("/employees/total-hours");
        var beforeCost = await _client.GetFromJsonAsync<decimal>("/employees/total-cost");

        var updateDto = new UpdateEmployeeDto("After Update", "after@example.com", 12, 30m);
        var put = await _client.PutAsJsonAsync($"/employees/{created!.Id}", updateDto);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var updated = await put.Content.ReadFromJsonAsync<Employee>();
        Assert.NotNull(updated);
        Assert.Equal("After Update", updated!.Name);
        Assert.Equal(12, updated.Hours);
        Assert.Equal(30m, updated.Rate);

        var afterHours = await _client.GetFromJsonAsync<int>("/employees/total-hours");
        var afterCost = await _client.GetFromJsonAsync<decimal>("/employees/total-cost");
        Assert.Equal(beforeHours + 4, afterHours);
        Assert.Equal(beforeCost + 160m, afterCost);
    }

    [Fact]
    public async Task PutEmployeesById_WhenMissing_ReturnsNotFound()
    {
        var put = await _client.PutAsJsonAsync("/employees/9999",
            new UpdateEmployeeDto("Nobody", "nobody@example.com", 1, 1m));

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task DeleteEmployeesById_RemovesEmployee_AndTotalsReflectChange()
    {
        var create = await _client.PostAsJsonAsync("/employees",
            new CreateEmployeeDto("To Delete", "delete@example.com", 7, 20m));
        var created = await create.Content.ReadFromJsonAsync<Employee>();
        Assert.NotNull(created);

        var beforeHours = await _client.GetFromJsonAsync<int>("/employees/total-hours");
        var beforeCost = await _client.GetFromJsonAsync<decimal>("/employees/total-cost");

        var delete = await _client.DeleteAsync($"/employees/{created!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        var getDeleted = await _client.GetAsync($"/employees/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getDeleted.StatusCode);

        var afterHours = await _client.GetFromJsonAsync<int>("/employees/total-hours");
        var afterCost = await _client.GetFromJsonAsync<decimal>("/employees/total-cost");
        Assert.Equal(beforeHours - 7, afterHours);
        Assert.Equal(beforeCost - 140m, afterCost);
    }
}

public class EmployeesApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            var existing = services.SingleOrDefault(d => d.ServiceType == typeof(IDataService));
            if (existing != null)
            {
                services.Remove(existing);
            }

            services.AddSingleton<IDataService, InMemoryDataService>();
        });
    }
}

internal sealed class InMemoryDataService : IDataService
{
    private readonly List<Employee> _employees = new();
    private int _lastId;

    public Task<List<Employee>> GetAllAsync() =>
        Task.FromResult(_employees.Select(Clone).ToList());

    public Task<Employee?> GetByIdAsync(int id)
    {
        var employee = _employees.FirstOrDefault(e => e.Id == id);
        return Task.FromResult(employee is null ? null : Clone(employee));
    }

    public Task<Employee> CreateAsync(Employee employee)
    {
        var created = Clone(employee);
        created.Id = ++_lastId;
        _employees.Add(Clone(created));
        return Task.FromResult(Clone(created));
    }

    public Task<bool> UpdateAsync(int id, Employee employee)
    {
        var index = _employees.FindIndex(e => e.Id == id);
        if (index < 0)
        {
            return Task.FromResult(false);
        }

        var updated = Clone(employee);
        updated.Id = id;
        _employees[index] = updated;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var removed = _employees.RemoveAll(e => e.Id == id) > 0;
        return Task.FromResult(removed);
    }

    public Task<SampleDatabase> GetDatabaseAsync()
    {
        var db = new SampleDatabase
        {
            LastId = _lastId,
            Employees = _employees.Select(Clone).ToList()
        };
        return Task.FromResult(db);
    }

    private static Employee Clone(Employee employee) =>
        new()
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Hours = employee.Hours,
            Rate = employee.Rate
        };
}
