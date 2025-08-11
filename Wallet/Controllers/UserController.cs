using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Wallet.Entities;
using Wallet.Entities.Dtos;
using Wallet.Services;

namespace Wallet.Controllers;

[ApiController]
[Route("api/users")]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var newUser = await userService.RegisterUser(request);
            
            var response = new RegisterResponse
            {
                UserId = newUser.Id,
                Email = newUser.Email,
                Balance = newUser.Balance
            };
            
            return Created($"/api/users/{response.UserId}/balance", response);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 19 && sqliteEx.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            return Conflict(new { field = "email", message = "Email уже зарегистрирован." });
        }
        catch (Exception e)
        {
            return Problem(e.ToString());
        }
    }
    
    [HttpGet("{userId:guid}/balance")]
    public async Task<IActionResult> GetBalance(Guid userId)
    {
        try
        {
            var user = await userService.GetUser(userId);

            if (user == null)
            {
                return NotFound("User not found");
            }
            
            var response = new BalanceResponse
            {
                UserId = user.Id,
                Balance = user.Balance
            };
            
            return Ok(response);
        }
        catch (Exception e)
        {
            return Problem(e.ToString());
        }
    }
    
    [HttpPost("{userId:guid}/deposit")]
    [HttpPost("{userId:guid}/withdraw")]
    public async Task<IActionResult> DecreaseBalance(Guid userId, [FromBody] OperateRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        try
        {
            var path = HttpContext.Request.Path.Value!;
            
            User? user = null;
            
            if (path.EndsWith("/deposit", StringComparison.OrdinalIgnoreCase))
            {
                user = await userService.OperateBalance(userId, request.Amount, true);
            }
            else if (path.EndsWith("/withdraw", StringComparison.OrdinalIgnoreCase))
            {
                user = await userService.OperateBalance(userId, request.Amount, false);
            }

            if (user == null)
            {
                return NotFound("User not found");
            }
            
            var response = new OperateResponse
            {
                UserId = user.Id,
                NewBalance = user.Balance
            };
            
            return Ok(response);
        }
        catch (ArgumentOutOfRangeException e)
        {
            var response = new OperateErrorResponse()
            {
                Error = e.Message
            };
            
            return Ok(response);
        }
        catch (Exception e)
        {
            return Problem(e.ToString());
        }
    }
}