using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Danciu_Lavinia_Lab2.Models;

namespace Danciu_Lavinia_Lab2.Data
{
    public class Danciu_Lavinia_Lab2Context : DbContext
    {
        public Danciu_Lavinia_Lab2Context (DbContextOptions<Danciu_Lavinia_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Danciu_Lavinia_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Danciu_Lavinia_Lab2.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Danciu_Lavinia_Lab2.Models.Genre> Genre { get; set; } = default!;

        public DbSet<Danciu_Lavinia_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Danciu_Lavinia_Lab2.Models.Order> Order { get; set; } = default!;

    }
}
