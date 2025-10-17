using MediatR;

namespace kevinvile.onionexample.application.Commands;

// Note (kevin): This is pure business logic, should not depend on API request/response models
public sealed class AddJobCommand : IRequest<Guid?>
{
    public Guid CustomerId { get; init; }
    public string Name { get; init; } = string.Empty;

}