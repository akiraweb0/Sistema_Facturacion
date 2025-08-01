using System.Linq;
using System.Web.Mvc;
using exaFinal;

namespace exaFinal.Controllers
{
    public class HomeController : Controller
    {
        private FacturaDBEntities db = new FacturaDBEntities();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Esta es la página de descripción de la aplicación.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Esta es la página de contacto.";
            return View();
        }

        // Nueva acción para la vista combinada de datos
      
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
