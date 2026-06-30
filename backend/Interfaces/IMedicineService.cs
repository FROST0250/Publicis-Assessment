using ABCPharmacy.Api.DTOs;

namespace ABCPharmacy.Api.Interfaces;

public interface IMedicineService
{
    Task<IReadOnlyList<MedicineDto>> GetAllAsync(string? search);
    Task<MedicineDto?> GetByIdAsync(Guid id);
    Task<MedicineDto> CreateAsync(MedicineCreateDto request);
    Task<MedicineDto?> UpdateAsync(Guid id, MedicineUpdateDto request);
    Task<bool> DeleteAsync(Guid id);
}
