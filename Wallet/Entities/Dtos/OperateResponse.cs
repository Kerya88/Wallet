using System.Text.Json.Serialization;

namespace Wallet.Entities.Dtos;

public class OperateResponse
{
    [JsonRequired]
    public Guid UserId { get; set; }
    [JsonRequired]
    public double NewBalance { get; set; }
}