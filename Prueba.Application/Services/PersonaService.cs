using Prueba.Application.DTOs;
using Prueba.Application.Interfaces;
using Prueba.Domain.Entities;

namespace Prueba.Application.Services
{
    public class PersonaService
    {
        private readonly IPersonaRepository _repository;

        public PersonaService(IPersonaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<PersonaDto>> GetAllPersonasAsync()
        {
            var personas = await _repository.GetAllAsync();
            return personas.Select(p => new PersonaDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Monto = p.Monto,
                FechaRegistro = p.FechaRegistro
            });
        }

        public async Task<PersonaDto?> GetPersonaByIdAsync(int id)
        {
            var persona = await _repository.GetByIdAsync(id);
            if (persona == null) return null;

            return new PersonaDto
            {
                Id = persona.Id,
                Nombre = persona.Nombre,
                Monto = persona.Monto,
                FechaRegistro = persona.FechaRegistro
            };
        }

        public async Task<int> CreatePersonaAsync(CreatePersonaDto dto)
        {
            var persona = new Persona
            {
                Nombre = dto.Nombre,
                Monto = dto.Monto,
                FechaRegistro = dto.FechaRegistro
            };

            return await _repository.CreateAsync(persona);
        }

        public async Task<bool> UpdatePersonaAsync(UpdatePersonaDto dto)
        {
            var persona = new Persona
            {
                Id = dto.Id,
                Nombre = dto.Nombre,
                Monto = dto.Monto,
                FechaRegistro = dto.FechaRegistro
            };

            return await _repository.UpdateAsync(persona);
        }
    }
}
