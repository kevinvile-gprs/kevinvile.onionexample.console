using MediatR;

namespace kevinvile.onionexample.application.Commands;

// Note (kevin): This is internal to not leak the handler outside of the application project
internal sealed class AddJobCommandHandler : IRequestHandler<AddJobCommand, Guid?>
{
    // Note (kevin): depend on abstractions defined in the application layer but we don't care what implemented
    // it at this level.
    private readonly IJobWriteRepository _jobWriteRepository;

    public AddJobCommandHandler(IJobWriteRepository jobWriteRepository)
    {
        _jobWriteRepository = jobWriteRepository;
    }

    public async Task<Guid?> Handle(AddJobCommand request, CancellationToken cancellationToken)
    {
        // Note (kevin): this level will validate that the command is valid from a business perspective
        // then it will call interfaces to get information from the database, but doesn't itself know anything
        // about the database implmentation.  Application level business logic is here and doesn't depend
        // on any infrastructure level details nor on any api level details.

        return await _jobWriteRepository.AddJobAsync(request.CustomerId, request.Name);
    }
}