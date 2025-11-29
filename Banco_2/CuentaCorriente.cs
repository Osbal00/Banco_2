using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_2
{
    public class CuentaCorriente:Cuenta
    {
        public decimal SobregiroMaximo { get; set; } = 500m;
        public decimal ComisionMensual { get; set; } = 10m;
        public override string Tipo => "CUENTA CORRIENTE";

        public CuentaCorriente(string numeroCuenta, decimal saldoInicial = 0): base(numeroCuenta, saldoInicial) 
        {

        }

        public override void Retirar(decimal monto, string descripcion = "Retiro")
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser positivo");

            decimal saldoDisponible = Saldo + SobregiroMaximo;
            if (monto > saldoDisponible)
                throw new InvalidOperationException($"Límite de sobregiro excedido. Disponible: ${saldoDisponible:N2}");

            Saldo -= monto;
            RegistrarTransaccion("RETIRO", -monto, descripcion);
        }

        public void AplicarComisionMensual()
        {
            Saldo -= ComisionMensual;
            RegistrarTransaccion("COMISION", -ComisionMensual, "Comisión mensual");
        }

        public override void AplicarInteresMensual()
        {
            // No aplica
        }

        public override decimal CalcularInteresAnual()
        {
            return 0; // No Aplica
        }

        public override string MostrarDetallesCompletos()
        {
            return base.MostrarDetallesCompletos() +
                   $"\nSobregiro: ${SobregiroMaximo:N2}\nComisión: ${ComisionMensual:N2}/mes";
        }

        public string MostrarCuentaCorriente()
        {
            return $"CORRIENTE #{NumeroCuenta}\nSaldo: ${Saldo:N2}\nSobregiro: ${SobregiroMaximo:N2}\nLínea total: ${Saldo + SobregiroMaximo:N2}";
        }
    }
}
