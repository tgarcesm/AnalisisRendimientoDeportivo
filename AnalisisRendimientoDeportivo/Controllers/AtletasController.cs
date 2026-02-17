using AnalisisRendimientoDeportivo.Interfaces;
using AnalisisRendimientoDeportivo.Models;
using Microsoft.AspNetCore.Mvc;

namespace AnalisisRendimientoDeportivo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AtletasController : Controller
    {
        private readonly IAtletaService _atletaService;

        public AtletasController(IAtletaService atletaService)
        {
            _atletaService = atletaService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_atletaService.GetAll());

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var atleta = _atletaService.GetById(id);
            return atleta != null ? Ok(atleta) : NotFound();
        }


        // aca en el body va a aparecer ID, borrar en scalar en el body para que funcione
        [HttpPost]
        public IActionResult Create([FromBody] Atleta newAtleta)
        {
            var createdAtleta = _atletaService.Create(newAtleta);
            return CreatedAtAction(nameof(GetById),
                new { id = createdAtleta.id },
                createdAtleta);
        }

        [HttpPut("{id}")]
        public IActionResult Edit(Guid id, [FromBody] Atleta editedAtleta)
        {
            return _atletaService.Update(id, editedAtleta) ? NoContent() : NotFound();
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            return _atletaService.Delete(id) ? Ok("Atleta eliminado") : NotFound();
        }



        //elocidad promedio
        [HttpGet("{id}/velocidad-promedio")]
        public IActionResult CalcularVelocidad(Guid id)
        {
            var velocidad = _atletaService.CalcularVelocidadPromedio(id);

            return velocidad != null
                ? Ok(new { id = id, velocidadPromedio = velocidad })
                : NotFound("No existe el atleta o el tiempo es 0");
        }
    }
}
