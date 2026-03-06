using SSOMA.Domain.Entities;

namespace SSOMA.Domain.Interfaces;

public interface IPersonaRepository
{
    Task<IEnumerable<Persona>> GetAllAsync();
    Task<Persona?> GetByIdAsync(int id);
    Task<Persona?> GetByDniAsync(string dni);
    Task<Persona> CreateAsync(Persona persona);
    Task<Persona> UpdateAsync(Persona persona);
    Task DeleteAsync(int id);
    Task UpdateOperacionesAsync(int personaId, List<int> operacionIds);
}
