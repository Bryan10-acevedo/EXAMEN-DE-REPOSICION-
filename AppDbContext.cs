using Microsoft.EntityFrameworkCore;
using ParqueVehicularAcevedoBryan.Models;

namespace ParqueVehicularAcevedoBryan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}