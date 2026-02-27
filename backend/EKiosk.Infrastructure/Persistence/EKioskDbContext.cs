using Microsoft.EntityFrameworkCore;

namespace EKiosk.Infrastructure.Persistence;

public class EKioskDbContext : DbContext
{
    public EKioskDbContext(DbContextOptions<EKioskDbContext> options) : base(options) { }
}
