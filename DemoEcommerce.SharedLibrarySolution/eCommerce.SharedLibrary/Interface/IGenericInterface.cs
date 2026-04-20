using eCommerce.SharedLibrary.Response;
using System.Linq.Expressions;

namespace eCommerce.SharedLibrary.Interface
{
    //T is a generic type placeholdeer
    //It acts like a variable for a class type where T can be product, order, customer, category

    public interface IGenericInterface<T> where T:class 
    {
        //Task represent asynchronous execution
        //async means it perform th backend operation without blocking the service
        Task<OperationResponse> CreateAsync(T entity); 
        Task<OperationResponse> UpdateAsync(T entity);
        Task<OperationResponse> DeleteAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync(); // Here IEnumerable means collection T objects where it is read only , iterable and lazy loaded.
        Task<T> FindByIdAsync(int id); //I am running T in the future am running asynchronously
        Task<T> GetByAsync(Expression<Func<T, bool>> predicate); // Pass a condition as a function I will convert it into a db query.

        //In the above statement T is and entity either product, order, customer etc
        // Func<T, bool> = Function that takes product and returens true or false
        //Expression means EF core can translate it into sql.

        //Predicate parameter contains our filtering rule
    }
}
