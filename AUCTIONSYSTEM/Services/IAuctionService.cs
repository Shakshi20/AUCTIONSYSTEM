using System.Collections.Generic;
using AUCTIONSYSTEM.Models;
using AUCTIONSYSTEM.Services;
using System.Threading.Tasks;

// Change 'NewFolder' to 'Services'
namespace AUCTIONSYSTEM.Services
{
    // It must be an 'interface', not a 'class'
    public interface IAuctionService
    {
        // Example methods to handle complex auction logic

        // Fetches items currently being bid on by a specific user
        Task<List<Item>> GetActiveBids(string userId);

        // Fetches all items created by a specific user
        Task<List<Item>> GetItemsBySeller(string sellerId);
    }
}