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
    public partial class Añadir_usuario : Window
    {
        public Añadir_usuario()
        {
            InitializeComponent();
            // Seleccionar el primer item por defecto
            cmbTipoCuenta.SelectedIndex = 0;
        }
        

        private void btn_siguiente_Click(object sender, RoutedEventArgs e)
        {
            // Validar campos (agregar validación del ComboBox)
            if (string.IsNullOrWhiteSpace(txt_nombres.Text) ||
               string.IsNullOrWhiteSpace(txt_paterno.Text) ||
               string.IsNullOrWhiteSpace(txt_materno.Text) ||
               string.IsNullOrWhiteSpace(txt_saldo.Text) ||
               string.IsNullOrWhiteSpace(txt_ci.Text) ||
               string.IsNullOrWhiteSpace(txt_correo.Text) ||
               string.IsNullOrWhiteSpace(txt_Telefono.Text) ||
               !dp_fechaNacimiento.SelectedDate.HasValue ||
               cmbTipoCuenta.SelectedItem == null)  // Validar que se seleccionó tipo de cuenta
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            if (!decimal.TryParse(txt_saldo.Text, out decimal saldo))
            {
                MessageBox.Show("Ingrese un saldo valido.");
                return;
            }

            if (!int.TryParse(txt_ci.Text, out int ci))
            {
                MessageBox.Show("Ingrese un CI válido.");
                return;
            }
            if (!int.TryParse(txt_Telefono.Text, out int Telef))
            {
                MessageBox.Show("Ingrese un telefono válido.");
                return;
            }
            // Validar correo (regex simple)
            if (!System.Text.RegularExpressions.Regex.IsMatch(txt_correo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Ingrese un correo válido.");
                return;
            }
            DateTime fechaNacimiento = dp_fechaNacimiento.SelectedDate.Value;

            // Obtener el tipo de cuenta seleccionado
            string tipoCuenta = ((ComboBoxItem)cmbTipoCuenta.SelectedItem).Content.ToString();

            // Pasar datos directamente como parámetros simples
            Añadir_Usuario2 segundaVentana = new Añadir_Usuario2(
                txt_nombres.Text.Trim(),
                txt_paterno.Text.Trim(),
                txt_materno.Text.Trim(),
                ci,
                saldo,
                txt_correo.Text.Trim(),
                Telef,
                fechaNacimiento,
                tipoCuenta  // Agregar el tipo de cuenta
            );

            segundaVentana.Show();
            this.Close();
        }
    }

}
