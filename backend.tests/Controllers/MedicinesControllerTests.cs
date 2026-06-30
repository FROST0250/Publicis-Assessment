using ABCPharmacy.Api.Controllers;
using ABCPharmacy.Api.DTOs;
using ABCPharmacy.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ABCPharmacy.Api.Tests.Controllers;

public sealed class MedicinesControllerTests
{
    private readonly Mock<IMedicineService> _mockService;
    private readonly MedicinesController _controller;

    public MedicinesControllerTests()
    {
        _mockService = new Mock<IMedicineService>();
        _controller = new MedicinesController(_mockService.Object);
    }

    [Fact]
    public async Task GetMedicines_ReturnsOkWithMedicines()
    {
        // Arrange
        var search = "paracetamol";
        var expectedMedicines = new List<MedicineDto>
        {
            new() { Id = Guid.NewGuid(), FullName = "Paracetamol 500mg", Quantity = 10, Price = 1.99m, Brand = "Brand A" }
        };
        _mockService.Setup(s => s.GetAllAsync(search)).ReturnsAsync(expectedMedicines);

        // Act
        var result = await _controller.GetMedicines(search);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedMedicines = Assert.IsAssignableFrom<IReadOnlyList<MedicineDto>>(okResult.Value);
        Assert.Single(returnedMedicines);
        Assert.Equal(expectedMedicines[0].Id, returnedMedicines[0].Id);
    }

    [Fact]
    public async Task GetMedicine_WithExistingId_ReturnsOkWithMedicine()
    {
        // Arrange
        var id = Guid.NewGuid();
        var medicine = new MedicineDto { Id = id, FullName = "Aspirin", Quantity = 5, Price = 2.50m, Brand = "Brand B" };
        _mockService.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(medicine);

        // Act
        var result = await _controller.GetMedicine(id);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedMedicine = Assert.IsType<MedicineDto>(okResult.Value);
        Assert.Equal(id, returnedMedicine.Id);
    }

    [Fact]
    public async Task GetMedicine_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockService.Setup(s => s.GetByIdAsync(id)).ReturnsAsync((MedicineDto?)null);

        // Act
        var result = await _controller.GetMedicine(id);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task AddMedicine_ReturnsCreatedAtAction()
    {
        // Arrange
        var request = new MedicineCreateDto { FullName = "Ibuprofen", Quantity = 20, Price = 3.00m, Brand = "Brand C" };
        var created = new MedicineDto { Id = Guid.NewGuid(), FullName = "Ibuprofen", Quantity = 20, Price = 3.00m, Brand = "Brand C" };
        _mockService.Setup(s => s.CreateAsync(request)).ReturnsAsync(created);

        // Act
        var result = await _controller.AddMedicine(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(MedicinesController.GetMedicine), createdResult.ActionName);
        Assert.Equal(created.Id, createdResult.RouteValues?["id"]);
        Assert.Equal(created, createdResult.Value);
    }

    [Fact]
    public async Task UpdateMedicine_WithExistingId_ReturnsOkWithUpdatedMedicine()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new MedicineUpdateDto { FullName = "Ibuprofen Updated", Quantity = 15, Price = 3.50m, Brand = "Brand C" };
        var updated = new MedicineDto { Id = id, FullName = "Ibuprofen Updated", Quantity = 15, Price = 3.50m, Brand = "Brand C" };
        _mockService.Setup(s => s.UpdateAsync(id, request)).ReturnsAsync(updated);

        // Act
        var result = await _controller.UpdateMedicine(id, request);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedMedicine = Assert.IsType<MedicineDto>(okResult.Value);
        Assert.Equal(id, returnedMedicine.Id);
        Assert.Equal("Ibuprofen Updated", returnedMedicine.FullName);
    }

    [Fact]
    public async Task UpdateMedicine_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new MedicineUpdateDto { FullName = "Ibuprofen Updated", Quantity = 15, Price = 3.50m, Brand = "Brand C" };
        _mockService.Setup(s => s.UpdateAsync(id, request)).ReturnsAsync((MedicineDto?)null);

        // Act
        var result = await _controller.UpdateMedicine(id, request);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task DeleteMedicine_WithExistingId_ReturnsNoContent()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(id)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteMedicine(id);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteMedicine_WithNonExistingId_ReturnsNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mockService.Setup(s => s.DeleteAsync(id)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteMedicine(id);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}
