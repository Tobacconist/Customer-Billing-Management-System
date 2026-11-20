using System.Data.Entity;

namespace TalimatApp
{
    public class TalimatContext : DbContext
    {
        public TalimatContext() : base("name=TalimatDb")
        {
        }

        public DbSet<Abone> Abones { get; set; } = null!;
    }
}
