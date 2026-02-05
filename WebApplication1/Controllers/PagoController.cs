using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class PagoController : Controller
    {
        Sistema unS = Sistema.Instancia;

        public IActionResult VerPagosCargados()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }


            string email = HttpContext.Session.GetString("usuario");
            Usuario user = unS.BuscarUsuarioPorEmail(email);
            ViewBag.VerPagos = unS.ListarPagosDelUsuario(user);
            return View();
        }

        public IActionResult VerListadoPagos()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }
            if (HttpContext.Session.GetString("rol") != Rol.GERENTE.ToString())
            {
                return Redirect("/Usuario/Inicio");
            }

            DateTime hoy = DateTime.Now;
            ViewBag.Mes = hoy.Month;
            ViewBag.Anio = hoy.Year;
            return View();
        }

        [HttpPost]
        public IActionResult VerListadoPagos(int mes, int anio)
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }
            if (HttpContext.Session.GetString("rol") != Rol.GERENTE.ToString())
            {
                return Redirect("/Usuario/Inicio");
            }

            string email = HttpContext.Session.GetString("usuario");
            Usuario gerente = unS.BuscarUsuarioPorEmail(email);
            Equipo equipo = gerente.Equipo;
            
            List<Pago> pagos = unS.ListarPagosDelEquipoPorMes(equipo, mes, anio);
            
            ViewBag.Pagos = pagos;
            ViewBag.Mes = mes;
            ViewBag.Anio = anio;
            return View();
        }

        public IActionResult CargarPago()
        {
            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }


            ViewBag.TiposGasto = unS.ListarTipoGasto();
            return View();
        }

        [HttpPost]
        public IActionResult CargarPago(string tipoPago, int tipoGastoId, string metodoPago, string descripcion, decimal montoInicial, DateTime? fechaCompra, int? nroRecibo, DateTime? fechaDesde, DateTime? fechaHasta)
        {

            if (HttpContext.Session.GetString("usuario") == null)
            {
                return Redirect("/Usuario/Login");
            }

            string email = HttpContext.Session.GetString("usuario");
            Usuario user = unS.BuscarUsuarioPorEmail(email);
            
            List<TipoGasto> tiposGasto = unS.ListarTipoGasto();
            TipoGasto tipoGasto = tiposGasto[tipoGastoId];

            MetodoPago metodo = (MetodoPago)Enum.Parse(typeof(MetodoPago), metodoPago);

            if (tipoPago == "Unico")
            {
                unS.AgregarPagoUnico(metodo, tipoGasto, user, descripcion, fechaCompra.Value, nroRecibo.Value, montoInicial);
            }
            else if (tipoPago == "Recurrente")
            {
                unS.AgregarPagoRecurrente(metodo, tipoGasto, user, descripcion, fechaDesde.Value, fechaHasta, montoInicial);
            }

            return RedirectToAction("VerPagosCargados");
        }
    }
}

