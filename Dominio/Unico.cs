using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Unico : Pago
    {
        DateTime _fechaCompra;
        int _nroRecibo;

        public DateTime FechaCompra { get => _fechaCompra; set => _fechaCompra = value; }
        public int NroRecibo { get => _nroRecibo; set => _nroRecibo = value; }

        public Unico(MetodoPago metodoDePago, TipoGasto tipoDeGasto, Usuario usuario, string descripcion, DateTime fechaCompra, int nroRecibo, decimal montoInicial):base(metodoDePago, tipoDeGasto, usuario, descripcion, montoInicial)
        {
            FechaCompra = fechaCompra;
            NroRecibo = nroRecibo;
            MontoTotal = CalcularMontoFinal();
        }

        public override string ToString()
        {
            return $"{base.ToString()} Monto total:{MontoTotal}";
        }

        public override decimal BeneficioRecargo()
        {
            if(MetodoDePago == MetodoPago.EFECTIVO)
            {
                return 0.2m;
            }
            else
            {
                return 0.1m;
            }            
        }

        public override decimal CalcularMontoFinal()
        {
            return base.CalcularMontoFinal()*(1.0m - BeneficioRecargo());
        }

    }
}
