using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Equipo
    {
        private int _id;
        private static int _ultimoId;
        private string _nombreEquipo;
        public int Id { get => _id; set => _id = value; }
        public string NombreEquipo { get => _nombreEquipo; set => _nombreEquipo = value; }

        public Equipo(string nombreEquipo)
        {
            Id = ++_ultimoId;
            _nombreEquipo = nombreEquipo;
        }

        public override string ToString()
        {
            return $"Id:{Id} Nombre:{_nombreEquipo} ";
        }
        public override bool Equals(object? obj)
        {
            return obj is Equipo otroEquipo && Id == otroEquipo.Id;

        }

        public void Validar()
        {
            ValidarNombre();
        }
        private void ValidarNombre()
        {
            if (string.IsNullOrEmpty(_nombreEquipo)) throw new Exception("Nombre no puede ser vacio");
        }
    }
}
