using FlashCards.Forms;

namespace FlashCards
{
    public partial class frmPantallaPrincipal : FormBase
    {
        public frmPantallaPrincipal()
        {
            InitializeComponent();
        }

        private void btnAdministrar_Click(object sender, EventArgs e)
        {
            frmAgregarPalabras agregarPalabrasForm = new frmAgregarPalabras();
            agregarPalabrasForm.Show();
            this.Hide();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEjercicio_Click(object sender, EventArgs e)
        {
            Ejercicio ejercicioForm = new Ejercicio();
            ejercicioForm.Show();
            this.Hide(); // Cierra la pantalla principal al abrir el ejercicio
        }

        
    }
}
