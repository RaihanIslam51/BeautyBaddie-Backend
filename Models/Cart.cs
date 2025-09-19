using System;
using System.Collections.Generic;

namespace BeautyBudde.Models;

public partial class Cart
{
    public int CartId { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal? TotalPrice { get; set; }

    public DateTime AddedOn { get; set; }

    public string? ProductName { get; set; }
    public string? ProductImageUrl { get; set; }

    public string? Email { get; set; }

}
