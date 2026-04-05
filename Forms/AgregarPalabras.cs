using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlashCards.Clases;

namespace FlashCards.Forms
{
    public partial class frmAgregarPalabras : FormBase
    {
        private List<Coleccion> colecciones;
        public frmAgregarPalabras()
        {
            InitializeComponent();
            colecciones = Persistencia.CargarColecciones();
            CargarComboBox();
        }
        private void CargarComboBox()
        {
            comboBox1.DataSource = colecciones;
            comboBox1.DisplayMember = "Nombre"; // Propiedad pública, no método
        }
        private void btnCrear_Click(object sender, EventArgs e)
        {
            var nuevaColeccion = new Clases.Coleccion(txtColeccion.Text);
            colecciones.Add(nuevaColeccion);
            Persistencia.GuardarColecciones(colecciones);


            // Forzamos el refresco del ComboBox
            comboBox1.DataSource = null;
            comboBox1.DataSource = colecciones;
            comboBox1.DisplayMember = "Nombre";

            txtColeccion.Clear();
            txtColeccion.Visible = false;
            btnCrear.Visible = false;
        }

        private void frmAgregarPalabras_Load(object sender, EventArgs e)
        {
            txtColeccion.Visible = false;
            btnCrear.Visible = false;
            this.AcceptButton = btnAgregar;

        }

        private void btnAgregarColeccion_Click(object sender, EventArgs e)
        {
            txtColeccion.Visible = true;
            btnCrear.Visible = true;
        }

        private async void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.Visible = true;

            await Task.Delay(2000); // 2 segundos

            lblMensaje.Visible = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string palabra = txtPalabra.Text.Trim();
            string nombreColeccion = comboBox1.Text.Trim();

            // Validación básica
            if (string.IsNullOrWhiteSpace(palabra) || string.IsNullOrWhiteSpace(nombreColeccion))
            {
                MessageBox.Show("Please, select a set first");
                return;
            }

            // Buscar colección por nombre
            var coleccion = colecciones.FirstOrDefault(c => c.Nombre == nombreColeccion);

            if (coleccion == null)
            {
                MessageBox.Show("The selected set is empty.");
                return;
            }

            // Verificar si la palabra ya existe
            if (coleccion.Palabras.Contains(palabra, StringComparer.OrdinalIgnoreCase))
            {
                MessageBox.Show("The item is already in the set.");
                txtPalabra.Clear();
                return;
            }

            // Agregar y guardar
            coleccion.AgregarPalabra(palabra);
            Persistencia.GuardarColecciones(colecciones);

            MostrarMensaje($"Item '{palabra}' added to the set '{nombreColeccion}'.");
            txtPalabra.Clear();
        }


        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmPantallaPrincipal pantallaPrincipal = new frmPantallaPrincipal();
            pantallaPrincipal.Show();
            this.Close(); // Cierra el formulario actual
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar editarForm = new Editar();
            editarForm.Show();
            this.Hide(); // Cierra el formulario actual al abrir el de edición

        }

        
    }
}
