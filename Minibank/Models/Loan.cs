using System.ComponentModel.DataAnnotations;

namespace MiniBank.Models
{
    public class Loan
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public Guid AccountId { get; set; }
        public decimal Salary { get; set; }
        public decimal ApprovedAmount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}