using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Dominio.Modelos;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AccesoDatos.EF
{
    public class ViveroContext : DbContext
    {
        public DbSet<Compra> Compra { get; set; }

        public DbSet<FichaCuidados> FichaCuidados { get; set; }

        public DbSet<Iluminacion> Iluminacion { get; set; }

        public DbSet<Importacion> Importacion { get; set; }

        public DbSet<ItemCompra> ItemCompra { get; set; }

        public DbSet<Planta> Planta { get; set; }

        public DbSet<Plaza> Plaza { get; set; }

        public DbSet<Tipo> Tipo { get; set; }

        public DbSet<Usuario> Usuario { get; set; }

        public ViveroContext(DbContextOptions<ViveroContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //modelBuilder.ApplyConfiguration(new UserSeed());
            // modelBuilder.Entity<Iluminacion>().HasData(
            //    new Iluminacion { IluminacionId = 0, tipo = "led" },
            //    new Iluminacion { IluminacionId = 1, tipo = "solar" }
            //);
        }

        //public class UserSeed : IEntityTypeConfiguration<Iluminacion>
        //{
        //    public void Configure(EntityTypeBuilder<Iluminacion> builder)
        //    {
        //        builder.HasData(
        //             new Iluminacion { IluminacionId = 0, tipo = "led" },
        //             new Iluminacion { IluminacionId = 1, tipo = "solar" }
        //        );
        //    }
        //}
    }
      
}
