using System.ComponentModel.DataAnnotations;

namespace BankApi.DTOs;

public class CreateAccountRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Owner { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "1000000000")]
    public decimal InitialBalance { get; set; }
}