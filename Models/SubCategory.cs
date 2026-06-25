using System;
using System.Collections.Generic;

namespace ProductList.Models;

public partial class SubCategory
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? CategoryId { get; set; }

    public string? Description { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
