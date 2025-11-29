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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Newtonsoft.Json;
using System.IO;

namespace Banco_2
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static string archivoClientes = "archivoClientes.json";
        static List<Cliente> clientes = new List<Cliente>();
        public MainWindow()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string usuario = TXTUsuario.Text;
            string contraseña = txtContra.Password;
            var cliente = clientes.FirstOrDefault(c => c.Usuario == usuario);

            if (cliente == null)
            {
                MessageBox.Show("Usuario no encontrado.");
            }
            else if (cliente.Contraseña != contraseña)
            {
                MessageBox.Show("Contraseña incorrecta.");
            }
            else
            {
                MessageBox.Show($"Bienvenido "+ cliente.NombreCompleto());
                Operaciones ventana = new Operaciones(cliente);
                ventana.Show();
                this.Close();
            }


        }

        private void CargarClientes()
        {
            //if (File.Exists(archivoClientes))
            //{
            //    string json = File.ReadAllText(archivoClientes);
            //    clientes = JsonConvert.DeserializeObject<List<Cliente>>(json) ?? new List<Cliente>();
            //}
            //else
            //{
            //    clientes = new List<Cliente>();
            //}

            if (File.Exists(archivoClientes))
            {
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.Objects // CORRECCIÓN: Agregar esta línea
                };

                string json = File.ReadAllText(archivoClientes);
                clientes = JsonConvert.DeserializeObject<List<Cliente>>(json, settings) ?? new List<Cliente>();
            }
            else
            {
                clientes = new List<Cliente>();
            }
        }



        private void btn_Crear_Click(object sender, RoutedEventArgs e)
        {
            Añadir_usuario aña = new Añadir_usuario();
            aña.ShowDialog();
            this.Close();
        }
    }
}
