using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace FlashCards.Forms
{
    public class FormBase : Form
    {
        public FormBase()
        {
            this.WindowState = FormWindowState.Maximized;
            // Podés agregar acá configuraciones comunes a todos los formularios
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
