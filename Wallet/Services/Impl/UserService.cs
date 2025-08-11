using Wallet.Entities;
using Wallet.Entities.Dtos;
using Wallet.Repositories;

namespace Wallet.Services.Impl;

public class UserService(IRepository<User> repository, ILogger<UserService> logger) : IUserService
{
    public async Task<User> RegisterUser(RegisterRequest request)
    {
        var newUser = new User
        {
            Email = request.Email,
            Balance = 0
        };
        
        return await repository.CreateAsync(newUser);
    }

    public async Task<User?> GetUser(Guid userId)
    {
        return await repository.GetAsync(userId);
    }
    
    public async Task<User?> OperateBalance(Guid userId, double amount, bool increase)
    {
        var user = await repository.GetAsync(userId);

        if (user == null)
        {
            return null;
        }

        if (increase)
        {
            user.Balance += amount;
        }
        else
        {
            user.Balance -= amount;
        }
        
        if (user.Balance >= 0)
        {
            await repository.UpdateAsync(user);
            
            logger.LogInformation("User {UserId} balance {Operation}", user.Id, increase ? "increased" : "decreased");
            
            return user;
        }

        throw new ArgumentOutOfRangeException(nameof(amount), "Insufficient balance");
    }
}