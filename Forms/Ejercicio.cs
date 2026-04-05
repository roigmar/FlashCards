using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using FlashCards.Clases;

namespace FlashCards.Forms
{
    public partial class Ejercicio : FormBase
    {
        private List<Coleccion> colecciones;
        private List<string> palabrasMostradas = new List<string>();
        private int indiceActual = -1;

        public Ejercicio()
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

        private void Ejercicio_Load(object sender, EventArgs e)
        {
            lblPalabraMostrar.Visible = false;
            comboBox1.Text = "Select set"; // Texto por defecto en el ComboBox
            btnPrevious.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmPantallaPrincipal pantallaPrincipal = new frmPantallaPrincipal();
            pantallaPrincipal.Show();
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not Coleccion coleccionSeleccionada)
                return;

            lblPalabraMostrar.Visible = true;
            palabrasMostradas.Clear();
            indiceActual = -1;
            lblPalabraMostrar.Text = "";
            btnPrevious.Enabled = false;

            var palabrasDisponibles = coleccionSeleccionada.Palabras
                .Where(p => !palabrasMostradas.Contains(p))
                .ToList();

            if (palabrasDisponibles.Any())
            {
                string palabraSeleccionada = palabrasDisponibles[new Random().Next(palabrasDisponibles.Count)];
                lblPalabraMostrar.Text = palabraSeleccionada;
                palabrasMostradas.Add(palabraSeleccionada);
                indiceActual = 0;
                btnPrevious.Enabled = false;
            }
            else
            {
                lblPalabraMostrar.Text = "No items available.";
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not Coleccion coleccionSeleccionada)
            {
                MessageBox.Show("Select a set.");
                return;
            }

            var palabrasDisponibles = coleccionSeleccionada.Palabras
                .Where(p => !palabrasMostradas.Contains(p))
                .ToList();

            if (!palabrasDisponibles.Any())
            {
                MessageBox.Show("All items have been shown");
                return;
            }

            string palabraSeleccionada = palabrasDisponibles[new Random().Next(palabrasDisponibles.Count)];
            lblPalabraMostrar.Text = palabraSeleccionada;
            palabrasMostradas.Add(palabraSeleccionada);
            indiceActual = palabrasMostradas.Count - 1;

            btnPrevious.Enabled = indiceActual > 0;
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (indiceActual > 0)
            {
                indiceActual--;
                lblPalabraMostrar.Text = palabrasMostradas[indiceActual];
                btnPrevious.Enabled = indiceActual > 0;
            }
            else
            {
                btnPrevious.Enabled = false;
                MessageBox.Show("No previous item.");
            }
        }
    }
}