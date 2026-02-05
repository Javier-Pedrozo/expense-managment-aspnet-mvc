using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public enum MetodoPago { CREDITO, DEBITO, EFECTIVO}
    public abstract class Pago :IComparable<Pago>
    {
        int _id;
        static int _ultimoId;
        MetodoPago _metodoDePago;
        TipoGasto _tipoDeGasto;
        Usuario _usuario;
        string _descripcion;
        decimal _montoInicial;
        decimal _montoTotal;
        public int Id { get => _id; set => _id = value; }
        public Usuario Usuario { get => _usuario; set => _usuario = value; }
        public decimal MontoTotal { get => _montoTotal; set => _montoTotal = value; }
        public MetodoPago MetodoDePago { get => _metodoDePago; set => _metodoDePago = value; }
        public decimal MontoInicial { get => _montoInicial; set => _montoInicial = value; }
        public string Descripcion { get => _descripcion; set => _descripcion = value; }
        public TipoGasto TipoDeGasto { get => _tipoDeGasto; set => _tipoDeGasto = value; }

        public Pago(MetodoPago metodoDePago, TipoGasto tipoDeGasto, Usuario usuario, string descripcion, decimal montoInicial)
        {
            _id = ++_ultimoId;
            MetodoDePago = metodoDePago;
            _tipoDeGasto = tipoDeGasto;
            Usuario = usuario;
            Descripcion = descripcion;
            MontoInicial = montoInicial;
        }
        
        public override string ToString()
        {
            return $"Id:{Id} Metodo de pago:{MetodoDePago}";
        }

        public abstract decimal BeneficioRecargo();

        public virtual decimal CalcularMontoFinal()
        {
            return MontoInicial;
        }

        public int CompareTo(Pago otro)
        {
            decimal montoA = ObtenerMontoComparable(this);
            decimal montoB = ObtenerMontoComparable(otro);

            // descendente → mayor primero
            if (montoA > montoB) return -1;
            if (montoA < montoB) return 1;
            return 0;
        }

        private decimal ObtenerMontoComparable(Pago unPago)
        {
            if (unPago is Recurrente pagoRecurrente)
            {
                return pagoRecurrente.MontoInicial; // cuota mensual
            }
                

            return unPago.MontoTotal; // Unico
        }

    }
}
