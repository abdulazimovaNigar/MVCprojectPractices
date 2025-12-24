using Microsoft.EntityFrameworkCore;
using ProniaAdmin.Models;

namespace ProniaAdmin.Contexts;

public class AppDBContext : DbContext
{
    public DbSet<Shipping> Shippings { get; set; }

    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {

    }
}
