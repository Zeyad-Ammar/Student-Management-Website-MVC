using Microsoft.EntityFrameworkCore;
using MVCD04.Models;

namespace MVCD04.Context
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=ASCII;Database=MVCD04;Trusted_Connection=True;TrustServerCertificate=True");
        }



        public virtual DbSet<clsStudent> Students { get; set; }
        public virtual DbSet<clsDepartment> Departments { get; set; }

        public virtual DbSet<clsAdmin> Admins { get; set; }


    }
}
