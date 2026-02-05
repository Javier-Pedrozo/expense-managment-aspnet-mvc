using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class TipoGasto
    {
        string _nombre;
        string _descripcion;

        public string Nombre { get => _nombre; set => _nombre = value; }
        public string Descripcion { get => _descripcion; set => _descripcion = value; }

        public TipoGasto(string nombre, string descripcion)
        {
            _nombre = nombre;
            _descripcion = descripcion;
        }

        public void Validar()
        {
            ValidarNombre();
            ValidarDescripcion();
        }
        private void ValidarNombre()
        {
            if (string.IsNullOrEmpty(_nombre)) throw new Exception("Nombre de TipoGasto no puede ser vacio");
        }
        private void ValidarDescripcion()
        {
            if (string.IsNullOrEmpty(_descripcion)) throw new Exception("Descripcion de TipoGasto no puede ser vacio");
        }
    }
}
