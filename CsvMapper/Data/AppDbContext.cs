using CsvMapper.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CsvMapper.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Map> Maps { get; set;}
        public DbSet<Field> Fields { get; set; }
        public DbSet<DestinationDb> DestinationDbs { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Map> (entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).IsRequired().ValueGeneratedOnAdd();

                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Field>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.HasOne(e => e.Map)
                        .WithMany(e => e.Fields)
                        .HasForeignKey(e => e.MapId)
                        .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.SourceName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.DestinationName).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<DestinationDb>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).IsRequired()
                                        .ValueGeneratedOnAdd();
                                        
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).IsRequired()
                                            .HasMaxLength(100);
                                            
                entity.Property(e => e.ConnectionString).IsRequired()
                                                        .HasMaxLength(200);
            });
        }
    }
}
