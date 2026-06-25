using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using ProductList.Models;

namespace ProductList.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{



    [HttpGet("/getProducts")]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        using (var context = new AppDbContext())
        {
            var products = await context.Products.ToListAsync();
            return (products);


        }
    }

    [HttpPost("/addProduct")]
    public async Task<ActionResult> AddProduct([FromBody] Product product)
    {
        using (var context = new AppDbContext())
        {
            if (product == null) return BadRequest("Product cannot be null!!" + product);

            context.Products.Add(product);
            await context.SaveChangesAsync();
            return Ok(context.Products.ToList());


        }
    }
    [HttpDelete("/deleteProduct/{id}")]
    public async Task<ActionResult> ActionResult(int id)
    {
        using (var context = new AppDbContext())
        {
            var product = await context.Products.FirstOrDefaultAsync(p => p.Id == id.ToString());
            if (product == null) return NotFound("Product not found!!");

            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return Ok(context.Products.ToList());
        }
    }

    [HttpPut("/updateProduct/{id}")]
    public async Task<ActionResult> UpdateProduct([FromBody] Product product, int id)
    {
        using (var context = new AppDbContext())
        {
            var temp = await context.Products.FindAsync(id.ToString());
            if (temp == null || product == null) return BadRequest("Check your data!!");

            if (product.Name != null) temp.Name = product.Name;
            if (product.Price != null) temp.Price = product.Price;
            if (product.StockQuantity != null) temp.StockQuantity = product.StockQuantity;
            if (product.BrandId != null) temp.BrandId = product.BrandId;
            if (product.SubcategoryId != null) temp.SubcategoryId = product.SubcategoryId;
            await context.SaveChangesAsync();
            return Ok(context.Products.ToList());

        }
    }


    [HttpGet("/getProductById/{id}")]
    public async Task<ActionResult<Product>> GetProductById(int id)
    {
        String t = id.ToString();

        using (var context = new AppDbContext())
        {
            var product = await (from p in context.Products where p.Id == t select p).FirstOrDefaultAsync();
            if (product == null) return BadRequest("Product Not found");
            return product;
        }

    }

    [HttpGet("/getAllProductsItems")]
    public async Task<ActionResult<IEnumerable<Product>>> GetProductsItems()
    {
        using (var context = new AppDbContext())
        {
            var products = await (from product in context.Products join brand in context.Brands on product.BrandId equals brand.Id join subcategory in context.SubCategories on product.SubcategoryId equals subcategory.Id join category in context.Categories on subcategory.CategoryId equals category.Id select new {Product_Id=product.Id, Product_Name = product.Name, Product_Price = product.Price, Brand = brand.Name, Category = category.Name, SubCategory = subcategory.Name }).ToListAsync();

            
            if (products == null) return BadRequest("Product List is empty!!");
            // Console.WriteLine(products);
            return Ok(products);
        }
    }

    [HttpGet("/getProductsItemsById")]
    public async Task<ActionResult<IEnumerable<Product>>> GetProductsItemsById(int id)
    {
        using (var context = new AppDbContext())
        {
            var products = await (from product in context.Products join brand in context.Brands on product.BrandId equals brand.Id join subcategory in context.SubCategories on product.SubcategoryId equals subcategory.Id join category in context.Categories on subcategory.CategoryId equals category.Id where product.Id==id.ToString() select new {Product_Id=product.Id, Product_Name = product.Name, Product_Price = product.Price, Brand = brand.Name, Category = category.Name, SubCategory = subcategory.Name }).ToListAsync();

            
            if (products == null) return BadRequest("Product List is empty!!");
            // Console.WriteLine(products);
            return Ok(products);
        }
    }

}
//ToListAsync();