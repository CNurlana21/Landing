using Landing.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Landing.DAL
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {   
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        DbSet<Employee> Employees {  get; set; }
        DbSet<Position> Positions { get; set; }
    }
}
