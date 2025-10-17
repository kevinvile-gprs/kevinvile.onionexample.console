using kevinvile.onionexample.application;
using Microsoft.EntityFrameworkCore;

namespace kevinvile.onionexample.database;

// Note (kevin): This is internal to not leak the repository outside of the database project, but implements
// the interface defined in the application project so that the application level can use it.
internal class JobWriteRepository : IJobWriteRepository
{
    private readonly OnionExampleDbContext _dbContext;

    public JobWriteRepository(OnionExampleDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid?> AddJobAsync(Guid customerId, string name)
    {
        //Note (kevin): Implement database specific activities here and interact with them as domain objects
        var job = new domain.Job { Name = name };
        var customer = await _dbContext.Customers.FirstOrDefaultAsync(j => j.Id == customerId);

        if (customer is null) return null;

        customer.AddJob(job);

        await _dbContext.SaveChangesAsync();
        return job.Id;

    }
}
