namespace kevinvile.onionexample.domain;

//These are pure domain models with no dependencies on any other layers
//They implement the business logic and for how the entities interact with each other

public class Job
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = string.Empty;
}
