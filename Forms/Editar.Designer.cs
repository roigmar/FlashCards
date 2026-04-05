namespace FlashCards.Forms
{
    partial class Editar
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

        private ListBox GetLstPalabras()
        {
            return lstPalabras;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cboSeleccionarColeccion = new ComboBox();
            btnEliminarColeccion = new Button();
            lstPalabras = new ListBox();
            btnEliminarPalabra = new Button();
            btnExtraer = new Button();
            btnInsertar = new Button();
            btnVolver = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            lblAdministrar = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblIndicaciones = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // cboSeleccionarColeccion
            // 
            cboSeleccionarColeccion.Anchor = AnchorStyles.None;
            cboSeleccionarColeccion.FormattingEnabled = true;
            cboSeleccionarColeccion.Location = new Point(408, 19);
            cboSeleccionarColeccion.Name = "cboSeleccionarColeccion";
            cboSeleccionarColeccion.Size = new Size(240, 28);
            cboSeleccionarColeccion.TabIndex = 0;
            cboSeleccionarColeccion.SelectedIndexChanged += cboSeleccionarColeccion_SelectedIndexChanged;
            // 
            // btnEliminarColeccion
            // 
            btnEliminarColeccion.Anchor = AnchorStyles.None;
            btnEliminarColeccion.BackColor = SystemColors.ButtonHighlight;
            btnEliminarColeccion.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            btnEliminarColeccion.FlatStyle = FlatStyle.Flat;
            btnEliminarColeccion.Location = new Point(769, 18);
            btnEliminarColeccion.Name = "btnEliminarColeccion";
            btnEliminarColeccion.Size = new Size(217, 30);
            btnEliminarColeccion.TabIndex = 1;
            btnEliminarColeccion.Text = "Delete set";
            btnEliminarColeccion.UseVisualStyleBackColor = false;
            btnEliminarColeccion.Click += btnEliminarColeccion_Click;
            // 
            // lstPalabras
            // 
            lstPalabras.Anchor = AnchorStyles.None;
            lstPalabras.FormattingEnabled = true;
            lstPalabras.Location = new Point(111, 9);
            lstPalabras.Name = "lstPalabras";
            lstPalabras.Size = new Size(520, 464);
            lstPalabras.TabIndex = 2;
            // 
            // btnEliminarPalabra
            // 
            btnEliminarPalabra.Anchor = AnchorStyles.None;
            btnEliminarPalabra.BackColor = SystemColors.ButtonHighlight;
            btnEliminarPalabra.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            btnEliminarPalabra.FlatStyle = FlatStyle.Flat;
            btnEliminarPalabra.Location = new Point(762, 220);
            btnEliminarPalabra.Name = "btnEliminarPalabra";
            btnEliminarPalabra.Size = new Size(265, 42);
            btnEliminarPalabra.TabIndex = 3;
            btnEliminarPalabra.Text = "Delete selected item";
            btnEliminarPalabra.UseVisualStyleBackColor = false;
            btnEliminarPalabra.Click += btnEliminarPalabra_Click;
            // 
            // btnExtraer
            // 
            btnExtraer.Anchor = AnchorStyles.None;
            btnExtraer.BackColor = SystemColors.ButtonHighlight;
            btnExtraer.FlatStyle = FlatStyle.Flat;
            btnExtraer.Location = new Point(846, 23);
            btnExtraer.Name = "btnExtraer";
            btnExtraer.Size = new Size(148, 46);
            btnExtraer.TabIndex = 4;
            btnExtraer.Text = "Download file";
            btnExtraer.UseVisualStyleBackColor = false;
            btnExtraer.Click += btnExtraer_Click;
            // 
            // btnInsertar
            // 
            btnInsertar.Anchor = AnchorStyles.None;
            btnInsertar.BackColor = SystemColors.ButtonHighlight;
            btnInsertar.FlatStyle = FlatStyle.Flat;
            btnInsertar.Location = new Point(583, 22);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(148, 48);
            btnInsertar.TabIndex = 5;
            btnInsertar.Text = "Upload file";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.None;
            btnVolver.BackColor = SystemColors.ButtonHighlight;
            btnVolver.FlatAppearance.MouseOverBackColor = Color.DarkSeaGreen;
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(63, 25);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(145, 43);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Back";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnVolver, 0, 0);
            tableLayoutPanel1.Controls.Add(btnInsertar, 2, 0);
            tableLayoutPanel1.Controls.Add(btnExtraer, 3, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 608);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(5);
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1057, 93);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(lblAdministrar);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(1057, 59);
            panel1.TabIndex = 8;
            // 
            // lblAdministrar
            // 
            lblAdministrar.Anchor = AnchorStyles.None;
            lblAdministrar.AutoSize = true;
            lblAdministrar.Font = new Font("Gill Sans MT", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAdministrar.Location = new Point(418, 9);
            lblAdministrar.Name = "lblAdministrar";
            lblAdministrar.Size = new Size(70, 39);
            lblAdministrar.TabIndex = 0;
            lblAdministrar.Text = "Edit";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.Controls.Add(lblIndicaciones, 0, 0);
            tableLayoutPanel2.Controls.Add(btnEliminarColeccion, 2, 0);
            tableLayoutPanel2.Controls.Add(cboSeleccionarColeccion, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(0, 59);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Padding = new Padding(5);
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(1057, 66);
            tableLayoutPanel2.TabIndex = 9;
            // 
            // lblIndicaciones
            // 
            lblIndicaciones.Anchor = AnchorStyles.None;
            lblIndicaciones.AutoSize = true;
            lblIndicaciones.Location = new Point(118, 23);
            lblIndicaciones.Name = "lblIndicaciones";
            lblIndicaciones.Size = new Size(123, 20);
            lblIndicaciones.TabIndex = 10;
            lblIndicaciones.Text = "Select set to edit.";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = SystemColors.GradientInactiveCaption;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel3.Controls.Add(lstPalabras, 0, 0);
            tableLayoutPanel3.Controls.Add(btnEliminarPalabra, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 125);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.Padding = new Padding(5);
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(1057, 483);
            tableLayoutPanel3.TabIndex = 10;
            // 
            // Editar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1057, 701);
            Controls.Add(tableLayoutPanel3);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(panel1);
            Controls.Add(tableLayoutPanel1);
            Name = "Editar";
            Text = "Edición";
            Load += Editar_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboSeleccionarColeccion;
        private Button btnEliminarColeccion;
        private ListBox lstPalabras;
        private Button btnEliminarPalabra;
        private Button btnExtraer;
        private Button btnInsertar;
        private Button btnVolver;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Label lblAdministrar;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblIndicaciones;
        private TableLayoutPanel tableLayoutPanel3;
    }
}