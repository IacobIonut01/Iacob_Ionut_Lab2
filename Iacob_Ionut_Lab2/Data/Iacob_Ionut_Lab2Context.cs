using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Iacob_Ionut_Lab2.Models;

namespace Iacob_Ionut_Lab2.Data
{
    public class Iacob_Ionut_Lab2Context : DbContext
    {
        public Iacob_Ionut_Lab2Context (DbContextOptions<Iacob_Ionut_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Iacob_Ionut_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Iacob_Ionut_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Iacob_Ionut_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Iacob_Ionut_Lab2.Models.Category> Category { get; set; } = default!;
    }
}
