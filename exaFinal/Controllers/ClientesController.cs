using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using exaFinal;

namespace exaFinal.Controllers
{
    public class ClientesController : Controller
    {
        private FacturaDBEntities db = new FacturaDBEntities();

        // GET: Clientes
        public ActionResult Index()
        {
            var clientesActivos = db.sp_ListarClientesActivos().ToList();

            // Transformar los resultados en una lista de Clientes
            var clientes = clientesActivos.Select(c => new Clientes
            {
                ClienteId = c.ClienteId,
                Nombre = c.Nombre,
                Direccion = c.Direccion,
                Telefono = c.Telefono,
                Estado = true // Se asume que sp_ListarClientesActivos solo devuelve clientes activos
            }).ToList();

            return View(clientes);
        }

        // GET: Clientes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var clienteDetalle = db.sp_ListarTodosClientes().FirstOrDefault(c => c.ClienteId == id);
            if (clienteDetalle == null)
            {
                return HttpNotFound();
            }

            var cliente = new Clientes
            {
                ClienteId = clienteDetalle.ClienteId,
                Nombre = clienteDetalle.Nombre,
                Direccion = clienteDetalle.Direccion,
                Telefono = clienteDetalle.Telefono,
                Estado = clienteDetalle.Estado
            };

            return View(cliente);
        }

        // GET: Clientes/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Nombre,Direccion,Telefono")] Clientes cliente)
        {
            if (ModelState.IsValid)
            {
                db.sp_RegistrarCliente(cliente.Nombre, cliente.Direccion, cliente.Telefono);
                return RedirectToAction("Index");
            }

            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var clienteEditar = db.sp_ListarTodosClientes().FirstOrDefault(c => c.ClienteId == id);
            if (clienteEditar == null)
            {
                return HttpNotFound();
            }

            var cliente = new Clientes
            {
                ClienteId = clienteEditar.ClienteId,
                Nombre = clienteEditar.Nombre,
                Direccion = clienteEditar.Direccion,
                Telefono = clienteEditar.Telefono,
                Estado = clienteEditar.Estado
            };

            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ClienteId,Nombre,Direccion,Telefono")] Clientes cliente)
        {
            if (ModelState.IsValid)
            {
                db.sp_EditarCliente(cliente.ClienteId, cliente.Nombre, cliente.Direccion, cliente.Telefono);
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var clienteEliminar = db.sp_ListarTodosClientes().FirstOrDefault(c => c.ClienteId == id);
            if (clienteEliminar == null)
            {
                return HttpNotFound();
            }

            var cliente = new Clientes
            {
                ClienteId = clienteEliminar.ClienteId,
                Nombre = clienteEliminar.Nombre,
                Direccion = clienteEliminar.Direccion,
                Telefono = clienteEliminar.Telefono,
                Estado = clienteEliminar.Estado
            };

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            db.sp_EliminarCliente(id);
            return RedirectToAction("Index");
        }

        // POST: Clientes/Habilitar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Habilitar(int id)
        {
            db.sp_HabilitarCliente(id);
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