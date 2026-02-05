using Dominio;
using System.Linq;

namespace Consola
{
    internal class Program
    {
        static Sistema miSistema;
        static void Main(string[] args)
        {
            miSistema = Sistema.Instancia;


            

            List<Usuario> usuarios = miSistema.ListarTodosLosUsuarios();
            foreach (Usuario user in usuarios)
            {
                Console.WriteLine(user);
            }

            int opcion = 0;
            // menu
            string[] opc = { "Listar todos los usuarios", "Listar pagos del usuario", "Alta usuario", "Listar usuarios de un equipo"};
            
            do
            {
                Menu(opc);
                opcion = Utils.PedirNumero("Opcion");
                switch (opcion)
                {
                    case 1:
                        ListarTodosLosUsuarios();
                        break;
                    case 2:
                        ListarPagosDelUsuario();
                        break;
                    case 3:
                        //AltaUsuario();
                        break;
                    case 4:
                        ListarUsuariosDelEquipo();                        
                        break;
                    case 5:
                        
                        break;
                    case 6:
                        break;
                    case 7:
                        break;
                    case 8:
                        break;
                }
                if (opcion != 0)
                {
                    Console.Write("Cualquier tecla para seguir...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        static public void Menu(string[] opciones)
        {
            Console.Clear();
            int numero = 1;
            Console.WriteLine("Ingresa una de las siguientes opciones (0 para finalizar)");
            foreach (string opcion in opciones)
            {
                Console.WriteLine(numero + " - " + opcion);
                numero++;
            }
        }
        ///////////////////////////OPCION 1
        static void ListarTodosLosUsuarios()
        {
            Console.WriteLine("Listado de usuarios");
            Console.WriteLine();

            try
            {
                List<Usuario> todosUsuarios = miSistema.ListarTodosLosUsuarios();
                if (todosUsuarios.Count == 0) throw new Exception("No hay usuarios registrados en el sistema");

                foreach(Usuario unUsuario in todosUsuarios)
                {
                    Console.WriteLine(unUsuario);
                }
            }
            catch (Exception ex)
            {
                Utils.MensajeError(ex.Message);
            }
        }

        ///////////////////////////OPCION 2
        
        static void ListarPagosDelUsuario()
        {
            bool existe = false;
            string email = "";
            do
            {
                email = Utils.PedirLetras("Ingrese un correo");

                existe = miSistema.VerificarExistenciaEmail(email);   //verifico que el email ingresado pertenezca a un usuario
                if (!existe) Utils.MensajeError("El usuario no existe");
            }
            while (!existe);

            List<Pago> pagosUsuario = miSistema.ListarPagosDelUsuario(email);
            if (pagosUsuario.Count == 0)
            {
                Console.WriteLine("El usuario no realizo pagos");
            }
            else
            {
                foreach (Pago unPago in pagosUsuario) Console.WriteLine(unPago);
            }

        }


        ///////////////////////////OPCION 3
 /*       static void AltaUsuario()
        {
            Console.WriteLine("Crear usuario");
            Console.WriteLine();

            string nombre = Utils.PedirLetras("Nombre");
            string apellido = Utils.PedirLetras("Apellido");
            string password = Utils.PedirPassword("Contraseña");
            Equipo equipo = ElegirEquipo();
            DateTime fechaIngreso = Utils.PedirFecha("Fecha de ingreso");
            miSistema.AgregarUsuario(nombre, apellido, password, equipo, fechaIngreso, rol);
            Console.WriteLine("Usuario creado con exito");

            try
            {
                if (string.IsNullOrEmpty(nombre)) throw new Exception("Nombre no puede ser vacio");
                if (string.IsNullOrEmpty(apellido)) throw new Exception("Apellido no puede ser vacio");
                if (string.IsNullOrEmpty(password)) throw new Exception("Contraseña no puede ser vacio");
            }
            catch(Exception ex)
            {
                Utils.MensajeError(ex.Message);
            }

        }
 */
        static Equipo ElegirEquipo()
        {
            Equipo equipoElegido = null;
            List<Equipo> todosEquipos = miSistema.ListarTodosLosEquipos();

            foreach (Equipo unEquipo in todosEquipos)
            {
                Console.WriteLine(unEquipo);
            }
            do
            {
                int opcion = Utils.PedirNumero("Ingrese una opcion");

                equipoElegido = miSistema.BuscarEquipo(opcion);
            }
            while (equipoElegido == null);
            return equipoElegido;
        }

        ///////////////////////////OPCION 4
        static void ListarUsuariosDelEquipo()
        {
            
            Equipo esteEquipo = ElegirEquipo();
            List<Usuario> pertenecen = miSistema.BuscarUsuario(esteEquipo);
            foreach(Usuario user in pertenecen)
            {
                Console.WriteLine(user);
            }

        }

    }
}
