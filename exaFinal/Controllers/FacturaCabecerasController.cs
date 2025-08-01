using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using exaFinal;

namespace exaFinal.Controllers
{
    public class FacturaCabecerasController : Controller
    {
        private FacturaDBEntities db = new FacturaDBEntities();

        // GET: FacturaCabeceras
        public ActionResult Index()
        {
            var facturasActivas = db.sp_ListarFacturasActivas().ToList();

            // Transformar los resultados en una lista de FacturaCabecera
            var facturaCabeceras = facturasActivas.Select(f => new FacturaCabecera
            {
                FacturaId = f.FacturaId,
                NumeroFactura = f.NumeroFactura,
                ClienteId = f.ClienteId,
                Fecha = f.Fecha,
                Total = f.Total,
                IGV = f.IGV,
                Neto = f.Neto,
                Estado = true // Se asume que sp_ListarFacturasActivas solo devuelve facturas activas
            }).ToList();

            return View(facturaCabeceras);
        }

        // GET: FacturaCabeceras/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var facturaCabecera = db.sp_ListarTodasFacturas().FirstOrDefault(f => f.FacturaId == id);
            if (facturaCabecera == null)
            {
                return HttpNotFound();
            }
            return View(facturaCabecera);
        }

        // GET: FacturaCabeceras/Create
        public ActionResult Create()
        {
            ViewBag.ClienteId = new SelectList(db.sp_ListarClientesActivos(), "ClienteId", "Nombre");
            return View();
        }

        // POST: FacturaCabeceras/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "NumeroFactura,ClienteId,Fecha,Total,IGV,Neto")] FacturaCabecera facturaCabecera)
        {
            if (ModelState.IsValid)
            {
                db.sp_RegistrarFacturaCabecera(
                    facturaCabecera.NumeroFactura,
                    facturaCabecera.ClienteId,
                    facturaCabecera.Total,
                    facturaCabecera.IGV,
                    facturaCabecera.Neto,
                    facturaCabecera.Fecha
                );
                return RedirectToAction("Index");
            }

            ViewBag.ClienteId = new SelectList(db.sp_ListarClientesActivos(), "ClienteId", "Nombre", facturaCabecera.ClienteId);
            return View(facturaCabecera);
        }

        // GET: FacturaCabeceras/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var facturaCabecera = db.sp_ListarTodasFacturas().FirstOrDefault(f => f.FacturaId == id);
            if (facturaCabecera == null)
            {
                return HttpNotFound();
            }
            ViewBag.ClienteId = new SelectList(db.sp_ListarClientesActivos(), "ClienteId", "Nombre", facturaCabecera.ClienteId);
            return View(facturaCabecera);
        }

        // POST: FacturaCabeceras/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "FacturaId,NumeroFactura,ClienteId,Fecha,Total,IGV,Neto")] FacturaCabecera facturaCabecera)
        {
            if (ModelState.IsValid)
            {
                db.sp_EditarFacturaCabecera(
                    facturaCabecera.FacturaId,
                    facturaCabecera.NumeroFactura,
                    facturaCabecera.ClienteId,
                    facturaCabecera.Total,
                    facturaCabecera.IGV,
                    facturaCabecera.Neto,
                    facturaCabecera.Fecha
                );
                return RedirectToAction("Index");
            }
            ViewBag.ClienteId = new SelectList(db.sp_ListarClientesActivos(), "ClienteId", "Nombre", facturaCabecera.ClienteId);
            return View(facturaCabecera);
        }

        // GET: FacturaCabeceras/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var facturaCabecera = db.sp_ListarTodasFacturas().FirstOrDefault(f => f.FacturaId == id);
            if (facturaCabecera == null)
            {
                return HttpNotFound();
            }
            return View(facturaCabecera);
        }

        // POST: FacturaCabeceras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            db.sp_EliminarFactura(id);
            return RedirectToAction("Index");
        }

        // GET: FacturaCabeceras/Enable/5
        public ActionResult Enable(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var facturaCabecera = db.sp_ListarTodasFacturas().FirstOrDefault(f => f.FacturaId == id);
            if (facturaCabecera == null)
            {
                return HttpNotFound();
            }
            return View(facturaCabecera);
        }

        // POST: FacturaCabeceras/Enable/5
        [HttpPost, ActionName("Enable")]
        [ValidateAntiForgeryToken]
        public ActionResult EnableConfirmed(int id)
        {
            db.sp_HabilitarFactura(id);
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