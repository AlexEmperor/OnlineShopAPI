using Api.Data;
using Api.Model;
using Api.ModelDto;
using Api.Service;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller
{
    public class OrderController : StoreController
    {
        private readonly OrdersService ordersService;

        public OrderController(AppDbContext DbContext, OrdersService ordersService) : base(DbContext)
        {
            this.ordersService = ordersService;
        }


        [HttpPost]
        public async Task<ActionResult<ResponseServer>> CreateOrder(
            [FromBody] OrderHeaderCreateDto orderHeaderCreateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ErrorMessages = { "Неверное состояние модели заказа" }
                });
            }

            try
            {
                var order = await ordersService.CreateOrderAsync(orderHeaderCreateDto);
                //order.OrderDetailItems = null;
                return Ok(new ResponseServer
                {
                    StatusCode = System.Net.HttpStatusCode.Created,
                    Result = order
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ErrorMessages = { "Невероятная ошибка", ex.Message }
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseServer>> GetOrder(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ErrorMessages = { "Неверный идентификатор заказа" }
                });
            }

            try
            {
                var orderHeader = await ordersService.GetOrderById(id);

                return orderHeader == null
                    ? (ActionResult<ResponseServer>)NotFound(new ResponseServer
                    {
                        IsSuccess = false,
                        StatusCode = System.Net.HttpStatusCode.NotFound,
                        ErrorMessages = { "Заказ не найден" }
                    })

                    : (ActionResult<ResponseServer>)Ok(new ResponseServer
                    {
                        StatusCode = System.Net.HttpStatusCode.OK,
                        Result = orderHeader
                    });
            }
            catch (Exception ex)
            {

                return BadRequest(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ErrorMessages = { "Что-то пошло не так", ex.Message }
                });
            }

        }
    }
}