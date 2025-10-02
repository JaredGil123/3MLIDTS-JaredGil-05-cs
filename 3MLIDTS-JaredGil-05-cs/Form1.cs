using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace _3MLIDTS_JaredGil_05_cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;

            tbEdad.TextChanged += validarEdad;
            tbEstatura.TextChanged += validarEstatura;
            tbTelefono.TextChanged += validarTelefono;
            tbNombre.TextChanged += validarNombre;
            tbApellidos.Leave += validarApellidos;
        }
        // ---------------------- VALIDACIONES ----------------------

        private void validarNombre(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!esTextoValido(textbox.Text))
            {

                MessageBox.Show("Profavor, ingrese un nombre valido", "Error Nombre", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();
            }

        }

        private bool esTextoValido(string texto)
        {
            return Regex.IsMatch(texto, @"^[a-zA-Z\s]+$");
        }

        private bool esEnteroValido10Digitos(string valor)
        {
            if (valor.Length != 10)
                return false;

            foreach (char c in valor)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        private void validarTelefono(object sender, EventArgs e)
        {
            TextBox textTel = (TextBox)sender;
            string input = textTel.Text;
            if (!esEnteroValido10Digitos(textTel.Text))
            {
                // if (!Regex.IsMatch(tbTelefono.Text, @"^\d{10}$"))
                // {
                MessageBox.Show("El teléfono debe tener exactamente 10 dígitos.", "Error Teléfono", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbTelefono.Clear();
                tbTelefono.Focus();
            }
            //}
        }

        private void validarApellidos(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!esTextoValido(textbox.Text))
            {
                MessageBox.Show("Por favor, ingrese un apellido válido", "Error Apellido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textbox.Clear();

            }
        }

        private void validarEdad(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EdadValida(tbEdad.Text))
            {
                MessageBox.Show("Porfavor ingrese valores válidas para la edad", "Error Edad", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //
        }
        private bool EdadValida(string texto)
        {
            int resultado;
            return int.TryParse(texto, out resultado);
        }

        private bool EstaturaValida(string texto)
        {
            decimal resultado;
            return decimal.TryParse(texto, out resultado);

        }

        private void validarEstatura(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            if (!EstaturaValida(textbox.Text))
            {
                MessageBox.Show("Error Estatura, ingrese un valor valido para la estatura ", "Error Estatura", MessageBoxButtons.OK);
                textbox.Clear();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbEdad.Clear();
            rdbMasc.Checked = false;
            rdbFem.Checked = false;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string nombres = tbNombre.Text;
            string apellido = tbApellidos.Text;
            string estatura = tbEstatura.Text;
            string telefono = tbTelefono.Text;
            int edad = Convert.ToInt32(tbEdad.Text);

            string genero = "";
            if (rdbMasc.Checked)
            {
                genero = "Hombre";
            }
            else if (rdbFem.Checked)
            {
                genero = "Mujer";
            }


            if (!string.IsNullOrEmpty(tbApellidos.Text) && !string.IsNullOrEmpty(tbNombre.Text)
                && !string.IsNullOrEmpty(tbEdad.Text) && !string.IsNullOrEmpty(tbEstatura.Text)
                && !string.IsNullOrEmpty(tbTelefono.Text))
            {
                string datos = $"Nombres:  {nombres}\r\n Apellidos: {apellido}\r\n Telefono: {telefono}\r\n Estatura: {estatura}\r\n Edad:{edad}\r\n  Genero: {genero}";



                string rutaarchivo = @"C://Users//LG//Downloads//Práctica Yair.txt";
                bool archivoExiste = File.Exists(rutaarchivo);
                using (StreamWriter writer = new StreamWriter(rutaarchivo, true))
                {
                    if (archivoExiste)
                    {
                        writer.WriteLine();
                    }
                    writer.WriteLine(datos);
                }
                MessageBox.Show(datos, "Información de Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


            else
            {
                MessageBox.Show("Ingrese valores a los textBox", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }



        }
    }
}
    

