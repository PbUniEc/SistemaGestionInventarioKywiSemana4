using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Data;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Controllers
{
    public class VentaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Venta
        public async Task<IActionResult> Index()
        {
            var ventas = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Producto);

            return View(await ventas.ToListAsync());
        }

        // GET: Venta/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var ventaModel = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Producto)
                .FirstOrDefaultAsync(m => m.VentaId == id);

            if (ventaModel == null) return NotFound();

            return View(ventaModel);
        }

        // GET: Venta/Create
        public IActionResult Create()
        {
            var venta = new VentaModel
            {
                FechaVenta = DateTime.Now,
                Estado = "Pendiente"
            };

            ViewData["ClienteId"] = new SelectList(
                _context.Clientes.Select(c => new
                {
                    c.ClienteId,
                    Texto = c.Nombre + " - " + c.Telefono + " - " + c.Email
                }),
                "ClienteId",
                "Texto"
            );

            ViewData["ProductoId"] = new SelectList(
                _context.Productos
                    .Include(p => p.Categoria)
                    .Select(p => new
                    {
                        p.ProductoId,
                        Texto = p.Nombre + " - $" + p.Precio + " - Stock: " + p.Stock + " - " + (p.Categoria != null ? p.Categoria.Nombre : "")
                    }),
                "ProductoId",
                "Texto"
            );

            return View(venta);
        }

        // POST: Venta/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VentaModel ventaModel)
        {
            if (!ModelState.IsValid)
            {
                RecargarCombos(ventaModel);
                return View(ventaModel);
            }

            var producto = await _context.Productos.FindAsync(ventaModel.ProductoId);

            if (producto == null)
            {
                ModelState.AddModelError("", "Producto no encontrado.");
                RecargarCombos(ventaModel);
                return View(ventaModel);
            }

            // VALIDAR STOCK
            if (ventaModel.Cantidad <= 0 || ventaModel.Cantidad > producto.Stock)
            {
                ModelState.AddModelError("", "Cantidad no válida o supera el stock disponible.");
                RecargarCombos(ventaModel);
                return View(ventaModel);
            }

            // CALCULAR TOTAL
            ventaModel.Total = ventaModel.Cantidad * producto.Precio;

            // DESCONTAR STOCK
            producto.Stock -= ventaModel.Cantidad;

            _context.Update(producto);
            _context.Add(ventaModel);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Venta/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var ventaModel = await _context.Ventas.FindAsync(id);
            if (ventaModel == null) return NotFound();

            RecargarCombos(ventaModel);

            return View(ventaModel);
        }

        // POST: Venta/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VentaModel ventaModel)
        {
            if (id != ventaModel.VentaId) return NotFound();

            if (!ModelState.IsValid)
            {
                RecargarCombos(ventaModel);
                return View(ventaModel);
            }

            var producto = await _context.Productos.FindAsync(ventaModel.ProductoId);

            if (producto != null)
            {
                ventaModel.Total = ventaModel.Cantidad * producto.Precio;
            }

            _context.Update(ventaModel);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Venta/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var ventaModel = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Producto)
                .FirstOrDefaultAsync(m => m.VentaId == id);

            if (ventaModel == null) return NotFound();

            return View(ventaModel);
        }

        // POST: Venta/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ventaModel = await _context.Ventas.FindAsync(id);

            if (ventaModel != null)
            {
                _context.Ventas.Remove(ventaModel);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private void RecargarCombos(VentaModel ventaModel)
        {
            ViewData["ClienteId"] = new SelectList(
                _context.Clientes.Select(c => new
                {
                    c.ClienteId,
                    Texto = c.Nombre + " - " + c.Telefono + " - " + c.Email
                }),
                "ClienteId",
                "Texto",
                ventaModel.ClienteId
            );

            ViewData["ProductoId"] = new SelectList(
                _context.Productos
                    .Include(p => p.Categoria)
                    .Select(p => new
                    {
                        p.ProductoId,
                        Texto = p.Nombre + " - $" + p.Precio + " - Stock: " + p.Stock
                    }),
                "ProductoId",
                "Texto",
                ventaModel.ProductoId
            );
        }

        private bool VentaModelExists(int id)
        {
            return _context.Ventas.Any(e => e.VentaId == id);
        }
    }
}