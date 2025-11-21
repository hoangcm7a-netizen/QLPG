using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace quanlyphonggym.Models
{
    public partial class GymDbContext : System.Data.Entity.DbContext
    {
        public GymDbContext()
            : base("name=DbContext")
        {
        }

        public DbSet<Khachhang> Khachhangs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
