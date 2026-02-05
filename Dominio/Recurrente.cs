using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Recurrente : Pago
    {
        DateTime _fechaDesde;
        DateTime? _fechaHasta; //le agrego ? para poder poner un null en los casos de recurrentes sin fin

        public DateTime FechaDesde { get => _fechaDesde; set => _fechaDesde = value; }
        public DateTime? FechaHasta { get => _fechaHasta; set => _fechaHasta = value; }

        public Recurrente(MetodoPago metodoDePago, TipoGasto tipoDeGasto, Usuario usuario, string descripcion, DateTime fechaDesde, DateTime? fechaHasta, decimal montoInicial) : base(metodoDePago, tipoDeGasto, usuario, descripcion, montoInicial)
        {
            FechaDesde = fechaDesde;
            FechaHasta = fechaHasta;
            MontoTotal = CalcularMontoFinal();
            
        }
        public override string ToString()
        {
            return $"{base.ToString()} Pagos pendientes: {PagosPendientes()} ";
        }

        public string PagosPendientes()
        {
            string devolver = "";
            DateTime hoy = DateTime.Now;

            if( FechaHasta.HasValue)
            {
                if (FechaHasta.Value.Date < hoy.Date) 
                {
                    return devolver = "0";
                }
                else
                {
                    int cuotas = Utils.CuotasRestantes(hoy, FechaHasta.Value);
                    return devolver = $"{cuotas}";
                }
            }
            else
            {
                return devolver = "Recurrente";
            }
        }

        public override decimal BeneficioRecargo()
        {
            int cuotas = Utils.CuotasRestantes(FechaDesde, FechaHasta);
            if (cuotas == 0)
            {
                return 0.03m;
            }
            else if (cuotas > 10)
            {
                return 0.10m;
            }
            else if (cuotas > 6 && cuotas < 10)
            {
                return 0.5m;
            }
            else 
            {
                return 0.03m;            
            }
        }

        public override decimal CalcularMontoFinal()
        {
            decimal monto = base.CalcularMontoFinal();

            return monto + monto*BeneficioRecargo() ;
        }


    }
}
