using System.ComponentModel.DataAnnotations;

namespace ABCPharmacy.Api.DTOs;

public sealed class MedicineUpdateDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    [Required]
    public DateTime ExpiryDate { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than or equal to 0.")]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than or equal to 0.")]
    public decimal Price { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Brand { get; set; } = string.Empty;
}
