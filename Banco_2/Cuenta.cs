using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Banco_2
{
    public abstract class Cuenta
    {
        public string NumeroCuenta { get; set; }
        public decimal Saldo { get; protected set; }
        public DateTime FechaAper { get; set; }
        //public List<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
        public abstract string Tipo { get; }
        public Cuenta(string numeroCuenta, decimal saldoIni = 0)
        {
            NumeroCuenta = numeroCuenta;
            Saldo = saldoIni;
            FechaAper = DateTime.Now;

            if (saldoIni > 0)
            {
                RegistrarTransaccion("APERTURA", saldoIni, "Saldo inicial");
            }
        }
        public virtual void Depositar(decimal monto, string descripcion = "Depósito")
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser positivo");

            Saldo += monto;
            RegistrarTransaccion("DEPOSITO", monto, descripcion);
        }

        public virtual void Retirar(decimal monto, string descripcion = "Retiro")
        {
            if (monto <= 0) throw new ArgumentException("El monto debe ser positivo");
            if (monto > Saldo) throw new InvalidOperationException("Saldo insuficiente");

            Saldo -= monto;
            RegistrarTransaccion("RETIRO", -monto, descripcion);
        }

        public abstract void AplicarInteresMensual();
        public abstract decimal CalcularInteresAnual();

        protected void RegistrarTransaccion(string tipo, decimal monto, string descripcion)
        {
            var transaccion = new Transaccion
            {
                NumeroCuenta = this.NumeroCuenta,
                Fecha = DateTime.Now,
                Tipo = tipo,
                Monto = monto,
                Descripcion = descripcion,
                SaldoResultante = this.Saldo
            };

            TransaccionManager.GuardarTransaccion(transaccion);
        }

        // Método para obtener historial de transacciones
        public List<Transaccion> ObtenerHistorialTransacciones()
        {
            return TransaccionManager.ObtenerTransaccionesPorCuenta(this.NumeroCuenta);
        }

        public virtual string MostrarInformacion()
        {
            return $"{Tipo} #{NumeroCuenta} - Saldo: ${Saldo:N2}";
        }

        public virtual string MostrarDetallesCompletos()
        {
            return $"{Tipo} #{NumeroCuenta}\nSaldo: ${Saldo:N2}\nApertura: {FechaAper:dd/MM/yyyy}";
        }


    }
}
