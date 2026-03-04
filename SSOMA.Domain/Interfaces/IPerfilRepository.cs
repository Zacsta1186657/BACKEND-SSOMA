using SSOMA.Domain.Entities;

namespace SSOMA.Domain.Interfaces;

public interface IPerfilRepository
{
    Task<IEnumerable<Perfil>> GetAllAsync();
    Task<Perfil?> GetByIdAsync(int id);
    Task<Perfil> CreateAsync(Perfil perfil);
    Task<Perfil> UpdateAsync(Perfil perfil);
    Task DeleteAsync(int id);
}
