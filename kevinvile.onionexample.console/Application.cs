using kevinvile.onionexample.application.Commands;
using MediatR;

namespace kevinvile.onionexample.console;

internal sealed class Application
{
    private readonly IMediator _mediator;
    public Application(IMediator mediator)
    {
        _mediator = mediator;
    }
    public async Task Run(string[] args)
    {
        Console.WriteLine("Enter job name:");
        var name = Console.ReadLine();
        Console.WriteLine("Enter customer id:");
        var id = Console.ReadLine();

        var request = new NewJobRequest() { CustomerId = Guid.Parse(id ?? Guid.Empty.ToString()), Name = name ?? string.Empty };

        if (request is not null)
        {
            // Note (kevin): This command can be excersized anywhere and does not need any
            // api level specific information, just business data
            // this could be a function app calling it, an API endpoint calling it, etc.

            var command = new AddJobCommand { Name = request.Name, CustomerId = request.CustomerId };
            var jobId = await _mediator.Send(command);
            if (jobId is not null)
            {
                var response = new JobCreatedResponse { JobId = jobId.Value };
                Console.WriteLine($"Job added: {response}");
            }
            else
            {
                Console.WriteLine($"Unable to add job");
            }
        }
        else
        {
            Console.WriteLine("Invalid job name.");
        }
    }
}
