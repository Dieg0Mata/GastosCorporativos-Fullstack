using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GastosCorporativos.Domain.Interfaces
{
    public interface IGastoRepository
    {
        //Solo definimos las firmas no hay codigo aqui
        Task<List<Gasto>> GetAllAsync();
        Task<Gasto> AddAsync(Gasto gasto);

        //Aqui se puede agregar deleteasun, ipdateasync, getbyidasync, etc...

    }
}
