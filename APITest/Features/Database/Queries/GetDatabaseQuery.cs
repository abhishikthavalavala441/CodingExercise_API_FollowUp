using MediatR;
using APITest.Models;

namespace APITest.Features.Database.Queries;

public record GetDatabaseQuery : IRequest<SampleDatabase>;
