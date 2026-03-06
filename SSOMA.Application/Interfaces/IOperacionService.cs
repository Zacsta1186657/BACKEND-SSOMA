using SSOMA.Application.DTOs;

namespace SSOMA.Application.Interfaces;

public interface IOperacionService
{
    Task<IEnumerable<OperacionDto>> GetAllAsync();
    Task<OperacionDto> GetByIdAsync(int id);
    Task<OperacionDto> CreateAsync(CreateOperacionDto dto);
    Task<OperacionDto> UpdateAsync(int id, UpdateOperacionDto dto);
    Task DeleteAsync(int id);
}
