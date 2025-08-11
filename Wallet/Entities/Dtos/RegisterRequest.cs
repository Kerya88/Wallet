using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Wallet.Entities.Dtos;

public class RegisterRequest
{
    [EmailAddress]
    [JsonRequired]
    public string Email { get; set; }
}