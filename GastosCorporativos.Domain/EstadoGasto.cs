using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosCorporativos.Domain
{
    public enum EstadoGasto
    {
        Borrador = 0,
        Pendiente = 1,
        Aprobado = 2,
        Rechazado = 3,
        Pagado = 4
    }
}
