using Api.Data;
using Api.Service;

namespace Api.Controller
{
    public class OrderController : StoreController
    {
        private readonly OrdersService ordersService;

        public OrderController(AppDbContext DbContext, OrdersService ordersService) : base(DbContext)
        {
            this.ordersService = ordersService;
        }
    }
}