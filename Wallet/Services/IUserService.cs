using Wallet.Entities;
using Wallet.Entities.Dtos;

namespace Wallet.Services;

public interface IUserService
{
    Task<User> RegisterUser(RegisterRequest request);
    Task<User?> GetUser(Guid userId);
    Task<User?> OperateBalance(Guid userId, double amount, bool increase);
}