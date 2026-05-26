using Microsoft.EntityFrameworkCore;
using FireAlert.Models;

namespace FireAlert.Data;

public class AlertDbContext : DbContext
{
    public AlertDbContext(DbContextOptions<AlertDbContext> options) : base(options) { }
    public DbSet<AlertRecord> Alerts { get; set; }
}
