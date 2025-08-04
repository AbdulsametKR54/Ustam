using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ustam.Domain.Entities;

namespace Ustam.Infrastructure.Data
{
    public class UstamDbContext : DbContext
    {
        public UstamDbContext(DbContextOptions<UstamDbContext> option) : base(option)
        {
        }

        public UstamDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<UstamDbContext>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-8BNMHPL\\SQLEXPRESS;Database=UstamDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new UstamDbContext(optionsBuilder.Options);
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Usta> Ustalar { get; set; }
        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Puan> Puanlar { get; set; }
        public DbSet<UstaBasvuru> UstaBasvurular { get; set; }
        public DbSet<Il> Iller { get; set; }
        public DbSet<Ilce> Ilceler { get; set; }
        public DbSet<Bildirim> Bildirim { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usta>()
                .HasOne(u => u.Kullanici)
                .WithMany() // WithMany(k => k.Ustalar) olabilir senin modele göre
                .HasForeignKey(u => u.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict); // BU SATIR ÖNEMLİ
        }

    }
}
