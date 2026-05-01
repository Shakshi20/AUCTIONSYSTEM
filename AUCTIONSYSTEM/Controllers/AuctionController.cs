using AUCTIONSYSTEM.Data;
using AUCTIONSYSTEM.Models;
using AUCTIONSYSTEM.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims; // Required for User.FindFirstValue

namespace AUCTIONSYSTEM.Controllers
{
    public class AuctionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAuctionService _auctionService;

        public AuctionController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IAuctionService auctionService)
        {
            _context = context;
            _userManager = userManager;
            _auctionService = auctionService;
        }

        // ------------------------
        // ALL AUCTIONS (Index)
        // ------------------------
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items
                .Where(item => item.IsActive == true && item.EndTime > DateTime.UtcNow)
                .OrderByDescending(item => item.CreatedAt) // Optional: show newest first
                .ToListAsync();

            return View(items);
        }

        // ---------------------------------------------
        // DETAILS + BID PAGE (FIXED to load Bid History)
        // ---------------------------------------------
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid item ID.");
            }

            // FIX: Use .Include() to eagerly load Bids and the Buyer for each Bid.
            var item = await _context.Items
                .Include(x => x.Seller)
                .Include(x => x.Bids) // <-- CRITICAL: Loads the collection of Bids
                    .ThenInclude(b => b.Buyer) // <-- Loads the ApplicationUser for each Bid
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null)
            {
                return NotFound($"The item with ID {id} could not be found.");
            }

            // OPTIONAL: Ensure bids are ordered by time for proper history display
            item.Bids = item.Bids.OrderByDescending(b => b.BidTime).ToList();

            return View(item);
        }

        // ------------------------
        // CREATE PAGE (GET)
        // ------------------------
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // ------------------------
        // CREATE ACTION (POST)
        // ------------------------
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Item item)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the required fields below.";
                return View(item);
            }

            try
            {
                item.CurrentBid = item.StartingPrice;
                item.SellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                item.IsActive = true;

                _context.Items.Add(item);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Auction for '{item.Name}' created successfully!";
                return RedirectToAction("Details", new { id = item.Id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while creating the auction. Details: {ex.InnerException?.Message ?? ex.Message}";
                return View(item);
            }
        }

        // ------------------------
        // PLACE BID
        // ------------------------
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceBid(int itemId, decimal bidAmount)
        {
            var item = await _context.Items.FindAsync(itemId);
            if (item == null) return NotFound();

            if (bidAmount <= item.CurrentBid)
            {
                TempData["BidError"] = $"Your bid must be higher than the current bid (${item.CurrentBid}).";
                return RedirectToAction("Details", new { id = itemId });
            }

            item.CurrentBid = bidAmount;

            _context.Bids.Add(new Bid
            {
                Amount = bidAmount,
                ItemId = itemId,
                BuyerId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                BidTime = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            TempData["BidSuccess"] = $"Bid of ${bidAmount} placed successfully!";
            return RedirectToAction("Details", new { id = itemId });
        }

        // ------------------------
        // USER DASHBOARD
        // ------------------------
        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var activeBids = await _auctionService.GetActiveBids(userId);
            return View(activeBids);
        }
    }
}