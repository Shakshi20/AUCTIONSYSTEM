using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AUCTIONSYSTEM.Models
{
    public class Item
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")] // <-- FIX APPLIED
        public decimal StartingPrice { get; set; }

        [Column(TypeName = "decimal(18, 2)")] // <-- FIX APPLIED
        public decimal CurrentBid { get; set; } = 0;
        public string? ImageUrl { get; set; }

        [Required]
        public DateTime AuctionEndTime { get; set; }


        // Foreign Key - Seller
        public string? SellerId { get; set; }   // <-- add ?

        public ApplicationUser? Seller { get; set; }

        // Foreign Key - Winner
        public string? WinnerId { get; set; }
        public ApplicationUser? Winner { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Bid> Bids { get; set; } = new List<Bid>();
    }
}
