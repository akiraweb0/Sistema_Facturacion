using exaFinal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace exaFinal.Controllers
{
    public class FacturasController : Controller
    {
        private FacturaDBEntities db = new FacturaDBEntities();

        // GET: Facturas
       public ActionResult Index()
        {
            // Cargar todas las facturas activas
            var facturas = db.sp_ListarFacturasActivas().ToList();

            // Pasar la lista de facturas a la vista
            return View(facturas);
        }

        
        // GET: Facturas/Create
        public ActionResult Create()
        {
            // Generar el número de factura automáticamente
            string nuevoNumeroFactura = (db.FacturaCabecera.Count() + 1001).ToString();

            var model = new FacturaViewModel
            {
                NumeroFactura = nuevoNumeroFactura
            };

            ViewBag.Clientes = new SelectList(db.sp_ListarClientesActivos(), "ClienteId", "Nombre");
            ViewBag.Productos = new SelectList(db.sp_ListarProductosActivos(), "ProductoId", "Nombre");

            return View(model);
        }
        //POST: Facturas/Create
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

                        // Usar el SP para registrar la factura cabecera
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

                        // Verificar si hay detalles antes de iterar
                        if (model.Detalles != null && model.Detalles.Any())
                        {
                            // Crear y guardar los FacturaDetalle
                            foreach (var detalle in model.Detalles)
                            {
                                // Usar el SP para registrar cada detalle de factura
                                db.sp_RegistrarFacturaDetalle(
                                    facturaId,
                                    detalle.ProductoId,
                                    detalle.Cantidad,
                                    detalle.Subtotal
                                );
                            }
                        }
                        else
                        {
                            // Manejar el caso en que no hay detalles
                            ModelState.AddModelError("", "No se han agregado detalles a la factura.");
                            throw new Exception("No se han agregado detalles a la factura.");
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
                    }
                }
            }
            else
            {
                
                    // Si llegamos aquí, algo falló, volvemos a cargar los datos necesarios
                    ViewBag.Clientes = new SelectList(db.sp_ListarClientesActivos(), "ClienteId", "Nombre", model.ClienteId);
                    ViewBag.Productos = new SelectList(db.sp_ListarProductosActivos(), "ProductoId", "Nombre");
                    return View(model);
                
            }
            return View(model);
        }
        // AJAX: Obtener datos del cliente
        public JsonResult ObtenerDatosCliente(int clienteId)
        {
            var cliente = db.sp_ListarClientesActivos().FirstOrDefault(c => c.ClienteId == clienteId);
            return Json(cliente, JsonRequestBehavior.AllowGet);
        }

        // AJAX: Obtener datos del producto
        public JsonResult ObtenerDatosProducto(int productoId)
        {
            var producto = db.sp_ListarProductosActivos().FirstOrDefault(p => p.ProductoId == productoId);
            return Json(producto, JsonRequestBehavior.AllowGet);
        }
    }

}
