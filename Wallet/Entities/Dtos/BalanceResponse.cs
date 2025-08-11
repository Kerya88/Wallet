using System.Text.Json.Serialization;

namespace Wallet.Entities.Dtos;

public class BalanceResponse
{
    [JsonRequired]
    public Guid UserId { get; set; }
    [JsonRequired]
    public double Balance { get; set; }
}