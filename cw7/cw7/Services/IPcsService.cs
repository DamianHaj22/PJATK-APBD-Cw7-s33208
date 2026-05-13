using cw7.DTOs;

namespace cw7.Services;

public interface IPcsService
{
    Task<IEnumerable<PCGetDto>> GetPcsAsync();
    Task<PCDetailsDto?> GetPcWithComponentsAsync(int id);
    Task<PCGetDto> AddPcAsync(PCCreateDto dto);
    Task<bool> UpdatePcAsync(int id, PCCreateDto dto);
    Task<bool> DeletePcAsync(int id);
}