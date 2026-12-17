using Microsoft.EntityFrameworkCore;

namespace Campanyes.Api.Models;

public class BaseDades(DbContextOptions<BaseDades> options) : DbContext(options)
{
    public DbSet<Campanya> Campanyes => Set<Campanya>();
}