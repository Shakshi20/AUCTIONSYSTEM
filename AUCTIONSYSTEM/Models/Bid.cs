using System.ComponentModel.DataAnnotations;

namespace AUCTIONSYSTEM.Models
{
    public class Bid
    {
        public int Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime BidTime { get; set; } = DateTime.Now;

        // Foreign Key - Buyer
        public string BuyerId { get; set; }
        public ApplicationUser? Buyer { get; set; }

        // Foreign Key - Item
        public int ItemId { get; set; }
        public Item? Item { get; set; }
    }
}
