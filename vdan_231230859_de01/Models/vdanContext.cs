using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace vdan_231230859_de01.Models
{
    public class vdanContext : DbContext
    {
       

        public vdanContext(DbContextOptions<vdanContext> options): base(options)
        {
        }
        public DbSet<vdanComputer> vdanComputer { get; set; }
    }
}
