using Dominio;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class UsuarioController : Controller
    {
        Sistema unS = Sistema.Instancia;
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]

        public IActionResult login(string correo, string password)
        {
            Usuario? unUsuario = unS.VerificarUsuario(correo, password);
            if (unUsuario == null)
            {
                ViewBag.Error = "Credenciales incorrectas";
                return View();
            }
            else
            {
                HttpContext.Session.SetString("usuario", unUsuario.Email);
                HttpContext.Session.SetString("rol", unUsuario.Rol.ToString()); //VER EL TOSTRING
                TempData["Info"] = $"Usuario {unUsuario.Email} logueado correctar";
                return RedirectToAction("Inicio");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Info"] = "Sesion cerrada correctamente";
            return RedirectToAction("Inicio");
        }

        public IActionResult Inicio()
        {
            return View();
        }


        public IActionResult VerPerfil()
        {
            if(HttpContext.Session.GetString("usuario") == null)
            {
                return RedirectToAction("Login");
            }


            string email = HttpContext.Session.GetString("usuario");
            Usuario user = unS.BuscarUsuarioPorEmail(email);
            ViewBag.Usuario = user;
            ViewBag.TotalGastado = unS.CalcularTotalGastadoEsteMes(user);
            
            if(user.Rol == Rol.GERENTE)
            {
                List<Usuario> miembrosEquipo = unS.BuscarUsuario(user.Equipo);
                List<Usuario> miembrosOrdenados = miembrosEquipo.OrderBy(u => u.Email).ToList();
                ViewBag.MiembrosEquipo = miembrosOrdenados;
            }
            
            return View();
        }

       
    }
}
