// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using PikeSlabApi.Models;

namespace PikeSlabApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    // Table 1: Stores the core slab metrics and status
    public DbSet<Slab> Slabs => Set<Slab>();
    // Table 2: Stores the history log (Fixes your error!)
    public DbSet<SlabStatusLog> SlabStatusLogs => Set<SlabStatusLog>();
}