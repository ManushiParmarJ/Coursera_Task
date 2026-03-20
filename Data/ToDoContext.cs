using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

public class UserContext : DbContext
{
    public UserContext(DbContextOptions<UserContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
}