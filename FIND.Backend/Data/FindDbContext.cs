using FIND.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace FIND.Backend.Data;

public class FindDbContext : DbContext
{
    public FindDbContext(DbContextOptions<FindDbContext> options)
        : base(options)
    {
    }

    public DbSet<LostFoundReport> LostFoundReports { get; set; }

    public DbSet<ClaimRecord> ClaimRecords { get; set; }
}