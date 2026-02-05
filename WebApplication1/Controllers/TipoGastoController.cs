using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class TipoGastoController : Controller
    {
        Sistema unS = Sistema.Instancia;

        public IActionResult CargarTipoGasto()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }
            if (HttpContext.Session.GetString("rol") != Rol.GERENTE.ToString())
            {
                return Redirect("/Usuario/Inicio");
            }

            return View();
        }

        [HttpPost]
        public IActionResult CargarTipoGasto(string nombre, string descripcion)
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }
            if (HttpContext.Session.GetString("rol") != Rol.GERENTE.ToString())
            {
                return Redirect("/Usuario/Inicio");
            }

            unS.AgregarTipoGasto(nombre, descripcion);
            return RedirectToAction("ListarTipoGasto");
        }

        public IActionResult ListarTipoGasto()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }
            if (HttpContext.Session.GetString("rol") != Rol.GERENTE.ToString())
            {
                return Redirect("/Usuario/Inicio");
            }
            ViewBag.TiposGasto = unS.ListarTipoGasto();
            return View();
        }

        [HttpPost]
        public IActionResult ListarTipoGasto(int indice)
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }
            if (HttpContext.Session.GetString("rol") != Rol.GERENTE.ToString())
            {
                return Redirect("/Usuario/Inicio");
            }
            try
            {
                unS.EliminarTipoGasto(indice);
                return RedirectToAction("ListarTipoGasto");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.TiposGasto = unS.ListarTipoGasto();
                return View();
            }
        }
    }
}

