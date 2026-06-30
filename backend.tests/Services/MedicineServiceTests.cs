using System.Text.Json;
using ABCPharmacy.Api.DTOs;
using ABCPharmacy.Api.Models;
using ABCPharmacy.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Moq;
using Xunit;

namespace ABCPharmacy.Api.Tests.Services;

public sealed class MedicineServiceTests : IDisposable
{
    private readonly string _tempDir;
    private readonly string _dataDir;
    private readonly string _filePath;
    private readonly Mock<IWebHostEnvironment> _mockEnv;
    private readonly MedicineService _service;

    public MedicineServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "ABCPharmacy_Tests_" + Guid.NewGuid().ToString("N"));
        _dataDir = Path.Combine(_tempDir, "Data");
        _filePath = Path.Combine(_dataDir, "medicines.json");

        _mockEnv = new Mock<IWebHostEnvironment>();
        _mockEnv.Setup(m => m.ContentRootPath).Returns(_tempDir);

        _service = new MedicineService(_mockEnv.Object);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            try
            {
                Directory.Delete(_tempDir, true);
            }
            catch
            {
                // Ignore cleanup errors in tests if files are locked temporarily
            }
        }
    }

    private async Task SeedMedicinesAsync(List<Medicine> medicines)
    {
        Directory.CreateDirectory(_dataDir);
        var json = JsonSerializer.Serialize(medicines, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });
        await File.WriteAllTextAsync(_filePath, json);
    }

    private async Task<List<Medicine>> ReadMedicinesAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }
        var json = await File.ReadAllTextAsync(_filePath);
        if (string.IsNullOrWhiteSpace(json) || json == "[]")
        {
            return [];
        }
        return JsonSerializer.Deserialize<List<Medicine>>(json, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }) ?? [];
    }

    [Fact]
    public async Task GetAllAsync_ReturnsSortedMedicines_WhenNoSearchFilter()
    {
        // Arrange
        var medicines = new List<Medicine>
        {
            new() { Id = Guid.NewGuid(), FullName = "Paracetamol", Notes = "Pain relief", ExpiryDate = DateTime.Today.AddYears(1), Quantity = 10, Price = 1.99m, Brand = "Brand A" },
            new() { Id = Guid.NewGuid(), FullName = "Aspirin", Notes = "Heart health", ExpiryDate = DateTime.Today.AddYears(2), Quantity = 20, Price = 2.49m, Brand = "Brand B" }
        };
        await SeedMedicinesAsync(medicines);

        // Act
        var result = await _service.GetAllAsync(null);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Aspirin", result[0].FullName); // Alphabetical sort check
        Assert.Equal("Paracetamol", result[1].FullName);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsFilteredAndSortedMedicines_WhenSearchFilterProvided()
    {
        // Arrange
        var medicines = new List<Medicine>
        {
            new() { Id = Guid.NewGuid(), FullName = "Aspirin 100mg", Notes = "Heart health", ExpiryDate = DateTime.Today.AddYears(2), Quantity = 20, Price = 2.49m, Brand = "Brand B" },
            new() { Id = Guid.NewGuid(), FullName = "Paracetamol 500mg", Notes = "Pain relief", ExpiryDate = DateTime.Today.AddYears(1), Quantity = 10, Price = 1.99m, Brand = "Brand A" },
            new() { Id = Guid.NewGuid(), FullName = "Ibuprofen 200mg", Notes = "Pain relief", ExpiryDate = DateTime.Today.AddYears(1), Quantity = 15, Price = 3.99m, Brand = "Brand C" }
        };
        await SeedMedicinesAsync(medicines);

        // Act
        var result = await _service.GetAllAsync("  PaRa  "); // Check case insensitivity and trimming of search

        // Assert
        var item = Assert.Single(result);
        Assert.Equal("Paracetamol 500mg", item.FullName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMedicine_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var medicine = new Medicine { Id = id, FullName = "Aspirin", Notes = "Heart health", ExpiryDate = DateTime.Today, Quantity = 20, Price = 2.49m, Brand = "Brand B" };
        await SeedMedicinesAsync([medicine]);

        // Act
        var result = await _service.GetByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("Aspirin", result.FullName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotExists()
    {
        // Arrange
        var medicine = new Medicine { Id = Guid.NewGuid(), FullName = "Aspirin", Notes = "Heart health", ExpiryDate = DateTime.Today, Quantity = 20, Price = 2.49m, Brand = "Brand B" };
        await SeedMedicinesAsync([medicine]);

        // Act
        var result = await _service.GetByIdAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_TrimsInputAndSavesMedicine()
    {
        // Arrange
        var request = new MedicineCreateDto
        {
            FullName = "  Ibuprofen 400mg  ",
            Notes = "  For headaches  ",
            ExpiryDate = DateTime.Today.AddMonths(6),
            Quantity = 50,
            Price = 5.6789m, // Should round to 5.68
            Brand = "  Brand Generic  "
        };

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Ibuprofen 400mg", result.FullName);
        Assert.Equal("For headaches", result.Notes);
        Assert.Equal("Brand Generic", result.Brand);
        Assert.Equal(5.68m, result.Price);
        Assert.Equal(request.ExpiryDate.Date, result.ExpiryDate);

        var fileContents = await ReadMedicinesAsync();
        var savedItem = Assert.Single(fileContents);
        Assert.Equal(result.Id, savedItem.Id);
        Assert.Equal("Ibuprofen 400mg", savedItem.FullName);
        Assert.Equal(5.68m, savedItem.Price);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesPersistedMedicine_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var medicine = new Medicine { Id = id, FullName = "Old Name", Notes = "Old notes", ExpiryDate = DateTime.Today, Quantity = 5, Price = 1.00m, Brand = "Old brand" };
        await SeedMedicinesAsync([medicine]);

        var request = new MedicineUpdateDto
        {
            FullName = "  New Name  ",
            Notes = "  New notes  ",
            ExpiryDate = DateTime.Today.AddDays(10),
            Quantity = 10,
            Price = 1.999m, // Should round to 2.00
            Brand = "  New brand  "
        };

        // Act
        var result = await _service.UpdateAsync(id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.Id);
        Assert.Equal("New Name", result.FullName);
        Assert.Equal("New notes", result.Notes);
        Assert.Equal("New brand", result.Brand);
        Assert.Equal(2.00m, result.Price);

        var fileContents = await ReadMedicinesAsync();
        var savedItem = Assert.Single(fileContents);
        Assert.Equal("New Name", savedItem.FullName);
        Assert.Equal(2.00m, savedItem.Price);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenNotExists()
    {
        // Arrange
        var request = new MedicineUpdateDto { FullName = "Name", Notes = "Notes", ExpiryDate = DateTime.Today, Quantity = 1, Price = 1.00m, Brand = "Brand" };

        // Act
        var result = await _service.UpdateAsync(Guid.NewGuid(), request);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_RemovesMedicine_WhenExists()
    {
        // Arrange
        var id = Guid.NewGuid();
        var medicine = new Medicine { Id = id, FullName = "Aspirin", Notes = "Notes", ExpiryDate = DateTime.Today, Quantity = 20, Price = 2.49m, Brand = "Brand B" };
        await SeedMedicinesAsync([medicine]);

        // Act
        var result = await _service.DeleteAsync(id);

        // Assert
        Assert.True(result);

        var fileContents = await ReadMedicinesAsync();
        Assert.Empty(fileContents);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotExists()
    {
        // Arrange
        var medicine = new Medicine { Id = Guid.NewGuid(), FullName = "Aspirin", Notes = "Notes", ExpiryDate = DateTime.Today, Quantity = 20, Price = 2.49m, Brand = "Brand B" };
        await SeedMedicinesAsync([medicine]);

        // Act
        var result = await _service.DeleteAsync(Guid.NewGuid());

        // Assert
        Assert.False(result);

        var fileContents = await ReadMedicinesAsync();
        Assert.Single(fileContents);
    }
}
