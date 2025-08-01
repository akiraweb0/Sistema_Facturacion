using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using exaFinal;

namespace exaFinal.Controllers
{
    public class ProductosController : Controller
    {
        private FacturaDBEntities db = new FacturaDBEntities();

        // GET: Productos
        public ActionResult Index()
        {
            var productosActivos = db.sp_ListarProductosActivos().ToList();

            // Transformar los resultados en una lista de Productos
            var productos = productosActivos.Select(p => new Productos
            {
                ProductoId = p.ProductoId,
                Nombre = p.Nombre,
                Precio = p.Precio,
                Stock = p.Stock,
                Estado = true // Se asume que sp_ListarProductosActivos solo devuelve productos activos
            }).ToList();

            return View(productos);
        }

        // GET: Productos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var producto = db.sp_BuscarProductoPorId(id).FirstOrDefault();
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // GET: Productos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Precio,Stock")] Productos producto)
        {
            if (ModelState.IsValid)
            {
                db.sp_RegistrarProducto(producto.Nombre, producto.Precio, producto.Stock);
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        // GET: Productos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var producto = db.sp_BuscarProductoPorId(id).FirstOrDefault();
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductoId,Nombre,Precio,Stock")] Productos producto)
        {
            if (ModelState.IsValid)
            {
                db.sp_EditarProducto(producto.ProductoId, producto.Nombre, producto.Precio, producto.Stock);
                return RedirectToAction("Index");
            }
            return View(producto);
        }

        // GET: Productos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var producto = db.sp_BuscarProductoPorId(id).FirstOrDefault();
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            db.sp_EliminarProducto(id);
            return RedirectToAction("Index");
        }

        // GET: Productos/Enable/5
        public ActionResult Enable(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var producto = db.sp_BuscarProductoPorId(id).FirstOrDefault();
            if (producto == null)
            {
                return HttpNotFound();
            }
            return View(producto);
        }

        // POST: Productos/Enable/5
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public ActionResult EnableConfirmed(int id)
        {
            db.sp_HabilitarProducto(id);
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}