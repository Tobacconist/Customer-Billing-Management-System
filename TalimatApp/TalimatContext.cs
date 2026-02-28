using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;

namespace TalimatApp
{
    public class TalimatContext : DbContext
    {
        public DbSet<Abone> Abones { get; set; }
    }
}
