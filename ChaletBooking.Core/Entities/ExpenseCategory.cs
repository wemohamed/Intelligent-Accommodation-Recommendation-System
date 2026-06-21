using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ChaletBooking.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

public class ExpenseCategory
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [Required]
    [MaxLength(100)]
    public string NameAr { get; set; }

    [ValidateNever]
    [JsonIgnore]
    public ICollection<Expense> Expenses { get; set; }
}
