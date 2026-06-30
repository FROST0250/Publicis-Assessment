using System.Text.Json;
using ABCPharmacy.Api.DTOs;
using ABCPharmacy.Api.Interfaces;
using ABCPharmacy.Api.Models;

namespace ABCPharmacy.Api.Services;

public sealed class MedicineService : IMedicineService
{
    private static readonly SemaphoreSlim FileLock = new(1, 1);
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public MedicineService(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "Data", "medicines.json");
    }

    public async Task<IReadOnlyList<MedicineDto>> GetAllAsync(string? search)
    {
        await FileLock.WaitAsync();
        try
        {
            var medicines = await ReadMedicinesUnsafeAsync();

            if (!string.IsNullOrWhiteSpace(search))
            {
                medicines = medicines
                    .Where(medicine => medicine.FullName.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return medicines
                .OrderBy(medicine => medicine.FullName)
                .Select(ToDto)
                .ToList();
        }
        finally
        {
            FileLock.Release();
        }
    }

    public async Task<MedicineDto?> GetByIdAsync(Guid id)
    {
        await FileLock.WaitAsync();
        try
        {
            var medicines = await ReadMedicinesUnsafeAsync();
            return medicines.FirstOrDefault(medicine => medicine.Id == id) is { } medicine ? ToDto(medicine) : null;
        }
        finally
        {
            FileLock.Release();
        }
    }

    public async Task<MedicineDto> CreateAsync(MedicineCreateDto request)
    {
        await FileLock.WaitAsync();
        try
        {
            var medicines = await ReadMedicinesUnsafeAsync();
            var medicine = new Medicine
            {
                Id = Guid.NewGuid(),
                FullName = request.FullName.Trim(),
                Notes = request.Notes.Trim(),
                ExpiryDate = request.ExpiryDate.Date,
                Quantity = request.Quantity,
                Price = Math.Round(request.Price, 2),
                Brand = request.Brand.Trim()
            };

            medicines.Add(medicine);
            await WriteMedicinesUnsafeAsync(medicines);

            return ToDto(medicine);
        }
        finally
        {
            FileLock.Release();
        }
    }

    public async Task<MedicineDto?> UpdateAsync(Guid id, MedicineUpdateDto request)
    {
        await FileLock.WaitAsync();
        try
        {
            var medicines = await ReadMedicinesUnsafeAsync();
            var medicine = medicines.FirstOrDefault(item => item.Id == id);

            if (medicine is null)
            {
                return null;
            }

            medicine.FullName = request.FullName.Trim();
            medicine.Notes = request.Notes.Trim();
            medicine.ExpiryDate = request.ExpiryDate.Date;
            medicine.Quantity = request.Quantity;
            medicine.Price = Math.Round(request.Price, 2);
            medicine.Brand = request.Brand.Trim();

            await WriteMedicinesUnsafeAsync(medicines);

            return ToDto(medicine);
        }
        finally
        {
            FileLock.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await FileLock.WaitAsync();
        try
        {
            var medicines = await ReadMedicinesUnsafeAsync();
            var medicine = medicines.FirstOrDefault(item => item.Id == id);

            if (medicine is null)
            {
                return false;
            }

            medicines.Remove(medicine);
            await WriteMedicinesUnsafeAsync(medicines);

            return true;
        }
        finally
        {
            FileLock.Release();
        }
    }

    private async Task<List<Medicine>> ReadMedicinesUnsafeAsync()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);

        if (!File.Exists(_filePath))
        {
            await File.WriteAllTextAsync(_filePath, "[]");
            return [];
        }

        await using var stream = new FileStream(
            _filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 4096,
            useAsync: true);

        if (stream.Length == 0)
        {
            return [];
        }

        return await JsonSerializer.DeserializeAsync<List<Medicine>>(stream, _jsonOptions) ?? [];
    }

    private async Task WriteMedicinesUnsafeAsync(List<Medicine> medicines)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var tempPath = $"{_filePath}.{Guid.NewGuid():N}.tmp";

        await using (var stream = new FileStream(
            tempPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 4096,
            useAsync: true))
        {
            await JsonSerializer.SerializeAsync(stream, medicines, _jsonOptions);
        }

        File.Move(tempPath, _filePath, overwrite: true);
    }

    private static MedicineDto ToDto(Medicine medicine)
    {
        return new MedicineDto
        {
            Id = medicine.Id,
            FullName = medicine.FullName,
            Notes = medicine.Notes,
            ExpiryDate = medicine.ExpiryDate,
            Quantity = medicine.Quantity,
            Price = medicine.Price,
            Brand = medicine.Brand
        };
    }
}
