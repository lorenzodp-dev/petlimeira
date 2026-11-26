using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PetLimeira.Models;

namespace PetLimeira.Data
{
    public class DataBaseContext : DbContext
    {
        public DbSet<Tutor> Controller {  get; set; }
        public DbSet<Usuario> ControllerUsuario { get; set; }
        public DbSet<Pet> ControlePet { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            string Connection = "Server=localhost;Database=petlimeira;User=root;Port=3306;Password=;";
            optionsBuilder.UseMySql(Connection, ServerVersion.AutoDetect(Connection));
        }
    }
}