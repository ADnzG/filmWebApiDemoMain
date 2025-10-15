using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework.Contexts
{
    public class FilmContext : DbContext
    {
        public FilmContext(DbContextOptions<FilmContext> options) : base(options)
        {
            //Database.EnsureCreated();
        }
        public DbSet<FilmListing> FilmListings { get; set; }
        public DbSet<FilmDirector> FilmDirectors { get; set; }

        protected FilmContext()
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<FilmDirector>()
                .HasMany(d => d.FilmsDirected)
                .WithOne(f => f.FilmDirector)
                .HasForeignKey(d => d.FilmDirectorId);
        }
    }
}
