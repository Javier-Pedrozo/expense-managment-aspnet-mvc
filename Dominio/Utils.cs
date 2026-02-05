using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dominio
{
    public class Utils
    {

        static public int CuotasRestantes(DateTime fechaHoy, DateTime? fechaFin)
        {
            if (fechaFin == null)
            {
                return 0;
            }
            else
            {
                fechaHoy = DateTime.Now;
                int cuotasRestantes = (fechaFin.Value.Year - fechaHoy.Year) * 12 + (fechaFin.Value.Month - fechaHoy.Month);
                return cuotasRestantes;
            }            
        }

        static public void Titulo(string titulo)
        {
            Console.Write($"{titulo}: ");
        }


        static public DateTime PedirFecha(string mensaje = "Ingrese fecha.")
        {
            DateTime fechaADevolver;
            bool exito;
            do
            {
                Titulo(mensaje);
                exito = DateTime.TryParse(Console.ReadLine(), out fechaADevolver);
                if (!exito)
                {
                    MensajeError("Debe escribir una fecha correcta.");
                }
            } while (!exito);

            return fechaADevolver;
        }


        static public int PedirNumero(string mensaje = "Ingrese número.")
        {
            int numero;
            bool exito;
            do
            {
                Titulo(mensaje);
                exito = int.TryParse(Console.ReadLine(), out numero);
                if (!exito)
                {
                    MensajeError("Debe escribir una opcion valida.");
                }
            } while (!exito);

            return numero;
        }

        static public decimal PedirImporte(string mensaje = "Ingrese importe.")
        {
            decimal importe;
            bool exito;
            do
            {
                Titulo(mensaje);
                exito = decimal.TryParse(Console.ReadLine(), out importe);
                if (!exito)
                {
                    MensajeError("Debe escribir solo numeros.");
                }
            } while (!exito);

            return importe;
        }

        static public string PedirLetras(string mensaje = "Ingrese el nombre.")
        {
            string texto;
            bool exito;
            do
            {
                Titulo(mensaje);
                texto = Console.ReadLine();
                exito = string.IsNullOrEmpty(texto);
                if (exito)
                {
                    MensajeError("Este campo no puede ser vacio");
                }
            } while (exito);

            return texto;
        }

        static public string PedirPassword(string mensaje = "Ingrese el nombre.")
        {
            string password = null;
            bool exito = false;
            do
            {
                password = PedirLetras(mensaje);
                if(password.Length < 8)
                {
                    MensajeError("La contraseña debe tener al menos 8 caracteres");
                }
                else
                {
                    exito = true;
                }
            }

            while(!exito);
            return password;
        }


        static public void MensajeError(string mensaje)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"---Error----> {mensaje}");
            Console.BackgroundColor = ConsoleColor.Black;
        }
    }
}

