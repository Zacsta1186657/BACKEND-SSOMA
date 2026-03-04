using SSOMA.Application.DTOs;

namespace SSOMA.Application.Interfaces;

public interface IPersonaService
{
    Task<IEnumerable<PersonaDto>> GetAllAsync();
    Task<PersonaDto> GetByIdAsync(int id);
    Task<PersonaDto> CreateAsync(CreatePersonaDto dto);
    Task<PersonaDto> UpdateAsync(int id, UpdatePersonaDto dto);
    Task DeleteAsync(int id);
}
