using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GarmentProductionPlanner.Data;
using GarmentProductionPlanner.Models;
using GarmentProductionPlanner.Services;

namespace GarmentProductionPlanner.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IAiProductionEstimator _aiEstimator;

        public OrdersController(AppDbContext context, IAiProductionEstimator aiEstimator)
        {
            _context = context;
            _aiEstimator = aiEstimator;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            return View(await _context.ProductionOrders.OrderByDescending(o => o.CreatedAt).ToListAsync());
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.ProductionOrders.FirstOrDefaultAsync(m => m.Id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // GET: Orders/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderNumber,ClientName,ProductType,FabricType,Quantity,Deadline,Status")] ProductionOrder order, bool enableAi)
        {
            if (ModelState.IsValid)
            {
                if (enableAi)
                {
                    var estimation = _aiEstimator.Estimate(order.ProductType, order.FabricType, order.Quantity, order.Deadline);
                    order.EstimatedProductionDays = estimation.EstimatedDays;
                    order.RiskLevel = estimation.RiskLevel;
                    order.AiNotes = estimation.AiNotes;
                }

                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.ProductionOrders.FindAsync(id);
            if (order == null) return NotFound();
            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OrderNumber,ClientName,ProductType,FabricType,Quantity,Deadline,Status,EstimatedProductionDays,RiskLevel,AiNotes,CreatedAt")] ProductionOrder order, bool enableAi)
        {
            if (id != order.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (enableAi)
                    {
                        var estimation = _aiEstimator.Estimate(order.ProductType, order.FabricType, order.Quantity, order.Deadline);
                        order.EstimatedProductionDays = estimation.EstimatedDays;
                        order.RiskLevel = estimation.RiskLevel;
                        order.AiNotes = estimation.AiNotes;
                    }

                    order.UpdatedAt = DateTime.UtcNow;
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var order = await _context.ProductionOrders.FirstOrDefaultAsync(m => m.Id == id);
            if (order == null) return NotFound();

            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.ProductionOrders.FindAsync(id);
            if (order != null)
            {
                _context.ProductionOrders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return _context.ProductionOrders.Any(e => e.Id == id);
        }
    }
}
