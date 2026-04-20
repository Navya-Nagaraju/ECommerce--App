using Azure;
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Response;
using Microsoft.EntityFrameworkCore;
using OrderApi.Application.Interfaces;
using OrderApi.Domain.Entities;
using OrderApi.Infrastructure.Data;
using System.Linq.Expressions;

namespace OrderApi.Infrastructure.Repositories
{
    public class OrderRepository(OrderDbContext context) : IOrder
    {
        public async Task<OperationResponse> CreateAsync(Order entity)
        {
            try
            {
                var order = context.Orders.Add(entity).Entity;
                await context .SaveChangesAsync();
                return order.Id > 0 ? new OperationResponse(true, "Order Placed successfully") :
                    new OperationResponse(false, "Error Occurred while placing order");

            }catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new OperationResponse(false, "Error Occurred while placing order"); 
            }
        }

        public async Task<OperationResponse> DeleteAsync(Order entity)
        {
            try
            {
                var order = FindByIdAsync(entity.Id);
                if (order is null)
                    return new OperationResponse(false, "Order not found");

                context.Orders.Remove(entity);
                await context.SaveChangesAsync();
                return new OperationResponse(true, "Order successfully deleted");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new OperationResponse(false, "Error Occurred while deleting order");
            }
        }

        public async Task<Order> FindByIdAsync(int id)
        {
            try
            {
                var order = await context.Orders!.FindAsync(id);
                return order is not null ? order : null!;

            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Error Occurred while retrieving order");
            }
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            try
            {
                var orders = await context.Orders.AsNoTracking().ToListAsync();
                return orders is not null ? orders : null!; 

            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Error Occurred while retrieving orders");
            }
        }

        public async Task<Order> GetByAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var order = await context.Orders.Where(predicate).FirstOrDefaultAsync();
                return order is not null ? order : null!;   
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Error Occurred while retrieving orders");
            }
        }

        public async Task<IEnumerable<Order>> GetOrdersAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                var orders = await context.Orders.Where(predicate).ToListAsync();
                return orders is not null ? orders : null!;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                throw new Exception("Error Occurred while placing order");
            }
        }

        public async Task<OperationResponse> UpdateAsync(Order entity)
        {
            try
            {
                var order = await FindByIdAsync(entity.Id);
                if (order is null)
                    return new OperationResponse(false, $"order not found");

                context.Entry(order).State = EntityState.Detached;
                context.Orders.Update(entity);  
                await context.SaveChangesAsync();
                return new OperationResponse(true, "Order Updated");

            }catch (Exception ex)
            {
                LogException.LogExceptions(ex);

                return new OperationResponse(false, "Error Occurred while Updating order"); 
            }
        }
    }
}
