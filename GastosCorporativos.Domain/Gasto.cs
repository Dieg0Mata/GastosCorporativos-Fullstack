using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosCorporativos.Domain
{
    public class Gasto
    {

        public int Id { get; set; } // La llave primaria (EF Core sabra que es la PK por llamarse Id)

        public string Description { get; set; } = string.Empty; //Inicializamos vacio para evitar "nulls"

        public decimal Monto { get; set; }  //PARA DINERO SIEMPRE USA DECIMAL NUNCA DOUBLE

        public DateTime Fecha { get; set; } = DateTime.Now; // Por defecto la fecha de hoy

        //public string Estado { get; set; } = "Pendiente"; //Pendiente, Aprobado,Rechazado
        public EstadoGasto Estado { get; set; } = EstadoGasto.Borrador;

    }
}
