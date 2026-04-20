using OrderApi.Application.DTOs;
using OrderApi.Application.DTOs.Conversions;
using OrderApi.Application.Interfaces;
using Polly.Registry;
using System.Linq;
using System.Net.Http.Json;
namespace OrderApi.Application.Services
{
    public class OrderService(IOrder orderInterface, HttpClient httpClient,
        ResiliencePipelineProvider<string> resiliencePipeline) : IOrderService
    {
        //GET PRODUCT
        public async Task<ProductDTO> GetProduct( int productId )
        {
            //Call ProductApi using HttpClient
            //Redirect this call to the API Gateway since product Api is not response to outsiders.
            var getProduct = await httpClient.GetAsync($"/api/products/{productId}");
            if (!getProduct.IsSuccessStatusCode)
                return null!;

            var product = await getProduct.Content.ReadFromJsonAsync<ProductDTO>();
            return product!;
        }

        //GET USER
        public async Task<AppUserDTO> GetUser(int userId)
        {
            //Call ProductApi using HttpClient
            //Redirect this call to the API Gateway since product Api is not response to outsiders.
            var getUser = await httpClient.GetAsync($"/api/authentication/{userId}");
            if (!getUser.IsSuccessStatusCode)
                return null!;

            var product = await getUser.Content.ReadFromJsonAsync<AppUserDTO>();
            return product!;
        }

        //GET ORDER DETAILS BY ID
        public  async Task<OrderDetailsDTO> GetOrderDetails(int orderId)
        {
            //Prepare order
            var order = await orderInterface.FindByIdAsync(orderId);
            if (order is null || order!.Id <= 0)
                return null!;

            //Get Retry Pipeline
            var retryPipeline = resiliencePipeline.GetPipeline("my-retry-pipeline");

            //Prepare product
            var productDTO = await retryPipeline.ExecuteAsync(async token => await GetProduct(order.ProductId));

            //Prepare Client
            var appUserDTO = await retryPipeline.ExecuteAsync(async token => await GetUser(order.ClientId));

            //Populate OrderDetails
            return new OrderDetailsDTO(
                  order.Id,
                  productDTO.Id,
                  appUserDTO.Id,
                  appUserDTO.Name,
                  appUserDTO.Email,
                  appUserDTO.Address,
                  appUserDTO.TelephoneNumber,
                  productDTO.Name,
                  order.PurchaseQuantity,
                  productDTO.Price,
                  productDTO.Quantity * order.PurchaseQuantity,
                  order.OrderedDate
                );
        }

        //GET ORDERS BY CLIENT ID
        public async Task<IEnumerable<OrderDTO>> GetOrdersByClientId(int clientId)
        {
            var orders = await orderInterface.GetOrdersAsync(o => o.ClientId == clientId);
            if (!orders.Any()) return Enumerable.Empty<OrderDTO>();

            return orders.Select(o =>
                   new OrderDTO(
                        o.Id,
                        o.ProductId,
                        o.ClientId,
                        o.PurchaseQuantity,
                        o.OrderedDate
                        ));
        }

    }
}
