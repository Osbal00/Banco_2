using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;
using System.IO;
namespace Banco_2
{
    public static class TransaccionManager
    {
        private static string archivoTransacciones = "transacciones.json";
        private static List<Transaccion> transacciones = new List<Transaccion>();

        static TransaccionManager()
        {
            CargarTransacciones();
        }

        public static void CargarTransacciones()
        {
            if (File.Exists(archivoTransacciones))
            {
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Objects
                };
                string json = File.ReadAllText(archivoTransacciones);
                transacciones = JsonConvert.DeserializeObject<List<Transaccion>>(json, settings) ?? new List<Transaccion>();
            }
        }

        public static void GuardarTransaccion(Transaccion transaccion)
        {
            transacciones.Add(transaccion);

            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Objects,
                Formatting = Formatting.Indented
            };

            string json = JsonConvert.SerializeObject(transacciones, settings);
            File.WriteAllText(archivoTransacciones, json);
        }

        public static List<Transaccion> ObtenerTransaccionesPorCuenta(string numeroCuenta)
        {
            return transacciones
                .Where(t => t.NumeroCuenta == numeroCuenta)
                .OrderByDescending(t => t.Fecha)
                .ToList();
        }

        public static List<Transaccion> ObtenerTransaccionesPorCliente(List<string> numerosCuenta)
        {
            return transacciones
                .Where(t => numerosCuenta.Contains(t.NumeroCuenta))
                .OrderByDescending(t => t.Fecha)
                .ToList();
        }
    }
}
