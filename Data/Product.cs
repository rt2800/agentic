using System.ComponentModel.DataAnnotations;

namespace CrudBlazorServer10.Data;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = default!;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0, 999999)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    // Optional: for concurrency control
    // [Timestamp]
    // public byte[] RowVersion { get; set; } = default!;
}
