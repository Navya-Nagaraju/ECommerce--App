using eCommerce.SharedLibrary.Response;
using FakeItEasy;
using FluentAssertions;
using OrderApi.Application.DTOs;
using OrderApi.Application.Interfaces;
using OrderApi.Application.Services;
using OrderApi.Domain.Entities;
using System.Linq.Expressions;

namespace UnitTest.OrderApi.Services
{
    public class OrderServiceTest
    {
        private readonly IOrderService orderServiceInterface;
        private readonly IOrder orderInterface;
        public OrderServiceTest() 
        {
            orderInterface = A.Fake<IOrder>();
            orderServiceInterface = A.Fake<IOrderService>();
        }

        //CREATE FAKE HTTP MESSAGE HANDLER
        public class FakeHttpMessageHandler(HttpResponseMessage response) : HttpMessageHandler
        {
            private readonly HttpResponseMessage _response = response;

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
             => Task.FromResult(_response);
        }

        //CREATE FAKE HTTP CLIENT USING FAKE HTTP MESSAGE HANDLER

        private static HttpClient CreateFakeHttpClient(object o)
        {
            var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK);
            var fakeHttpMessageHandler = new FakeHttpMessageHandler(httpResponseMessage);
            var _httpClient = new HttpClient(fakeHttpMessageHandler)
            {
                BaseAddress = new Uri("http://localhost")
            };
            return _httpClient;
        }

        //GET PRODUCT
        [Fact]
        public async Task GetProduct_ValidProductId_ReturnProduct()
        {
            //Arrange
            int productId = 1;
            var productDTO = new ProductDTO(1, "Product 1", 13, 56.78m);
            var _httpClient = CreateFakeHttpClient(productDTO);

            //System Under Test - UT
            //We only use the httpClient to make calls
            //Specify only httpClient and Null to the rest
            var _orderService = new OrderService(null!, _httpClient, null!);

            //Act
            var result = await _orderService.GetProduct(productId);

            //Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(productId);
            result.Name.Should().Be("Product 1");
        }

        [Fact]
        public async Task GetProduct_InvalidProductId_ReturnNull()
        {
            int product = 1;
            var _httpClient = CreateFakeHttpClient(null!);
            var _orderService = new OrderService(null!, _httpClient, null!);

            //Act
            var result = await _orderService.GetProduct(product);

            //assert
            result.Should().BeNull();
        }

        //GET CLIENT ORDERS BY ID
        [Fact]
        public async Task GetOrdersByClientId_OrderExist_ReturnOrderDetails()
        {
            //Arrange
            int clientId = 1;

            var orders = new List<Order>
            {
                new() { Id = 1, ProductId = 1, ClientId = clientId },
                new() { Id = 2, ProductId = 2, ClientId = clientId }
            };

            var orderRepo = A.Fake<IOrder>();

            A.CallTo(() => orderRepo.GetByAsync(A<Expression<Func<Order, bool>>>.Ignored))
                .Returns(Task.FromResult(orders.First()));

            var service = new OrderService(orderRepo, null!, null!);

            //Act
            var result = await service.GetOrdersByClientId(clientId);

            //Assert
            result.Should().NotBeNull();
        }
    }
}