using Api.Common;
using Api.Data;
using Api.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Service.Payment
{
    public class FakePaymentService : IPaymentService
    {
        private readonly AppDbContext dbContext;

        public FakePaymentService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ActionResult<ResponseServer>> HandlePaymentAsync(
            string userId, int orderHeaderId, string cardNumber)
        {
            var shoppingCart = await dbContext.ShoppingCarts
                .Include(x => x.CartItems)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (shoppingCart == null || shoppingCart.CartItems == null || shoppingCart.CartItems.Count == 0)
            {
                return new BadRequestObjectResult(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ErrorMessages = { "Корзина пуста или не найдена" }
                });
            }

            shoppingCart.TotalAmount = shoppingCart.CartItems.Sum(x => x.Quantity * x.Product.Price);

            var orderHeader = await dbContext
    .OrderHeaders.FindAsync(orderHeaderId);
            orderHeader.Status = SharedData.OrderStatus.ReadyToShip;

            if (orderHeader == null)
            {
                return new BadRequestObjectResult(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ErrorMessages = { "Такого заказа не существует" }
                });
            }

            await Task.Delay(5000);

            PaymentResponse paymentResponse = cardNumber == "1111 2222 3333 4444"
                ? new PaymentResponse
                {
                    Success = true,
                    IntentId = "fake_intent_id",
                    Secret = "Fake_secret"
                }
                : new PaymentResponse
                {
                    Success = false,
                    IntentId = String.Empty,
                    Secret = String.Empty,
                    ErrorMessage = "Недействительная карта"
                };

            if (!paymentResponse.Success)
            {
                return new BadRequestObjectResult(new ResponseServer
                {
                    IsSuccess = false,
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    ErrorMessages = { paymentResponse.ErrorMessage },
                    Result = paymentResponse
                });
            }

            await dbContext.SaveChangesAsync();

            return new OkObjectResult(new ResponseServer
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Result = orderHeader
            });
        }
    }
}
