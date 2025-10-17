namespace kevinvile.onionexample.console;

public record NewJobRequest
{
    public Guid CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
}
