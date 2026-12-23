using System.ComponentModel.DataAnnotations;

namespace MiniBank.Models
{
    public class Card
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public Guid AccountId { get; set; }
        public string CardType { get; set; } = string.Empty;
        public string CardCategory { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public decimal Balance { get; set; } = 0;
    }
}