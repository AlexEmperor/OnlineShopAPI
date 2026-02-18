using Api.Data;
using Api.Model;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controller
{
    [ApiController]
    [Route("api/[controller]/[Action]")]
    public class ProductController : StoreController
    {
        public ProductController(AppDbContext DbContext)
        :base(DbContext)
        {}

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            
            return Ok(new ResponseServer
            {
                StatusCode = HttpStatusCode.OK,
                Result = await DbContext.Products.ToListAsync()
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetProductsById(int id)
        {
            if (id < 0)
            {
                return BadRequest(new ResponseServer
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    IsSuccess = false,
                    ErrorMessages = {"Неверный id"}
                });
            }

            var product = await DbContext.Products
            .FirstOrDefaultAsync(x => x.Id == id);
           
            if (product == null)
            {
                return NotFound(new ResponseServer
                {
                    StatusCode = HttpStatusCode.NotFound,
                    IsSuccess = false,
                    ErrorMessages = 
                    {"Продукт по указанному id не найден"}
                });
            }
            else
            {
                return Ok(new ResponseServer
                {
                    StatusCode = HttpStatusCode.OK,
                    Result = product
                });
            }            
        }
    }
}