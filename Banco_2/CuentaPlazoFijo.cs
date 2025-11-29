using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_2
{
    public class CuentaPlazoFijo : Cuenta
    {
        public decimal TasaInteresAnual { get; set; } = 0.05m; // 5% anual
        public DateTime FechaVencimiento { get; set; }
        public bool PuedeRetirar => DateTime.Now >= FechaVencimiento;
        public override string Tipo => "PLAZO FIJO";

        public CuentaPlazoFijo(string numeroCuenta, decimal saldoInicial, int mesesPlazo) : base(numeroCuenta, saldoInicial)
        {
            FechaVencimiento = DateTime.Now.AddMonths(mesesPlazo);
        }

        public override void Retirar(decimal monto, string descripcion = "Retiro")
        {
            if (!PuedeRetirar)
                throw new InvalidOperationException($"No puede retirar hasta {FechaVencimiento:dd/MM/yyyy}");

            base.Retirar(monto, descripcion);
        }

        public override void AplicarInteresMensual()
        {
            decimal interes = Saldo * (TasaInteresAnual / 12);
            Saldo += interes;
            RegistrarTransaccion("INTERES", interes, "Interés mensual plazo fijo");
        }

        public override decimal CalcularInteresAnual()
        {
            return Saldo * TasaInteresAnual;
        }

        public override string MostrarDetallesCompletos()
        {
            string estado = PuedeRetirar ? "DISPONIBLE" : "BLOQUEADA";
            return base.MostrarDetallesCompletos() +
                   $"\nTasa: {TasaInteresAnual:P2}\nVencimiento: {FechaVencimiento:dd/MM/yyyy}\nEstado: {estado}";
        }
    }
}
