<<<<<<< HEAD
﻿using Microsoft.EntityFrameworkCore;
using SistemaDecitas.Models;

namespace SistemaDecitas.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Mascota> Mascotas { get; set; }
        public DbSet<Citas> Citas { get; set; }
        public DbSet<Medicacion> Medicaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Rol>().HasData(
                new Rol { Id = 1, Nombre = "Admin" },
                new Rol { Id = 2, Nombre = "Usuario" }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
=======
﻿
using Microsoft.EntityFrameworkCore;
using SistemaDecitas.Models;


namespace SistemaDecitas.Data
{
    public class AppDBcontext
    {
        public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
        {
            public DbSet<User> User { get; set; }
            public DbSet<rol> rol { get; set; }
            public DbSet<mascotas> mascotas { get; set; }



        }
    } }
>>>>>>> dfdb5cf8fb2cdd347578bbb7ee2a53bd3a93d57a
