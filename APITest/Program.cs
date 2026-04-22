using D20Tek.LowDb;
using MediatR;
using APITest.Features.Database.Queries;
using APITest.Models;
using APITest.Services;
using APITest.Features.Employees.GetAll;
using APITest.Features.Employees.GetById;
using Microsoft.VisualBasic;
using APITest.Features.Employees.CreateEmployee;
using APITest.Features.Employees.UpdateEmployee;
using APITest.Features.Employees.DeleteEmployee;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddMediatR(typeof(Program).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Initialize LowDB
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

// Global exception handler middleware
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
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

// Endpoints - Queries
app.MapGet("/", () => new { status = "API is running" })
    .WithName("GetStatus")
    .WithOpenApi();

app.MapGet("/db", async (IMediator mediator) =>
{
    try
    {
        var database = await mediator.Send(new GetDatabaseQuery());
        return Results.Ok(database);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
    .WithName("GetDatabase")
    .WithOpenApi();

app.MapGet("/employees", async (IMediator mediator) =>
{
    try
    {
        var employees = await mediator.Send(new GetAllEmployeesQuery());
        return Results.Ok(employees);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
    .WithName("GetAllEmployees")
    .WithOpenApi();

app.MapGet("/employees/total-hours", async (IMediator mediator) =>
{
    try
    {
        var totalHours = await mediator.Send(new GetTotalHoursQuery());
        return Results.Ok(totalHours);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
    .WithName("GetTotalHours")
    .WithOpenApi();

app.MapGet("/employees/total-cost", async (IMediator mediator) =>
{
    try
    {
        var totalCost = await mediator.Send(new GetTotalCostQuery());
        return Results.Ok(totalCost);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
    .WithName("GetTotalCost")
    .WithOpenApi();

app.MapGet("/employees/{id}", async (IMediator mediator, int id) =>
{
    try
    {
        var employee = await mediator.Send(new GetEmployeeByIdQuery(id));
        return Results.Ok(employee);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
    .WithName("GetEmployeeById")
    .WithOpenApi();

app.MapPost("/employees", async (IMediator mediator, CreateEmployeeCommand employee) =>
{
    try
    {
        var createdEmployee = await mediator.Send(employee);
        return Results.Created($"/employees/{createdEmployee.Id}", createdEmployee);
    }
    catch (Exception)
    {
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
    .WithName("CreateEmployee")
    .WithOpenApi();

app.MapPut("/employees/{id}", async (IMediator mediator, int id, UpdateEmployeeDto employeeDto) =>
{
    var command = new UpdateEmployeeCommand(id, employeeDto);
    var updatedEmployee = await mediator.Send(command);
    return Results.Ok(updatedEmployee);
})
    .WithName("UpdateEmployee")
    .WithOpenApi();

app.MapDelete("/employees/{id}", async (IMediator mediator, int id) =>
{
    var command = new DeleteEmployeeCommand(id);
    await mediator.Send(command);
    return Results.NoContent();
})
    .WithName("DeleteEmployee")
    .WithOpenApi();


app.Run();

