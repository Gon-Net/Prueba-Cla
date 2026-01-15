using Microsoft.AspNetCore.Mvc;
using Prueba.Application.DTOs;
using Prueba.Application.Services;

namespace Prueba.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class PersonasController : Controller
    {
        private readonly PersonaService _personaService;

        public PersonasController(PersonaService personaService)
        {
            _personaService = personaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonaDto>>> GetAll()
        {
            var personas = await _personaService.GetAllPersonasAsync();
            return Ok(personas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PersonaDto>> GetById(int id)
        {
            var persona = await _personaService.GetPersonaByIdAsync(id);

            if (persona == null)
                return NotFound($"Persona con ID {id} no encontrada");

            return Ok(persona);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Create(CreatePersonaDto dto)
        {
            var id = await _personaService.CreatePersonaAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UpdatePersonaDto dto)
        {
            if (id != dto.Id)
                return BadRequest("El ID de la ruta no coincide con el ID del cuerpo");

            var success = await _personaService.UpdatePersonaAsync(dto);

            if (!success)
                return NotFound($"Persona con ID {id} no encontrada");

            return NoContent();
        }
    }
}
