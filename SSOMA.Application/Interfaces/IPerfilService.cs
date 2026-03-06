using SSOMA.Application.DTOs;

namespace SSOMA.Application.Interfaces;

public interface IPerfilService
{
    Task<IEnumerable<PerfilDto>> GetAllAsync();
    Task<PerfilDto> GetByIdAsync(int id);
    Task<PerfilDto> CreateAsync(CreatePerfilDto dto);
    Task<PerfilDto> UpdateAsync(int id, UpdatePerfilDto dto);
    Task DeleteAsync(int id);
    Task<PerfilDto> SetModulosAsync(int id, SetModulosDto dto);
}
