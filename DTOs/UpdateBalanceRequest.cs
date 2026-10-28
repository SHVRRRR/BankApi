using System.ComponentModel.DataAnnotations;

namespace BankApi.DTOs;

public class UpdateBalanceRequest
{
    [Range(typeof(decimal), "0", "1000000000")]
    public decimal NewBalance { get; set; }
}