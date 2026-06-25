using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProductList.Models;

public partial class Product
{
    public string Id { get; set; } = null!;

    public string? SubcategoryId { get; set; }

    public string? BrandId { get; set; }

    public string? Name { get; set; }

    public double? Price { get; set; }

    public int? StockQuantity { get; set; }

    public string? Status { get; set; }

    // [JsonIgnore]
    public virtual Brand? Brand { get; set; }
    // [JsonIgnore]
    public virtual SubCategory? Subcategory { get; set; }
}
