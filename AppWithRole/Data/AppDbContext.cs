using AppWithRole.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AppWithRole.Data;
namespace AppWithRole.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Login> Logins { get; set; }
    public new DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Register> Registers { get; set; }
}