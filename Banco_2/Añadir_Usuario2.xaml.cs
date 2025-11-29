using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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

namespace Banco_2
{
    /// <summary>
    /// Lógica de interacción para Añadir_Usuario2.xaml
    /// </summary>
    public partial class Añadir_Usuario2 : Window
    {
        private string nombres, apPaterno, apMaterno;
        private int ci;
        private decimal saldo;
        private string Correo;
        private int Telefo;
        private DateTime fecha;
        private string archivoClientes = "archivoClientes.json";
        private List<Cliente> clientes = new List<Cliente>();
        private string tipoCuenta; // CAMBIO: Agregar variable para tipo de cuenta


        public Añadir_Usuario2(string nombres, string apPaterno, string apMaterno, int ci, decimal sald, string corr, int tel, DateTime fechaNac, string tipoCuenta)
        {
            InitializeComponent();
            // Guardar los datos recibidos
            this.nombres = nombres;
            this.apPaterno = apPaterno;
            this.apMaterno = apMaterno;
            this.ci = ci;
            this.saldo = sald;
            this.Correo = corr;
            this.Telefo = tel;
            this.fecha = fechaNac;
            this.tipoCuenta = tipoCuenta; // CAMBIO: Guardar tipo de cuenta
                                          // CAMBIO: Mostrar información de la cuenta
            txt_info.Text = $"Creando cuenta {tipoCuenta} con saldo inicial: ${sald:N2}";


            CargarClientes();
        }

        private void CargarClientes()
        {
            //if (File.Exists(archivoClientes))
            //{

            //    string json = File.ReadAllText(archivoClientes);
            //    clientes = JsonConvert.DeserializeObject<List<Cliente>>(json) ?? new List<Cliente>();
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
        }

        private void ConfirmarButton_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txt_usuario.Text;
            string contraseña = txt_contraseña.Password;
            string contraseñaConfirm = txt_contraseña_Config.Password.Trim();

            // Validar que no estén vacíos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                MessageBox.Show("Ingrese usuario y contraseña");
                return;
            }
            if (contraseña != contraseñaConfirm)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }
            // Verificar si el usuario ya existe
            if (clientes.Any(c => c.Usuario == usuario))
            {
                MessageBox.Show("Usuario ya existe");
                return;
            }

            // Crear nuevo cliente
            //Cliente nuevo = new Cliente
            //{
            //    Numero = (clientes.Count + 1),
            //    Nombres = nombres,
            //    Ap_Parteno = apPaterno,
            //    Ap_Materno = apMaterno,
            //    Usuario = usuario,
            //    Contraseña = contraseña,
            //    Docuemnto_ID = ci,
            //    Saldo = saldo
            //};

            Cliente nuevo = new Cliente(
                (clientes.Count + 1), 
                nombres, 
                apPaterno, 
                apMaterno, 
                usuario, 
                contraseña, ci, Correo, fecha, Telefo);
            // CAMBIO: Agregar la cuenta del tipo seleccionado
            nuevo.AgregarCuenta(tipoCuenta, saldo);

            // Agregar y guardar
            clientes.Add(nuevo);
            // CORRECCIÓN: Agregar configuración de serialización
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Objects,
                Formatting = Formatting.Indented
            };

            string json = JsonConvert.SerializeObject(clientes, settings); // CORRECCIÓN: Usar settings
            File.WriteAllText("archivoClientes.json", json);

            //string json = JsonConvert.SerializeObject(clientes, Formatting.Indented);
            //File.WriteAllText("archivoClientes.json", json);

            MessageBox.Show("Usuario registrado exitosamente!");

            // Volver al login
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }

        private void txt_usuario_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            //string usuario = txt_usuario.Text.Trim();

           

            //// Verificar si el usuario ya existe
            //bool existe = clientes.Any(c => c.Usuario == usuario);

            //if (existe)
            //{
            //    txt_mensaje.Text = "Usuario ya existe";
            //    btn_registrar.IsEnabled = false;
            //}
            //else
            //{
            //    txt_mensaje.Text = "Usuario disponible";
            //    btn_registrar.IsEnabled = !string.IsNullOrEmpty(txt_contraseña.Password);
            //}
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
        }

        //private void GuardarClientes()
        //{
        //    try
        //    {
        //        string json = JsonConvert.SerializeObject(clientes, Formatting.Indented);
        //        File.WriteAllText(archivoClientes, json);
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Error al guardar clientes: {ex.Message}");
        //    }
        //}

        //private void btn_atras_Click(object sender, RoutedEventArgs e)
        //{
        //    // Volver a la primera pantalla
        //    Añadir_usuario paso1 = new Añadir_usuario();
        //    paso1.Show();
        //    this.Close();
        //}
    }

}
