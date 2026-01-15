using Prueba.Domain.Entities;

namespace Prueba.Application.Interfaces
{
    public interface IPersonaRepository
    {
        Task<IEnumerable<Persona>> GetAllAsync();
        Task<Persona?> GetByIdAsync(int id);
        Task<int> CreateAsync(Persona persona);
        Task<bool> UpdateAsync(Persona persona);
    }
}
