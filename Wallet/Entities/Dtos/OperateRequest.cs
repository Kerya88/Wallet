using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Wallet.Entities.Dtos;

public class OperateRequest
{
    [JsonRequired]
    [Range(0.00000000000000000001, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public double Amount { get; set; }
}