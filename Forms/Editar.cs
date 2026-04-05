using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FlashCards.Clases;

namespace FlashCards.Forms
{
    public partial class Editar : FormBase
    {
        private List<Coleccion> colecciones = new List<Coleccion>(); // Initialize colecciones to avoid null  

        public Editar()
        {
            InitializeComponent();
        }

        private void Editar_Load(object sender, EventArgs e)
        {
            colecciones = Persistencia.CargarColecciones();
            CargarComboBox();
        }
        private void lstPalabras_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Dejá vacío si no necesitás hacer nada por ahora
        }
        private void CargarComboBox()
        {
            cboSeleccionarColeccion.DataSource = null;
            cboSeleccionarColeccion.DataSource = colecciones;
            cboSeleccionarColeccion.DisplayMember = "Nombre";
            lstPalabras.DataSource = null;
        }

        private void cboSeleccionarColeccion_SelectedIndexChanged(object sender, EventArgs e)
        {
            var coleccion = cboSeleccionarColeccion.SelectedItem as Coleccion;

            if (coleccion != null)
            {
                lstPalabras.DataSource = null;
                lstPalabras.DataSource = coleccion.Palabras.ToList(); // Hacer copia para evitar conflictos  
            }
        }

        private void btnEliminarColeccion_Click(object sender, EventArgs e)
        {
            var coleccion = cboSeleccionarColeccion.SelectedItem as Coleccion;
            if (coleccion == null) return;

            var confirm = MessageBox.Show($"Are you sure you want to delete the set '{coleccion.Nombre}'?", "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                colecciones.Remove(coleccion);
                Persistencia.GuardarColecciones(colecciones);
                CargarComboBox();
                MessageBox.Show("Set deleted successfully .");
            }
        }

        private void btnEliminarPalabra_Click(object sender, EventArgs e)
        {
            var coleccion = cboSeleccionarColeccion.SelectedItem as Coleccion;
            var palabraSeleccionada = lstPalabras.SelectedItem as string;

            if (coleccion == null || palabraSeleccionada == null)
            {
                MessageBox.Show("Select a set and an item");
                return;
            }

            var confirm = MessageBox.Show($"Are you sure you want to delete the item  '{palabraSeleccionada}'?", "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                coleccion.EliminarPalabra(palabraSeleccionada);
                Persistencia.GuardarColecciones(colecciones);

                // Refrescar lista  
                lstPalabras.DataSource = null;
                lstPalabras.DataSource = coleccion.Palabras; // ✅ lista real, no copia

                MessageBox.Show("Item deleted successfully.");
            }
        }

        private void btnExtraer_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivos JSON (*.json)|*.json",
                Title = "Save sets file"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var colecciones = Persistencia.CargarColecciones(); // Siempre tomás lo más reciente
                    string json = System.Text.Json.JsonSerializer.Serialize(colecciones, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                    System.IO.File.WriteAllText(saveFileDialog.FileName, json);
                    MessageBox.Show("File saved successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error saving: " + ex.Message);
                }
            }
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "JSON Files (*.json)|*.json",
                Title = "Select collections file"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = System.IO.File.ReadAllText(openFileDialog.FileName);
                    var importedCollections = System.Text.Json.JsonSerializer.Deserialize<List<Coleccion>>(json);

                    if (importedCollections == null)
                    {
                        MessageBox.Show("The file does not contain valid data.");
                        return;
                    }

                    int newCollectionsCount = 0;
                    int newWordsCount = 0;

                    foreach (var imported in importedCollections)
                    {
                        var existing = colecciones.FirstOrDefault(c =>
                            c.Nombre.Equals(imported.Nombre, StringComparison.OrdinalIgnoreCase));

                        if (existing == null)
                        {
                            colecciones.Add(imported);
                            newCollectionsCount++;
                            newWordsCount += imported.Palabras.Count;
                        }
                        else
                        {
                            foreach (var word in imported.Palabras)
                            {
                                if (!existing.Palabras.Contains(word, StringComparer.OrdinalIgnoreCase))
                                {
                                    existing.Palabras.Add(word);
                                    newWordsCount++;
                                }
                            }
                        }
                    }

                    Persistencia.GuardarColecciones(colecciones);
                    CargarComboBox();
                    MessageBox.Show($"Import completed.\nNew collections: {newCollectionsCount}\nNew words: {newWordsCount}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Import error: " + ex.Message);
                }
            }
        }



        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmAgregarPalabras frmAgregarPalabras = new frmAgregarPalabras();
            frmAgregarPalabras.Show();
            this.Close(); // Cierra el formulario actual
        }

        
    }
}

