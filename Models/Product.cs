using System;
using System.Collections.Generic;

namespace BeautyBudde.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public string? Category { get; set; }

    public bool Status { get; set; }

    public string? ImageUrl { get; set; }
}
