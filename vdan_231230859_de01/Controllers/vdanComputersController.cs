using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using vdan_231230859_de01.Models;

namespace vdan_231230859_de01.Controllers
{
    public class vdanComputersController : Controller
    {
        private readonly vdanContext _context;

        public vdanComputersController(vdanContext context)
        {
            _context = context;
        }

        // GET: vdanComputers
        public async Task<IActionResult> Index()
        {
            return View(await _context.vdanComputer.ToListAsync());
        }

        // GET: vdanComputers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vdanComputer = await _context.vdanComputer
                .FirstOrDefaultAsync(m => m.vdanComId == id);
            if (vdanComputer == null)
            {
                return NotFound();
            }

            return View(vdanComputer);
        }

        // GET: vdanComputers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: vdanComputers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("vdanComId,vdanComName,vdanComPrice,vdanComImagine,vdanComStatus")] vdanComputer vdanComputer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vdanComputer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(vdanComputer);
        }

        // GET: vdanComputers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vdanComputer = await _context.vdanComputer.FindAsync(id);
            if (vdanComputer == null)
            {
                return NotFound();
            }
            return View(vdanComputer);
        }

        // POST: vdanComputers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("vdanComId,vdanComName,vdanComPrice,vdanComImagine,vdanComStatus")] vdanComputer vdanComputer)
        {
            if (id != vdanComputer.vdanComId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vdanComputer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!vdanComputerExists(vdanComputer.vdanComId))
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
            return View(vdanComputer);
        }

        // GET: vdanComputers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vdanComputer = await _context.vdanComputer
                .FirstOrDefaultAsync(m => m.vdanComId == id);
            if (vdanComputer == null)
            {
                return NotFound();
            }

            return View(vdanComputer);
        }

        // POST: vdanComputers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var vdanComputer = await _context.vdanComputer.FindAsync(id);
            if (vdanComputer != null)
            {
                _context.vdanComputer.Remove(vdanComputer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool vdanComputerExists(int id)
        {
            return _context.vdanComputer.Any(e => e.vdanComId == id);
        }
    }
}
