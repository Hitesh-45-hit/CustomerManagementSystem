using Microsoft.EntityFrameworkCore;
using ServiceManagement.DataModel.Tables;


namespace ServiceManagement.Infrastructure.DB
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Gender> Gender { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Branch> Branch { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<EmployeeDetails> EmployeeDetails { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Gender>().HasData(new Gender
            {
                ID = 1,
                Name = "Male",
            },
           new Gender
           {
               ID = 2,
               Name = "Female",
           },
           new Gender
           {
               ID = 3,
               Name = "Other",
           });

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    RoleName = "Admin"
                },
                new Role
                {
                    Id = 2,
                    RoleName = "Customer"
                },
                new Role
                {
                    Id = 3,
                    RoleName = "Area Manager"
                },
                new Role
                {
                    Id = 4,
                    RoleName = "Branch Manager"
                },
                new Role
                {
                    Id = 5,
                    RoleName = "Deputy Manager"
                },
                new Role
                {
                    Id = 6,
                    RoleName = "Assistant Manager"
                },
                new Role
                {
                    Id = 7,
                    RoleName = "Employee"
                });

        }

    }
}
