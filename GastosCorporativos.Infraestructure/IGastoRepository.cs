using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GastosCorporativos.Domain;

namespace GastosCorporativos.Infraestructure
{
    public class IGastoRepository : DbContext
    {
        //Constructor obligatorio: Recibe las opciones de configuracion como la de cadena de conexion
        //y se las pasa a la clase base base(options)
        public IGastoRepository(DbContextOptions<IGastoRepository> options) : base(options)
        {
        }
        
        //TABLAS:
        //Por cada clase del Dominio que quieras convertir en Tabla, agregas un DBset en mongo seria como collection
        public DbSet<Gasto> Gastos { get; set; }

        //Este metodo se ejecuta cuando EF Core está creando el mapa de la base de datos
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //le decimos: para la endidad gasto, la propiedad monto sera decimal(18,2)
            //18 digitos en total, 2 de ellos son decimales. (Hasta 999 billones)
            modelBuilder.Entity<Gasto>()
                .Property(p => p.Monto)
                .HasColumnType("decimal(18,2)");

            base.OnModelCreating(modelBuilder);
        }

    }
}
