namespace kevinvile.onionexample.domain;

//These are pure domain models with no dependencies on any other layers
//They implement the business logic and for how the entities interact with each other

public class Customer
{
    private readonly List<Job> _jobs = new();
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = string.Empty;
    public IReadOnlyList<Job> Jobs => _jobs.AsReadOnly();

    public void AddJob(Job job)
    {
        _jobs.Add(job);
    }
}
