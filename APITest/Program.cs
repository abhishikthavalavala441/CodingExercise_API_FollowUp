using D20Tek.LowDb;
using FluentValidation;
using MediatR;
using APITest.Features.Database.Queries;
using APITest.Features.Employees.GetAll;
using APITest.Features.Employees.GetById;
using APITest.Features.Employees.CreateEmployee;
using APITest.Features.Employees.UpdateEmployee;
using APITest.Features.Employees.DeleteEmployee;
using APITest.Features.Common.Behaviors;
using APITest.Models;
using APITest.Services;

var builder = WebApplication.CreateBuilder(args);

// Register MediatR — scans this assembly for all CQRS query/command handlers
builder.Services.AddMediatR(typeof(Program).Assembly);

// Register AutoMapper — adds the employee mapping profile via the configuration action
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<APITest.Features.Employees.Mappings.EmployeeMappingProfile>());

// Register all FluentValidation validators found in this assembly
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Register the validation pipeline — automatically validates every MediatR request before its handler runs
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Initialize LowDB with the JSON file as the data store
var dbFilePath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "sample-db.json"));
var db = LowDbFactory.CreateLowDb<SampleDatabase>(b => b.UseFileDatabase(dbFilePath));

builder.Services.AddSingleton(db);
builder.Services.AddSingleton<IDataService>(_ => new LowDbDataService(db));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Global exception handler — maps known exception types to appropriate HTTP status codes
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (FluentValidation.ValidationException ex)
    {
        // Collect all field-level validation error messages from FluentValidation
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";
        var errors = ex.Errors.Select(e => e.ErrorMessage).ToList();
        await context.Response.WriteAsJsonAsync(new { errors });
    }
    catch (ArgumentNullException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";
        var errorMessage = app.Environment.IsDevelopment() ? ex.Message : "Invalid request data provided.";
        await context.Response.WriteAsJsonAsync(new { error = errorMessage });
    }
    catch (ArgumentException ex)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        context.Response.ContentType = "application/json";
        var errorMessage = app.Environment.IsDevelopment() ? ex.Message : "Invalid request data provided.";
        await context.Response.WriteAsJsonAsync(new { error = errorMessage });
    }
    catch (InvalidOperationException ex)
    {
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        context.Response.ContentType = "application/json";
        var errorMessage = app.Environment.IsDevelopment() ? ex.Message : "The requested resource was not found.";
        await context.Response.WriteAsJsonAsync(new { error = errorMessage });
    }
    catch (Exception ex)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        var errorMessage = app.Environment.IsDevelopment()
            ? $"An error occurred: {ex.Message}"
            : "An unexpected error occurred. Please try again later.";
        await context.Response.WriteAsJsonAsync(new { error = errorMessage });
    }
});

// Health check
app.MapGet("/", () => new { status = "API is running" })
    .WithName("GetStatus")
    .WithOpenApi();

// Returns the raw database contents
app.MapGet("/db", async (IMediator mediator) =>
{
    var database = await mediator.Send(new GetDatabaseQuery());
    return Results.Ok(database);
})
    .WithName("GetDatabase")
    .WithOpenApi();

// Get all employees
app.MapGet("/employees", async (IMediator mediator) =>
{
    var employees = await mediator.Send(new GetAllEmployeesQuery());
    return Results.Ok(employees);
})
    .WithName("GetAllEmployees")
    .WithOpenApi();

// Get the sum of hours across all employees
app.MapGet("/employees/total-hours", async (IMediator mediator) =>
{
    var totalHours = await mediator.Send(new GetTotalHoursQuery());
    return Results.Ok(totalHours);
})
    .WithName("GetTotalHours")
    .WithOpenApi();

// Get the total payroll cost across all employees (hours × rate)
app.MapGet("/employees/total-cost", async (IMediator mediator) =>
{
    var totalCost = await mediator.Send(new GetTotalCostQuery());
    return Results.Ok(totalCost);
})
    .WithName("GetTotalCost")
    .WithOpenApi();

// Get a single employee by their ID
app.MapGet("/employees/{id}", async (IMediator mediator, int id) =>
{
    var employee = await mediator.Send(new GetEmployeeByIdQuery(id));
    return Results.Ok(employee);
})
    .WithName("GetEmployeeById")
    .WithOpenApi();

// Create a new employee — body is validated by CreateEmployeeCommandValidator before the handler runs
app.MapPost("/employees", async (IMediator mediator, CreateEmployeeDto employeeDto) =>
{
    var createdEmployee = await mediator.Send(new CreateEmployeeCommand(employeeDto));
    return Results.Created($"/employees/{createdEmployee.Id}", createdEmployee);
})
    .WithName("CreateEmployee")
    .WithOpenApi();

// Update an existing employee by ID — body is validated by UpdateEmployeeCommandValidator before the handler runs
app.MapPut("/employees/{id}", async (IMediator mediator, int id, UpdateEmployeeDto employeeDto) =>
{
    var command = new UpdateEmployeeCommand(id, employeeDto);
    var updatedEmployee = await mediator.Send(command);
    return Results.Ok(updatedEmployee);
})
    .WithName("UpdateEmployee")
    .WithOpenApi();

// Delete an employee by ID
app.MapDelete("/employees/{id}", async (IMediator mediator, int id) =>
{
    var command = new DeleteEmployeeCommand(id);
    await mediator.Send(command);
    return Results.NoContent();
})
    .WithName("DeleteEmployee")
    .WithOpenApi();

app.Run();

public partial class Program { }
