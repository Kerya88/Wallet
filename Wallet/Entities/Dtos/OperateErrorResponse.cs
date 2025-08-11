using System.Text.Json.Serialization;

namespace Wallet.Entities.Dtos;

public class OperateErrorResponse
{
    [JsonRequired]
    public string Error { get; set; }
}