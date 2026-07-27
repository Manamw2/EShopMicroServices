using Basket.API.Models;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace Basket.API.Data
{
    public class CashedBasketRepository(IBasketRepository basketRepository, IDistributedCache cashe) 
        : IBasketRepository
    {
        public async Task<bool> DeleteBasketAsync(string userName, CancellationToken cancellationToken = default)
        {
            await basketRepository.DeleteBasketAsync(userName, cancellationToken);
            await cashe.RemoveAsync(userName, cancellationToken);
            return true;
        }

        public async Task<ShoppingCart> GetBasketAsync(string userName, CancellationToken cancellationToken = default)
        {
            var cashedBasket = await cashe.GetStringAsync(userName, cancellationToken);
            if (!string.IsNullOrEmpty(cashedBasket))
                return JsonSerializer.Deserialize<ShoppingCart>(cashedBasket)!;
            var basket = await basketRepository.GetBasketAsync(userName, cancellationToken);
            await cashe.SetStringAsync(userName, JsonSerializer.Serialize(basket), cancellationToken);
            return basket;
        }

        public async Task<ShoppingCart> StoreBasketAsync(ShoppingCart cart, CancellationToken cancellationToken = default)
        {
            await basketRepository.StoreBasketAsync(cart, cancellationToken);
            await cashe.SetStringAsync(cart.UserName, JsonSerializer.Serialize(cart), cancellationToken);
            return cart;
        }
    }
}
