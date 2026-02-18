using Microsoft.AspNetCore.Mvc;
using Api.Data;
namespace Api.Controller
{
    [ApiController]
    [Route("api/[controller]/[Action]")]
    public class StoreController : ControllerBase
    {
        protected readonly AppDbContext DbContext;
        public StoreController(AppDbContext DbContext)
        {
            this.DbContext = DbContext;
        }
    }
}