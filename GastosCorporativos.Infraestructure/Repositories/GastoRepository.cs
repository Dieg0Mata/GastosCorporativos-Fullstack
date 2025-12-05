using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GastosCorporativos.Domain;
using GastosCorporativos.Domain.Interfaces;

namespace GastosCorporativos.Infraestructure.Repositories
{
    public class GastoRepository : Domain.Interfaces.IGastoRepository
    {
        private readonly IGastoRepository _context;

        public GastoRepository(IGastoRepository context)
        {
            _context = context;
        }

        public async Task<List<Gasto>> GetAllAsync()
        {
            return await _context.Gastos.ToListAsync();
        }

        public async Task<Gasto> AddAsync(Gasto gasto)
        {
            _context.Gastos.Add(gasto);
            await _context.SaveChangesAsync();
            return gasto;
        }
    }
}
