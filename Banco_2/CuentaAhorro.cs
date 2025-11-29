using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_2
{
    public class CuentaAhorro : Cuenta
    {
        public decimal TasaInteresAnual { get; set; } = 0.03m; // 3% anual
        public decimal LimiteRetiroDiario { get; set; } = 1000m;
        public override string Tipo => "CUENTA DE AHORRO";

        public CuentaAhorro(string numeroCuenta, decimal saldoInicial = 0): base(numeroCuenta, saldoInicial) 
        { 

        }

        public override void AplicarInteresMensual()
        {
            decimal interes = Saldo * (TasaInteresAnual / 12);
            Saldo += interes;
            RegistrarTransaccion("INTERES", interes, "Interés mensual aplicado");
        }
        public override decimal CalcularInteresAnual()
        {
            return Saldo * TasaInteresAnual;
        }
        public override string MostrarDetallesCompletos()
        {
            return base.MostrarDetallesCompletos() +
                   $"\nTasa interés: {TasaInteresAnual:P2}\nLímite diario: ${LimiteRetiroDiario:N2}";
        }

        public string MostrarProyeccionInteres(int meses = 12)
        {
            decimal interesMensual = TasaInteresAnual / 12;
            decimal proyeccion = Saldo * (decimal)Math.Pow(1 + (double)interesMensual, meses);
            return $"Proyección {meses} meses: ${proyeccion:N2}";
        }
    }
}
