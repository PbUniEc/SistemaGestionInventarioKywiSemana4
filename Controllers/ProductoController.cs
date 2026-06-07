using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionInventario.Data;
using SistemaGestionInventario.Models;

namespace SistemaGestionInventario.Controllers
{
    public class ProductoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Producto
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor);

            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Producto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productoModel = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(m => m.ProductoId == id);

            if (productoModel == null)
            {
                return NotFound();
            }

            return View(productoModel);
        }

        // GET: Producto/Create
        public IActionResult Create()
        {
            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre");

            // 🔥 CAMBIO AQUÍ: mostrar Nombre + Empresa
            ViewData["ProveedorId"] = new SelectList(
                _context.Proveedores
                    .Select(p => new
                    {
                        p.ProveedorId,
                        NombreEmpresa = p.Nombre + " - " + p.Empresa
                    }),
                "ProveedorId",
                "NombreEmpresa"
            );

            return View();
        }

        // POST: Producto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductoId,Nombre,Precio,Stock,Codigo,CategoriaId,ProveedorId")] ProductoModel productoModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(productoModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", productoModel.CategoriaId);

            ViewData["ProveedorId"] = new SelectList(
                _context.Proveedores
                    .Select(p => new
                    {
                        p.ProveedorId,
                        NombreEmpresa = p.Nombre + " - " + p.Empresa
                    }),
                "ProveedorId",
                "NombreEmpresa",
                productoModel.ProveedorId
            );

            return View(productoModel);
        }

        // GET: Producto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productoModel = await _context.Productos.FindAsync(id);

            if (productoModel == null)
            {
                return NotFound();
            }

            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", productoModel.CategoriaId);

            // 🔥 CAMBIO AQUÍ
            ViewData["ProveedorId"] = new SelectList(
                _context.Proveedores
                    .Select(p => new
                    {
                        p.ProveedorId,
                        NombreEmpresa = p.Nombre + " - " + p.Empresa
                    }),
                "ProveedorId",
                "NombreEmpresa",
                productoModel.ProveedorId
            );

            return View(productoModel);
        }

        // POST: Producto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductoId,Nombre,Precio,Stock,Codigo,CategoriaId,ProveedorId")] ProductoModel productoModel)
        {
            if (id != productoModel.ProductoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(productoModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoModelExists(productoModel.ProductoId))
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

            ViewData["CategoriaId"] = new SelectList(_context.Categorias, "CategoriaId", "Nombre", productoModel.CategoriaId);

            ViewData["ProveedorId"] = new SelectList(
                _context.Proveedores
                    .Select(p => new
                    {
                        p.ProveedorId,
                        NombreEmpresa = p.Nombre + " - " + p.Empresa
                    }),
                "ProveedorId",
                "NombreEmpresa",
                productoModel.ProveedorId
            );

            return View(productoModel);
        }

        // GET: Producto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productoModel = await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .FirstOrDefaultAsync(m => m.ProductoId == id);

            if (productoModel == null)
            {
                return NotFound();
            }

            return View(productoModel);
        }

        // POST: Producto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productoModel = await _context.Productos.FindAsync(id);

            if (productoModel != null)
            {
                _context.Productos.Remove(productoModel);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool ProductoModelExists(int id)
        {
            return _context.Productos.Any(e => e.ProductoId == id);
        }
    }
}