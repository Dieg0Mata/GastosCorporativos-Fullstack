using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GastosCorporativos.Domain;
using GastosCorporativos.Domain.Interfaces;

namespace GastosCorporativos.API.Controllers
{
    [Route("api/[controller]")] // la ruta sera /api/gastos
    [ApiController]
    public class GastosController : ControllerBase
    {

        private readonly IGastoRepository _repository;

        //Inyeccion de dependecias (SOLID):
        //No creamos la DB con "new". La pedimos al constructor
        public GastosController(IGastoRepository repository)
        {
            _repository = repository;
        }

        //GET: api/gastos
        [HttpGet]
        public async Task<ActionResult<List<Gasto>>> GetGastos()
        {
            //equivalente a: db.gastos.find({}) en Mongo
            //usamos ToListAsync para no bloquear el hilo (Scalability 101)
            return await _repository.GetAllAsync();
        }


        //POST: api/gastos
        [HttpPost]
        public async Task<ActionResult<Gasto>> PostGasto(Gasto gasto)
        {
            var nuevoGasto = await _repository.AddAsync(gasto);
            return CreatedAtAction(nameof(GetGastos), new { id = nuevoGasto.Id }, nuevoGasto);
        }
    }
}
