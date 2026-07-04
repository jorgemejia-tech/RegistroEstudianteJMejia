namespace RegistroEstudianteJMejia
{
    partial class frmRegistroEstudiantes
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
            txtCedula = new TextBox();
            lblCedula = new Label();
            lblNombres = new Label();
            txtNombres = new TextBox();
            lblApellidos = new Label();
            txtApellidos = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            lblFechaNacimiento = new Label();
            lblCarrera = new Label();
            cmbCarrera = new ComboBox();
            cmbJornada = new ComboBox();
            lblJornada = new Label();
            btnGrabar = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // txtCedula
            // 
            txtCedula.BackColor = SystemColors.Info;
            txtCedula.Location = new Point(195, 36);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(125, 27);
            txtCedula.TabIndex = 0;
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.Location = new Point(125, 39);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(55, 20);
            lblCedula.TabIndex = 1;
            lblCedula.Text = "Cedula";
            // 
            // lblNombres
            // 
            lblNombres.AutoSize = true;
            lblNombres.Location = new Point(110, 91);
            lblNombres.Name = "lblNombres";
            lblNombres.Size = new Size(70, 20);
            lblNombres.TabIndex = 3;
            lblNombres.Text = "Nombres";
            // 
            // txtNombres
            // 
            txtNombres.BackColor = SystemColors.Info;
            txtNombres.Location = new Point(195, 88);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(125, 27);
            txtNombres.TabIndex = 2;
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.Location = new Point(108, 145);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(72, 20);
            lblApellidos.TabIndex = 5;
            lblApellidos.Text = "Apellidos";
            // 
            // txtApellidos
            // 
            txtApellidos.BackColor = SystemColors.Info;
            txtApellidos.Location = new Point(195, 142);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(125, 27);
            txtApellidos.TabIndex = 4;
            txtApellidos.TextChanged += textBox3_TextChanged;
            // 
            // dtpFechaNacimiento
            // 
            dtpFechaNacimiento.Location = new Point(195, 197);
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Size = new Size(250, 27);
            dtpFechaNacimiento.TabIndex = 6;
            dtpFechaNacimiento.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // lblFechaNacimiento
            // 
            lblFechaNacimiento.AutoSize = true;
            lblFechaNacimiento.Location = new Point(52, 197);
            lblFechaNacimiento.Name = "lblFechaNacimiento";
            lblFechaNacimiento.Size = new Size(128, 20);
            lblFechaNacimiento.TabIndex = 7;
            lblFechaNacimiento.Text = "Fecha Nacimiento";
            // 
            // lblCarrera
            // 
            lblCarrera.AutoSize = true;
            lblCarrera.Location = new Point(123, 249);
            lblCarrera.Name = "lblCarrera";
            lblCarrera.Size = new Size(57, 20);
            lblCarrera.TabIndex = 8;
            lblCarrera.Text = "Carrera";
            // 
            // cmbCarrera
            // 
            cmbCarrera.FormattingEnabled = true;
            cmbCarrera.Items.AddRange(new object[] { "Tecnologia Superior en Accion Pastoral", "Tecnologia Superior en Asistencia Pedagogica", "Tecnologia Superior en Administracion", "Tecnologia Superior en Desarrollo de software" });
            cmbCarrera.Location = new Point(206, 255);
            cmbCarrera.Name = "cmbCarrera";
            cmbCarrera.Size = new Size(187, 28);
            cmbCarrera.TabIndex = 9;
            // 
            // cmbJornada
            // 
            cmbJornada.FormattingEnabled = true;
            cmbJornada.Items.AddRange(new object[] { "Vespertina", "Nocturna" });
            cmbJornada.Location = new Point(206, 303);
            cmbJornada.Name = "cmbJornada";
            cmbJornada.Size = new Size(187, 28);
            cmbJornada.TabIndex = 11;
            // 
            // lblJornada
            // 
            lblJornada.AutoSize = true;
            lblJornada.Location = new Point(123, 297);
            lblJornada.Name = "lblJornada";
            lblJornada.Size = new Size(61, 20);
            lblJornada.TabIndex = 10;
            lblJornada.Text = "Jornada";
            // 
            // btnGrabar
            // 
            btnGrabar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGrabar.ForeColor = Color.Lime;
            btnGrabar.Location = new Point(132, 356);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(94, 29);
            btnGrabar.TabIndex = 12;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.Yellow;
            btnLimpiar.Location = new Point(232, 356);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 13;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalir.Location = new Point(332, 356);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // frmRegistroEstudiantes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGrabar);
            Controls.Add(cmbJornada);
            Controls.Add(lblJornada);
            Controls.Add(cmbCarrera);
            Controls.Add(lblCarrera);
            Controls.Add(lblFechaNacimiento);
            Controls.Add(dtpFechaNacimiento);
            Controls.Add(lblApellidos);
            Controls.Add(txtApellidos);
            Controls.Add(lblNombres);
            Controls.Add(txtNombres);
            Controls.Add(lblCedula);
            Controls.Add(txtCedula);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmRegistroEstudiantes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro Estudiantes";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCedula;
        private Label lblCedula;
        private Label lblNombres;
        private TextBox txtNombres;
        private Label lblApellidos;
        private TextBox txtApellidos;
        private DateTimePicker dtpFechaNacimiento;
        private Label lblFechaNacimiento;
        private Label lblCarrera;
        private ComboBox cmbCarrera;
        private ComboBox cmbJornada;
        private Label lblJornada;
        private Button btnGrabar;
        private Button btnLimpiar;
        private Button btnSalir;
    }
}
