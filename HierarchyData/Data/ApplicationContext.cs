using HierarchyData.Models;
using Microsoft.EntityFrameworkCore;

namespace HierarchyData.Data;

public class ApplicationContext : DbContext
{
    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) {}
    public DbSet<HierarchyItem> HierarchyItems { get; set; }
}