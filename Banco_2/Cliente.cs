using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_2
{
    public class Cliente
    {
        public long Numero { get; set; }
        public string Nombres { get; set; }
        public string Ap_Paterno { get; set; }
        public string Ap_Materno { get; set; }
        public string Usuario { get; set; }
        public string Contraseña { get; set; }
        public int Documento_ID { get; set; }
        public string Correo { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public int Telefono { get; set; }
        public List<Cuenta> Cuentas { get; set; } = new List<Cuenta>();


        private static long ultimoNumeroCuenta = 1000000000;
        // Constructores
        public Cliente()
        {
            Numero = 1000000021;
            Nombres = "Ana";
            Ap_Paterno = "Perez";
            Ap_Materno = "Rodriguez";
            Usuario = "Ana123";
            Contraseña = "abc123";
            Documento_ID = 123455;
            Correo = "Ana@gmail.com";
            FechaNacimiento = new DateTime(1990, 5, 12);
            Telefono = 78782045;
        }

        public Cliente(long num, string nom, string pat, string mat, string usu,
                       string cont, int ci, string corr, DateTime fech, int tel)
        {
            Numero = num;
            Nombres = nom;
            Ap_Paterno = pat;
            Ap_Materno = mat;
            Usuario = usu;
            Contraseña = cont;
            Documento_ID = ci;
            Correo = corr;
            FechaNacimiento = fech;
            Telefono = tel;
        }

        //// Método para generar numero de cuenta único
        //public string GenerarNumeroCuentaUnico(string tipoCuenta)
        //{
        //    ultimoNumeroCuenta++;
        //    string prefijo = tipoCuenta.ToUpper() switch
        //    {
        //        "AHORRO" => "AH",
        //        "CORRIENTE" => "CC",
        //        "PLAZO FIJO" => "PF",
        //        _ => "CT"
        //    };
        //    return $"{prefijo}-{ultimoNumeroCuenta}";
        //}

        public string NombreCompleto()
        {
            return Nombres+" "+Ap_Paterno+" "+Ap_Materno ;
        }

        public string GenerarNumeroCuentaUnico(string tipoCuenta)
        {
            ultimoNumeroCuenta++;
            string prefijo;

            switch (tipoCuenta.ToUpper())
            {
                case "AHORRO":
                    prefijo = "AH";
                    break;
                case "CORRIENTE":
                    prefijo = "CC";
                    break;
                case "PLAZO FIJO":
                    prefijo = "PF";
                    break;
                default:
                    prefijo = "CT";
                    break;
            }

            return $"{prefijo}-{ultimoNumeroCuenta}";
        }

        // Métodos de Cuentas
        public void AgregarCuenta(Cuenta cuenta)
        {
            Cuentas.Add(cuenta);
        }

        public Cuenta BuscarCuenta(string numeroCuenta)
        {
            return Cuentas.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta);
        }

        public List<Cuenta> ObtenerCuentasAhorro()
        {
            return Cuentas.Where(c => c is CuentaAhorro).ToList();
        }

        public List<Cuenta> ObtenerCuentasCorriente()
        {
            return Cuentas.Where(c => c is CuentaCorriente).ToList();
        }

        public List<Cuenta> ObtenerCuentasPlazoFijo()
        {
            return Cuentas.Where(c => c is CuentaPlazoFijo).ToList();
        }

        public decimal CalcularSaldoTotal()
        {
            return Cuentas.Sum(c => c.Saldo);
        }

        public string MostrarTodasLasCuentas()
        {
            if (!Cuentas.Any()) return "No tiene cuentas";

            var info = $"CLIENTE: {Nombres} {Ap_Paterno}\nSALDO TOTAL: ${CalcularSaldoTotal():N2}\n\n";
            info += string.Join("\n\n", Cuentas.Select(c => c.MostrarDetallesCompletos()));
            return info;
        }

        public string MostrarCuentasCorriente()
        {
            var corrientes = ObtenerCuentasCorriente();
            if (!corrientes.Any()) return "No tiene cuentas corrientes";

            var info = "CUENTAS CORRIENTES:\n";

            foreach (var cuenta in corrientes)
            {
                if (cuenta is CuentaCorriente)
                {
                    var cc = (CuentaCorriente)cuenta;
                    info += cc.MostrarCuentaCorriente() + "\n\n";
                }
                else
                {
                    info += cuenta.MostrarDetallesCompletos() + "\n\n";
                }
            }

            return info;
        }

        public string MostrarResumenFinanciero()
        {
            decimal totalAhorros = ObtenerCuentasAhorro().Sum(c => c.Saldo);
            decimal totalCorriente = ObtenerCuentasCorriente().Sum(c => c.Saldo);
            decimal totalPlazoFijo = ObtenerCuentasPlazoFijo().Sum(c => c.Saldo);

            return $"RESUMEN FINANCIERO:\n" +
                   $"Ahorros: ${totalAhorros:N2}\n" +
                   $"Corriente: ${totalCorriente:N2}\n" +
                   $"Plazo Fijo: ${totalPlazoFijo:N2}\n" +
                   $"TOTAL: ${CalcularSaldoTotal():N2}";
        }

        // Sobrecargas
        public void AgregarCuenta(string tipoCuenta, decimal saldoInicial = 0)
        {
            string numeroCuenta = GenerarNumeroCuentaUnico(tipoCuenta);
            Cuenta cuenta;

            switch (tipoCuenta.ToUpper())
            {
                case "CAJA DE AHORRO":
                    cuenta = new CuentaAhorro(numeroCuenta, saldoInicial);
                    break;
                case "CUENTA CORRIENTE":
                    cuenta = new CuentaCorriente(numeroCuenta, saldoInicial);
                    break;
                case "PLAZO FIJO":
                    cuenta = new CuentaPlazoFijo(numeroCuenta, saldoInicial, 12);
                    break;
                default:
                    throw new ArgumentException("Tipo de cuenta no válido");
            }

            AgregarCuenta(cuenta);
        }

        // Método para realizar transferencia entre cuentas
        public void Transferir(string cuentaOrigen, string cuentaDestino, decimal monto, string descripcion = "Transferencia")
        {
            var origen = BuscarCuenta(cuentaOrigen);
            var destino = BuscarCuenta(cuentaDestino);

            if (origen == null) throw new ArgumentException("Cuenta origen no encontrada");
            if (destino == null) throw new ArgumentException("Cuenta destino no encontrada");
            if (monto <= 0) throw new ArgumentException("Monto debe ser positivo");

            origen.Retirar(monto, $"Transferencia a {cuentaDestino}");
            destino.Depositar(monto, $"Transferencia de {cuentaOrigen}");
        }

        public List<Transaccion> ObtenerHistorialTransacciones()
        {
            var numerosCuenta = this.Cuentas.Select(c => c.NumeroCuenta).ToList();
            return TransaccionManager.ObtenerTransaccionesPorCliente(numerosCuenta);
        }

        public List<Transaccion> ObtenerHistorialTransaccionesCuenta(string numeroCuenta)
        {
            var cuenta = BuscarCuenta(numeroCuenta);
            return cuenta?.ObtenerHistorialTransacciones() ?? new List<Transaccion>();
        }

        //private string GenerarNumeroCuenta()
        //{
        //    Random random = new Random();
        //    return random.Next(100000, 999999).ToString();
        //}
    }
}
