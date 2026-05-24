using codingTask.Data;
using codingTask.Models;
using Microsoft.EntityFrameworkCore;

namespace codingTask.Repos;

public class TruckRepository : BaseRepository<Truck>
{
    public TruckRepository(IDbContextFactory<AppDbContext> factory) : base(factory)
    {
    }
}
