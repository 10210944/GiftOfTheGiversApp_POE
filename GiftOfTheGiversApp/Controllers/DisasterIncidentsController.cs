using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GiftOfTheGiversApp.Data;
using GiftOfTheGiversApp.Models;

namespace GiftOfTheGiversApp.Controllers
{
    public class DisasterIncidentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DisasterIncidentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DisasterIncidents
        public async Task<IActionResult> Index()
        {
            return View(await _context.DisasterIncidents.ToListAsync());
        }

        // GET: DisasterIncidents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var disasterIncident = await _context.DisasterIncidents
                .FirstOrDefaultAsync(m => m.Id == id);
            if (disasterIncident == null)
            {
                return NotFound();
            }

            return View(disasterIncident);
        }

        // GET: DisasterIncidents/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DisasterIncidents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Description,Location,Date,ReporterId")] DisasterIncident disasterIncident)
        {
            if (ModelState.IsValid)
            {
                _context.Add(disasterIncident);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(disasterIncident);
        }

        // GET: DisasterIncidents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var disasterIncident = await _context.DisasterIncidents.FindAsync(id);
            if (disasterIncident == null)
            {
                return NotFound();
            }
            return View(disasterIncident);
        }

        // POST: DisasterIncidents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,Location,Date,ReporterId")] DisasterIncident disasterIncident)
        {
            if (id != disasterIncident.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(disasterIncident);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DisasterIncidentExists(disasterIncident.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(disasterIncident);
        }

        // GET: DisasterIncidents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var disasterIncident = await _context.DisasterIncidents
                .FirstOrDefaultAsync(m => m.Id == id);
            if (disasterIncident == null)
            {
                return NotFound();
            }

            return View(disasterIncident);
        }

        // POST: DisasterIncidents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var disasterIncident = await _context.DisasterIncidents.FindAsync(id);
            if (disasterIncident != null)
            {
                _context.DisasterIncidents.Remove(disasterIncident);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DisasterIncidentExists(int id)
        {
            return _context.DisasterIncidents.Any(e => e.Id == id);
        }
    }
}
