using SSOMA.Domain.Entities;

namespace SSOMA.Domain.Interfaces;

public interface IOperacionRepository
{
    Task<IEnumerable<Operacion>> GetAllAsync();
    Task<Operacion?> GetByIdAsync(int id);
    Task<Operacion> CreateAsync(Operacion operacion);
    Task<Operacion> UpdateAsync(Operacion operacion);
    Task DeleteAsync(int id);
}
