using AuthenticationApi.Application.DTOs;
using eCommerce.SharedLibrary.Response;

namespace AuthenticationApi.Application.Interfaces
{
    public interface IUser
    {
        Task<OperationResponse> Register(AppUserDTO appUserDTO);
        Task<OperationResponse> Login(LoginDTO loginDTO);
        Task<GetUserDTO> GetUser(int userId);
    }
}
