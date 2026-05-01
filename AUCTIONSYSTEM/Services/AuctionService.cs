using AUCTIONSYSTEM.Data;
using AUCTIONSYSTEM.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AUCTIONSYSTEM.Services
{
    // This class 'implements' the IAuctionService interface
    public class AuctionService : IAuctionService
    {
        private readonly ApplicationDbContext _context;

        public AuctionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Item>> GetActiveBids(string userId)
        {
            // Logic to find items where the user has placed the current highest bid
            // or has any bids recorded in the Bids table
            var items = await _context.Bids
                .Where(b => b.BuyerId == userId)
                .Select(b => b.Item)
                .Distinct()
                .ToListAsync();

            return items;
        }

        public async Task<List<Item>> GetItemsBySeller(string sellerId)
        {
            // Logic to find all items the user is selling
            var items = await _context.Items
                .Where(i => i.SellerId == sellerId)
                .ToListAsync();

            return items;
        }
    }
}