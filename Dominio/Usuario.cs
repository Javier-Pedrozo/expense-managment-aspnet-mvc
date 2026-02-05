using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public enum Rol { EMPLEADO, GERENTE}

    public class Usuario
    {
        private int numero;
        static int ultimoNumero;
        private string _nombreUsuario;
        private string _apellidoUsuario;
        private string _email;
        private string _password;
        
        private Equipo _equipo;
        private DateTime _fechaIngreso;
        private Rol _rol;

        public int Numero { get => numero; set => numero = value; }
        
        public Equipo Equipo { get => _equipo; set => _equipo = value; }
        public string NombreUsuario { get => _nombreUsuario; set => _nombreUsuario = value; }
        public string ApellidoUsuario { get => _apellidoUsuario; set => _apellidoUsuario = value; }
        
        public Rol Rol { get => _rol; set => _rol = value; }
        public string Password { get => _password; set => _password = value; }
        public string Email { get => _email; set => _email = value; }
        public DateTime FechaIngreso { get => _fechaIngreso; set => _fechaIngreso = value; }

        public Usuario(string nombreUsuario, string apellidoUsuario, string password, Equipo equipo, DateTime fechaIngreso, Rol rol)
        {
            NombreUsuario = nombreUsuario;
            ApellidoUsuario = apellidoUsuario;
            Password = password;
            Email = CrearEmail();
            Equipo = equipo;
            _fechaIngreso = fechaIngreso;
            /* Numero es una variable que se incrementa 
             * cada vez que se genera un nuevo usuario
             * y se utiliza en los casos de emails repetidos
            */
            _rol = rol;
            Numero = ++ultimoNumero;
        }

        public Usuario ()
        {

        }

        public override string ToString()
        {
            return $"Nombre completo: {NombreUsuario} {ApellidoUsuario} Email: {Email} Equipo: {Equipo.NombreEquipo} Rol: {_rol}";
        }
        public override bool Equals(object? obj)
        {
            return obj is Usuario otroUser && NombreUsuario == otroUser.NombreUsuario && ApellidoUsuario == otroUser.ApellidoUsuario;
            //No voy a permitir que se ingresen dos usuarios con el mismo nombre y apellido
        }

        public void Validar()
        {
            ValidarNombre();
            ValidarApellido();
            ValidarPassword();
        }
        private void ValidarNombre()
        {
            if (string.IsNullOrEmpty(NombreUsuario)) throw new Exception("Nombre no puede ser vacio");
        }
        private void ValidarApellido()
        {
            if (string.IsNullOrEmpty(ApellidoUsuario)) throw new Exception("Apellido no puede ser vacio");
        }
        private void ValidarPassword()
        {
            if (string.IsNullOrEmpty(Password) || Password.Length < 8) throw new Exception("La contraseña debe tener al menos 8 caracteres");
        }
        
        public string CrearEmail()
        {
            if (NombreUsuario.Length <=3 || ApellidoUsuario.Length <= 3)
            {
                Email = $"{NombreUsuario.ToLower()}{ApellidoUsuario.ToLower()}@laEmpresa.com";
            }
            else
            {
                Email = $"{NombreUsuario.Substring(0, 3).ToLower()}{ApellidoUsuario.Substring(0, 3).ToLower()}@laEmpresa.com";
            }             
            return Email;
        }

        

        
    }
}
