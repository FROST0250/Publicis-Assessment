using ABCPharmacy.Api.DTOs;
using ABCPharmacy.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MedicinesController : ControllerBase
{
    private readonly IMedicineService _medicineService;

    public MedicinesController(IMedicineService medicineService)
    {
        _medicineService = medicineService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MedicineDto>>> GetMedicines([FromQuery] string? search)
    {
        var medicines = await _medicineService.GetAllAsync(search);
        return Ok(medicines);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MedicineDto>> GetMedicine(Guid id)
    {
        var medicine = await _medicineService.GetByIdAsync(id);
        return medicine is null ? NotFound() : Ok(medicine);
    }

    [HttpPost]
    public async Task<ActionResult<MedicineDto>> AddMedicine([FromBody] MedicineCreateDto request)
    {
        var created = await _medicineService.CreateAsync(request);
        return CreatedAtAction(nameof(GetMedicine), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MedicineDto>> UpdateMedicine(Guid id, [FromBody] MedicineUpdateDto request)
    {
        var updated = await _medicineService.UpdateAsync(id, request);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteMedicine(Guid id)
    {
        var deleted = await _medicineService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
