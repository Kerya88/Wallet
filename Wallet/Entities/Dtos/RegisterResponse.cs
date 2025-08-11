using System.Text.Json.Serialization;

namespace Wallet.Entities.Dtos;

public class RegisterResponse
{
    [JsonRequired]
    public Guid UserId { get; set; }
    [JsonRequired]
    public string Email { get; set; }
    [JsonRequired]
    public double Balance { get; set; }
}