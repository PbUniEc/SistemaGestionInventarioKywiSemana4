using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Data;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Controllers
{
    public class ProveedorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProveedorController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Proveedor
        public async Task<IActionResult> Index()
        {
            return View(await _context.Proveedores.ToListAsync());
        }

        // GET: Proveedor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedorModel = await _context.Proveedores
                .FirstOrDefaultAsync(m => m.ProveedorId == id);

            if (proveedorModel == null)
            {
                return NotFound();
            }

            return View(proveedorModel);
        }

        // GET: Proveedor/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Proveedor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProveedorId,Nombre,Empresa,Telefono,Email")] ProveedorModel proveedorModel)
        {
            if (!ModelState.IsValid)
            {
                return View(proveedorModel);
            }

            _context.Add(proveedorModel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Proveedor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedorModel = await _context.Proveedores.FindAsync(id);

            if (proveedorModel == null)
            {
                return NotFound();
            }

            return View(proveedorModel);
        }

        // POST: Proveedor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProveedorId,Nombre,Empresa,Telefono,Email")] ProveedorModel proveedorModel)
        {
            if (id != proveedorModel.ProveedorId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(proveedorModel);
            }

            try
            {
                _context.Update(proveedorModel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProveedorModelExists(proveedorModel.ProveedorId))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Proveedor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var proveedorModel = await _context.Proveedores
                .FirstOrDefaultAsync(m => m.ProveedorId == id);

            if (proveedorModel == null)
            {
                return NotFound();
            }

            return View(proveedorModel);
        }

        // POST: Proveedor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var proveedorModel = await _context.Proveedores.FindAsync(id);

            if (proveedorModel != null)
            {
                _context.Proveedores.Remove(proveedorModel);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProveedorModelExists(int id)
        {
            return _context.Proveedores.Any(e => e.ProveedorId == id);
        }
    }
}