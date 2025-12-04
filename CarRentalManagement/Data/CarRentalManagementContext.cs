using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CarRentalManagement.Data;
using CarRentalManagement.Configuration.Entities;
using CarRentalManagement.Configurations.Entities;

namespace CarRentalManagement.Data
{
    public class CarRentalManagementContext(DbContextOptions<CarRentalManagementContext> options) :
    IdentityDbContext<CarRentalManagementUser>(options)
    {
        public DbSet<Domain.Make> Make { get; set; } = default!;
        public DbSet<Domain.Model> Model { get; set; } = default!;
        public DbSet<Domain.Colour> Colour { get; set; } = default!;
        public DbSet<Domain.Vehicle> Vehicle { get; set; } = default!;
        public DbSet<Domain.Booking> Booking { get; set; } = default!;
        public DbSet<Domain.Customer> Customer { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfiguration(new ColorSeed());
            builder.ApplyConfiguration(new MakeSeed());
            builder.ApplyConfiguration(new ModelSeed());
            builder.ApplyConfiguration(new RoleSeed());
            builder.ApplyConfiguration(new UserRoleSeed());
            builder.ApplyConfiguration(new UserSeed());
        }


    }
}
