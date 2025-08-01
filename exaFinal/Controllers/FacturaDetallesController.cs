using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using exaFinal;
using exaFinal.Models;

namespace exaFinal.Controllers
{
    public class FacturaDetallesController : Controller
    {
        private FacturaDBEntities db = new FacturaDBEntities();

        // GET: FacturaDetalles
        // Muestra los detalles de una factura específica
        public ActionResult Index(int? facturaId)
        {
            if (facturaId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Usar el SP para listar los detalles de una factura
            var detallesResult = db.sp_ListarFacturaDetalle(facturaId).ToList();

            // Transformar los resultados en una lista de FacturaDetalle
            var detalles = detallesResult.Select(d => new FacturaDetalle
            {
                DetalleId = d.DetalleId,
                FacturaId = d.FacturaId,
                ProductoId = d.ProductoId,
                Cantidad = d.Cantidad,
                Subtotal = d.Subtotal,
                Estado = true // Asumimos que sp_ListarFacturaDetalle solo devuelve detalles activos
            }).ToList();

            return View(detalles);
        }

        // GET: FacturaDetalles/Create
        public ActionResult Create(int? facturaId)
        {
            if (facturaId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            ViewBag.FacturaId = facturaId;

            // Pasar lista de productos activos para el dropdown
            ViewBag.Productos = new SelectList(db.sp_ListarProductosActivos(), "ProductoId", "Nombre");
            return View();
        }

        // POST: FacturaDetalles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FacturaViewModel model)
        {
            if (ModelState.IsValid)
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Crear y guardar la FacturaCabecera
                        var facturaCabecera = new FacturaCabecera
                        {
                            NumeroFactura = model.NumeroFactura,
                            ClienteId = model.ClienteId,
                            Fecha = DateTime.Now,
                            Total = model.Total,
                            IGV = model.IGV,
                            Neto = model.Neto,
                            Estado = true
                        };

                        // Registrar la cabecera
                        db.sp_RegistrarFacturaCabecera(
                            facturaCabecera.NumeroFactura,
                            facturaCabecera.ClienteId,
                            facturaCabecera.Total,
                            facturaCabecera.IGV,
                            facturaCabecera.Neto,
                            facturaCabecera.Fecha
                        );

                        // Obtener el ID de la factura recién creada
                        var facturaId = db.FacturaCabecera
                            .OrderByDescending(f => f.FacturaId)
                            .Select(f => f.FacturaId)
                            .FirstOrDefault();

                        // Verificar detalles
                        if (model.Detalles == null || !model.Detalles.Any())
                        {
                            throw new Exception("No se han agregado detalles a la factura.");
                        }

                        // Registrar cada detalle
                        foreach (var detalle in model.Detalles)
                        {
                            db.sp_RegistrarFacturaDetalle(
                                facturaId,
                                detalle.ProductoId,
                                detalle.Cantidad,
                                detalle.Subtotal
                            );
                        }

                        transaction.Commit();
                        TempData["SuccessMessage"] = "La factura se ha grabado correctamente.";
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", "Error al guardar la factura: " + ex.Message);
                        TempData["ErrorMessage"] = "No se pudo grabar la factura. Por favor, intente nuevamente.";
                        return View(model);
                    }
                }
            }

            // Si falló la validación del modelo
            ViewBag.Clientes = new SelectList(db.sp_ListarClientesActivos(), "ClienteId", "Nombre", model.ClienteId);
            ViewBag.Productos = new SelectList(db.sp_ListarProductosActivos(), "ProductoId", "Nombre");
            return View(model);
        }


        // GET: FacturaDetalles/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Buscar el detalle usando el SP sp_BuscarFacturaDetallePorId
            var detalleResult = db.sp_BuscarFacturaDetallePorId(id).FirstOrDefault();
            if (detalleResult == null)
            {
                return HttpNotFound("El detalle no existe.");
            }

            var detalle = new FacturaDetalle
            {
                DetalleId = detalleResult.DetalleId,
                FacturaId = detalleResult.FacturaId,
                ProductoId = detalleResult.ProductoId,
                Cantidad = detalleResult.Cantidad,
                Subtotal = detalleResult.Subtotal
            };

            ViewBag.Productos = new SelectList(db.sp_ListarProductosActivos(), "ProductoId", "Nombre", detalle.ProductoId);
            return View(detalle);
        }

        // POST: FacturaDetalles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DetalleId,FacturaId,ProductoId,Cantidad")] FacturaDetalle detalle)
        {
            if (ModelState.IsValid)
            {
                // Buscar el producto por ID usando el SP
                var producto = db.sp_BuscarProductoPorId(detalle.ProductoId).FirstOrDefault();
                if (producto == null)
                {
                    return HttpNotFound("El producto seleccionado no existe.");
                }

                // Calcular el nuevo subtotal (precio * cantidad)
                decimal nuevoSubtotal = producto.Precio * detalle.Cantidad;

                // Llamar al procedimiento almacenado sp_EditarFacturaDetalle
                db.sp_EditarFacturaDetalle(detalle.DetalleId, detalle.Cantidad, nuevoSubtotal);
                return RedirectToAction("Index", new { facturaId = detalle.FacturaId });
            }

            ViewBag.Productos = new SelectList(db.sp_ListarProductosActivos(), "ProductoId", "Nombre", detalle.ProductoId);
            return View(detalle);
        }

        // POST: FacturaDetalles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Buscar el detalle usando el SP sp_BuscarFacturaDetallePorId
            var detalle = db.sp_BuscarFacturaDetallePorId(id).FirstOrDefault();
            if (detalle != null)
            {
                // Llamar al procedimiento almacenado sp_EliminarFacturaDetalle
                db.sp_EliminarFacturaDetalle(id);
                return RedirectToAction("Index", new { facturaId = detalle.FacturaId });
            }

            return HttpNotFound("El detalle no existe.");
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