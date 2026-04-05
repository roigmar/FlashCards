namespace FlashCards
{
    partial class frmPantallaPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAdministrar = new Button();
            btnEjercicio = new Button();
            btnCerrar = new Button();
            panel1 = new Panel();
            lblTitulo = new Label();
            panel2 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnAdministrar
            // 
            btnAdministrar.Anchor = AnchorStyles.None;
            btnAdministrar.BackColor = Color.White;
            btnAdministrar.FlatAppearance.MouseDownBackColor = Color.White;
            btnAdministrar.FlatAppearance.MouseOverBackColor = Color.Thistle;
            btnAdministrar.FlatStyle = FlatStyle.Flat;
            btnAdministrar.Location = new Point(119, 218);
            btnAdministrar.Name = "btnAdministrar";
            btnAdministrar.Size = new Size(277, 123);
            btnAdministrar.TabIndex = 0;
            btnAdministrar.Text = "Settings";
            btnAdministrar.UseVisualStyleBackColor = false;
            btnAdministrar.Click += btnAdministrar_Click;
            // 
            // btnEjercicio
            // 
            btnEjercicio.Anchor = AnchorStyles.None;
            btnEjercicio.BackColor = SystemColors.ButtonHighlight;
            btnEjercicio.FlatAppearance.MouseDownBackColor = Color.White;
            btnEjercicio.FlatAppearance.MouseOverBackColor = Color.Thistle;
            btnEjercicio.FlatStyle = FlatStyle.Flat;
            btnEjercicio.Location = new Point(612, 218);
            btnEjercicio.Name = "btnEjercicio";
            btnEjercicio.Size = new Size(283, 123);
            btnEjercicio.TabIndex = 1;
            btnEjercicio.Text = "Start";
            btnEjercicio.UseVisualStyleBackColor = false;
            btnEjercicio.Click += btnEjercicio_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.Dock = DockStyle.Bottom;
            btnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Location = new Point(0, 647);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Padding = new Padding(5);
            btnCerrar.Size = new Size(1022, 37);
            btnCerrar.TabIndex = 2;
            btnCerrar.Text = "Exit";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientActiveCaption;
            panel1.Controls.Add(lblTitulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(1022, 78);
            panel1.TabIndex = 3;
            // 
            // lblTitulo
            // 
            lblTitulo.Anchor = AnchorStyles.None;
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Gill Sans MT", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(299, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(339, 61);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "FLASHCARDS";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientInactiveCaption;
            panel2.Controls.Add(tableLayoutPanel1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 78);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(5);
            panel2.Size = new Size(1022, 569);
            panel2.TabIndex = 4;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btnAdministrar, 0, 0);
            tableLayoutPanel1.Controls.Add(btnEjercicio, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(5, 5);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1012, 559);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // frmPantallaPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1022, 684);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnCerrar);
            Name = "frmPantallaPrincipal";
            Text = "Main";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnAdministrar;
        private Button btnEjercicio;
        private Button btnCerrar;
        private Panel panel1;
        private Label lblTitulo;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
