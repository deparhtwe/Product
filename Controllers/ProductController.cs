using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using ProductList.Models;

namespace ProductList.Controllers;

[ApiController]
[Route("api/[controller]")]
[ApiKey]
public class ProductController (AppDbContext _context): ControllerBase
{



    [HttpGet("/getProducts")]
    [EndpointSummary("GetProducts")]
    
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
          var products = await _context.Products.ToListAsync();
            return (products);


        
    }

    [HttpPost("/addProduct")]
    [EndpointSummary("AddProduct")]
    public async Task<ActionResult> AddProduct([FromBody] Product product)
    {
        
            if (product == null) return BadRequest("Product cannot be null!!" + product);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(_context.Products.ToList());


        
    }

    
    [HttpDelete("/deleteProduct/{id}")]
    [EndpointSummary("DeleteProduct")]
    public async Task<ActionResult> ActionResult(int id)
    {
        
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id.ToString());
            if (product == null) return NotFound("Product not found!!");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return Ok(_context.Products.ToList());
        
    }

    [HttpPut("/updateProduct/{id}")]
    [EndpointSummary("UpdateProduct")]
    public async Task<ActionResult> UpdateProduct([FromBody] Product product, int id)
    {
            var temp = await _context.Products.FindAsync(id.ToString());
            if (temp == null || product == null) return BadRequest("Check your data!!");

            if (product.Name != null) temp.Name = product.Name;
            if (product.Price != null) temp.Price = product.Price;
            if (product.StockQuantity != null) temp.StockQuantity = product.StockQuantity;
            if (product.BrandId != null) temp.BrandId = product.BrandId;
            if (product.SubcategoryId != null) temp.SubcategoryId = product.SubcategoryId;
            await _context.SaveChangesAsync();
            return Ok(_context.Products.ToList());

        
    }


    [HttpGet("/getProductById/{id}")]
    [EndpointSummary("GetProductById")]
    public async Task<ActionResult<Product>> GetProductById(int id)
    {
        String t = id.ToString();

        
            var product = await (from p in _context.Products where p.Id == t select p).FirstOrDefaultAsync();
            if (product == null) return BadRequest("Product Not found");
            return product;
        

    }

    [HttpGet("/getAllProductsItems")]
    [EndpointSummary("GetAllProductItems")]
    public async Task<ActionResult<IEnumerable<Product>>> GetProductsItems()
    {
        
            var products = await (from product in _context.Products join brand in _context.Brands on product.BrandId equals brand.Id join subcategory in _context.SubCategories on product.SubcategoryId equals subcategory.Id join category in _context.Categories on subcategory.CategoryId equals category.Id select new {Product_Id=product.Id, Product_Name = product.Name, Product_Price = product.Price, Brand = brand.Name, Category = category.Name, SubCategory = subcategory.Name }).ToListAsync();

            
            if (products == null) return BadRequest("Product List is empty!!");
            // Console.WriteLine(products);
            return Ok(products);
        
    }

    [HttpGet("/getProductsItemsById")]
    [EndpointSummary("GetProductItemsById")]
    public async Task<ActionResult<IEnumerable<Product>>> GetProductsItemsById(int id)
    {
        
            var products = await (from product in _context.Products join brand in _context.Brands on product.BrandId equals brand.Id join subcategory in _context.SubCategories on product.SubcategoryId equals subcategory.Id join category in _context.Categories on subcategory.CategoryId equals category.Id where product.Id==id.ToString() select new {Product_Id=product.Id, Product_Name = product.Name, Product_Price = product.Price, Brand = brand.Name, Category = category.Name, SubCategory = subcategory.Name }).ToListAsync();

            
            if (products == null) return BadRequest("Product List is empty!!");
            // Console.WriteLine(products);
            return Ok(products);
        
    }







    

}
//ToListAsync();