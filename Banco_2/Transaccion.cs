using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Banco_2
{
    public class Transaccion
    {
        public string NumeroCuenta { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; } // deposito, retiro, transferencia
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
        public decimal SaldoResultante { get; set; }
    }
}
