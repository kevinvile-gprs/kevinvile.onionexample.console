namespace kevinvile.onionexample.application;

public interface IJobWriteRepository
{
    public Task<Guid?> AddJobAsync(Guid customerId, string name);
}

//Note (kevin): We could have many types of interfaces that other infrastructure libraries will implement
// but that our busines logic doesn't need to know about.  For example, we could have notification services, 
// access to blob storage, message bus, etc.  These are independent of our business logic and our application 
// should not depend on any implementation details of those services.