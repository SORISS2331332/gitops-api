using Microsoft.EntityFrameworkCore;

namespace api_test.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<GitOpsUser> GitOpsUsers { get; set; }
    }
}
