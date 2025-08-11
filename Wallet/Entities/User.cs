using System.ComponentModel.DataAnnotations;

namespace Wallet.Entities;

public class User : BaseEntity
{
    [Required, EmailAddress]
    public string Email { get; set; }
    [Range(0, double.MaxValue, ErrorMessage = "Amount must be greater or equal than 0.")]
    public double Balance { get; set; }
}