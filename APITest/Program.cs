using D20Tek.LowDb;
using MediatR;
using APITest.Features.Database.Queries;
using APITest.Models;
using APITest.Services;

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

// Endpoints - Queries
app.MapGet("/", () => new { status = "API is running", dbPath = dbFilePath })
    .WithName("GetStatus")
    .WithOpenApi();

app.MapGet("/db", async (IMediator mediator) =>
    await mediator.Send(new GetDatabaseQuery()))
    .WithName("GetDatabase")
    .WithOpenApi();

app.Run();

