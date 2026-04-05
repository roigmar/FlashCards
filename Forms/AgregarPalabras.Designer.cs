namespace FlashCards.Forms
{
    partial class frmAgregarPalabras
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPalabra = new TextBox();
            comboBox1 = new ComboBox();
            btnAgregar = new Button();
            btnAgregarColeccion = new Button();
            txtColeccion = new TextBox();
            btnCrear = new Button();
            btnVolver = new Button();
            lblMensaje = new Label();
            btnEditar = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblColecciones = new Label();
            lblPalabras = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // txtPalabra
            // 
            txtPalabra.Anchor = AnchorStyles.None;
            txtPalabra.Location = new Point(662, 60);
            txtPalabra.Name = "txtPalabra";
            txtPalabra.Size = new Size(302, 27);
            txtPalabra.TabIndex = 1;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.None;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(120, 59);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(302, 28);
            comboBox1.TabIndex = 3;
            // 
            // btnAgregar
            // 
            btnAgregar.Anchor = AnchorStyles.None;
            btnAgregar.BackColor = SystemColors.ButtonHighlight;
            btnAgregar.FlatAppearance.MouseOverBackColor = Color.Thistle;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Location = new Point(728, 190);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(170, 61);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "Add";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnAgregarColeccion
            // 
            btnAgregarColeccion.Anchor = AnchorStyles.None;
            btnAgregarColeccion.BackColor = SystemColors.ButtonHighlight;
            btnAgregarColeccion.FlatAppearance.MouseOverBackColor = Color.Thistle;
            btnAgregarColeccion.FlatStyle = FlatStyle.Flat;
            btnAgregarColeccion.Location = new Point(186, 190);
            btnAgregarColeccion.Name = "btnAgregarColeccion";
            btnAgregarColeccion.Size = new Size(170, 61);
            btnAgregarColeccion.TabIndex = 5;
            btnAgregarColeccion.Text = "Add set";
            btnAgregarColeccion.UseVisualStyleBackColor = false;
            btnAgregarColeccion.Click += btnAgregarColeccion_Click;
            // 
            // txtColeccion
            // 
            txtColeccion.Anchor = AnchorStyles.None;
            txtColeccion.Location = new Point(120, 354);
            txtColeccion.Name = "txtColeccion";
            txtColeccion.Size = new Size(302, 27);
            txtColeccion.TabIndex = 6;
            // 
            // btnCrear
            // 
            btnCrear.Anchor = AnchorStyles.None;
            btnCrear.BackColor = SystemColors.ButtonHighlight;
            btnCrear.FlatAppearance.MouseOverBackColor = Color.Thistle;
            btnCrear.FlatStyle = FlatStyle.Flat;
            btnCrear.Location = new Point(186, 484);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(170, 61);
            btnCrear.TabIndex = 7;
            btnCrear.Text = "Create set";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.None;
            btnVolver.BackColor = SystemColors.ButtonHighlight;
            btnVolver.FlatAppearance.MouseDownBackColor = Color.White;
            btnVolver.FlatAppearance.MouseOverBackColor = Color.DarkSeaGreen;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(72, 14);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(127, 44);
            btnVolver.TabIndex = 8;
            btnVolver.Text = "Back";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.Anchor = AnchorStyles.None;
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(813, 357);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(0, 20);
            lblMensaje.TabIndex = 9;
            // 
            // btnEditar
            // 
            btnEditar.Anchor = AnchorStyles.None;
            btnEditar.BackColor = SystemColors.ButtonHighlight;
            btnEditar.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Location = new Point(881, 13);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(134, 46);
            btnEditar.TabIndex = 10;
            btnEditar.Text = "Edit";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnVolver, 0, 0);
            tableLayoutPanel1.Controls.Add(btnEditar, 3, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 647);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1084, 72);
            tableLayoutPanel1.TabIndex = 11;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = SystemColors.ActiveCaption;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(lblColecciones, 0, 0);
            tableLayoutPanel2.Controls.Add(lblPalabras, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Padding = new Padding(5);
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(1084, 58);
            tableLayoutPanel2.TabIndex = 12;
            // 
            // lblColecciones
            // 
            lblColecciones.Anchor = AnchorStyles.None;
            lblColecciones.AutoSize = true;
            lblColecciones.Font = new Font("Gill Sans MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblColecciones.Location = new Point(237, 9);
            lblColecciones.Name = "lblColecciones";
            lblColecciones.Size = new Size(72, 39);
            lblColecciones.TabIndex = 1;
            lblColecciones.Text = "Sets";
            // 
            // lblPalabras
            // 
            lblPalabras.Anchor = AnchorStyles.None;
            lblPalabras.AutoSize = true;
            lblPalabras.Font = new Font("Gill Sans MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPalabras.Location = new Point(646, 9);
            lblPalabras.Name = "lblPalabras";
            lblPalabras.Size = new Size(328, 39);
            lblPalabras.TabIndex = 0;
            lblPalabras.Text = "Words and collocations";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = SystemColors.GradientInactiveCaption;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(btnAgregar, 1, 1);
            tableLayoutPanel3.Controls.Add(lblMensaje, 1, 2);
            tableLayoutPanel3.Controls.Add(btnAgregarColeccion, 0, 1);
            tableLayoutPanel3.Controls.Add(btnCrear, 0, 3);
            tableLayoutPanel3.Controls.Add(txtColeccion, 0, 2);
            tableLayoutPanel3.Controls.Add(txtPalabra, 1, 0);
            tableLayoutPanel3.Controls.Add(comboBox1, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 58);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.Size = new Size(1084, 589);
            tableLayoutPanel3.TabIndex = 13;
            // 
            // frmAgregarPalabras
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 719);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Name = "frmAgregarPalabras";
            Text = "Settings";
            Load += frmAgregarPalabras_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtPalabra;
        private ComboBox comboBox1;
        private Button btnAgregar;
        private Button btnAgregarColeccion;
        private TextBox txtColeccion;
        private Button btnCrear;
        private Button btnVolver;
        private Label lblMensaje;
        private Button btnEditar;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblPalabras;
        private Label lblColecciones;
        private TableLayoutPanel tableLayoutPanel3;
    }
}