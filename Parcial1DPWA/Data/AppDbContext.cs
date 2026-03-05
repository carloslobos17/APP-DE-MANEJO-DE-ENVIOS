using Parcial1DPWA.Models;
using Microsoft.EntityFrameworkCore;
using System;
namespace Parcial1DPWA.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
             : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Destinatario> Destinatarios { get; set; }
        public DbSet<Envio> Envios { get; set; }
        public DbSet<Paquete> Paquetes { get; set; }
        public DbSet<EstadosEnvio> EstadosEnvios { get; set; }

        public DbSet<Sucursal> Sucursals { get; set; }

        public DbSet<Admin> Admins { get; set; }

        //auditoria
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var usuario = Environment.UserName;
            var entries = ChangeTracker.Entries<Cliente>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreadoEn = DateTime.Now;
                    entry.Entity.CreadoPor = usuario;
                }
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.ModificadoEn = DateTime.Now;
                    entry.Entity.ModificadoPor = usuario;

                    entry.Property(x => x.CreadoEn).IsModified = false;
                    entry.Property(x => x.CreadoPor).IsModified = false;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
