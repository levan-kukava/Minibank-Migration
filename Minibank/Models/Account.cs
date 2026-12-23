using System.ComponentModel.DataAnnotations;

namespace MiniBank.Models
{
    public class Account
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 0;
        [Required]
        public Guid UserId { get; set; }
        public string Currency { get; set; } = "GEL";
    }
}