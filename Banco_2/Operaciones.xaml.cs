using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using Newtonsoft.Json;
using System.IO;

namespace Banco_2
{
    /// <summary>
    /// Lógica de interacción para Operaciones.xaml
    /// </summary>
    public partial class Operaciones : Window
    {
        private Cliente clienteActual;
        private static string archivoTransacciones = "archivoTransacciones.json";
        private static List<Transaccion> transacciones = new List<Transaccion>();

        public Operaciones(Cliente cliente)
        {
            InitializeComponent();
            clienteActual = cliente;
            //CargarTransacciones();
            ////MostrarDatosCliente();
            //MostrarHistorial();
        }

        //private void MostrarDatosCliente()
        //{
        //    lblNombre.Text = $"{clienteActual.Nombres} {clienteActual.Ap_Parteno} {clienteActual.Ap_Materno}";
        //    lblSaldo.Text = $"Saldo actual: {clienteActual.Saldo:C}";
        //    lblCorreo.Text = $"Correo: {clienteActual.Correo}";
        //    lblTelefono.Text = $"Teléfono: {clienteActual.Telefono}";
        //}

        //private void MostrarHistorial()
        //{
        //    var historial = transacciones
        //        .Where(t => t.CuentaOrigen.Numero == clienteActual.Numero ||
        //                    (t.CuentaDestino != null && t.CuentaDestino.Numero == clienteActual.Numero))
        //        .OrderByDescending(t => t.Fecha)
        //        .ToList();

        //    dataGridHistorial.ItemsSource = historial;
        //}

        private void CargarTransacciones()
        {
            if (File.Exists(archivoTransacciones))
            {
                string json = File.ReadAllText(archivoTransacciones);
                transacciones = JsonConvert.DeserializeObject<List<Transaccion>>(json) ?? new List<Transaccion>();
            }
            else
            {
                transacciones = new List<Transaccion>();
            }
        }

        private void GuardarTransacciones()
        {
            string json = JsonConvert.SerializeObject(transacciones, Formatting.Indented);
            File.WriteAllText(archivoTransacciones, json);
        }

        private void btnDeposito_Click(object sender, RoutedEventArgs e)
        {
            //decimal monto = 200; // aquí podrías pedirlo con un TextBox o InputBox
            //clienteActual.Saldo += monto;

            //var trans = new Transaccion
            //{
            //    CuentaOrigen = clienteActual,
            //    Fecha = DateTime.Now,
            //    Tipo = "Depósito",
            //    Monto = monto,
            //    Descripcion = "Depósito en cuenta"
            //};
            //transacciones.Add(trans);
            //GuardarTransacciones();

            //MostrarDatosCliente();
            //MostrarHistorial();
        }

        private void btnRetiro_Click(object sender, RoutedEventArgs e)
        {
            //decimal monto = 100; // pedirlo al usuario
            //if (clienteActual.Saldo >= monto)
            //{
            //    clienteActual.Saldo -= monto;

            //    var trans = new Transaccion
            //    {
            //        CuentaOrigen = clienteActual,
            //        Fecha = DateTime.Now,
            //        Tipo = "Retiro",
            //        Monto = monto,
            //        Descripcion = "Retiro en cajero"
            //    };
            //    transacciones.Add(trans);
            //    GuardarTransacciones();

            //    MostrarDatosCliente();
            //    MostrarHistorial();
            //}
            //else
            //{
            //    MessageBox.Show("Saldo insuficiente");
            //}
        }

        private void btnTransferencia_Click(object sender, RoutedEventArgs e)
        {
            //var destino = transacciones.FirstOrDefault()?.CuentaDestino; // aquí deberías buscar otro cliente
            //decimal monto = 50;

            //if (clienteActual.Saldo >= monto && destino != null)
            //{
            //    clienteActual.Saldo -= monto;
            //    destino.Saldo += monto;

            //    var trans = new Transaccion
            //    {
            //        CuentaOrigen = clienteActual,
            //        CuentaDestino = destino,
            //        Fecha = DateTime.Now,
            //        Tipo = "Transferencia",
            //        Monto = monto,
            //        Descripcion = $"Transferencia a {destino.Nombres}"
            //    };
            //    transacciones.Add(trans);
            //    GuardarTransacciones();

            //    MostrarDatosCliente();
            //    MostrarHistorial();
            //}
            //else
            //{
            //    MessageBox.Show("No se pudo realizar la transferencia.");
            //}
        }
    }
}
