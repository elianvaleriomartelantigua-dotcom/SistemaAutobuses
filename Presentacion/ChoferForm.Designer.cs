namespace Presentacion
{
    partial class ChoferForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.Label lblCedula;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.TextBox txtCedula;

        private System.Windows.Forms.Button btnGuardar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblApellido = new Label();
            lblFechaNacimiento = new Label();
            lblCedula = new Label();

            txtNombre = new TextBox();
            txtApellido = new TextBox();
            dtpFechaNacimiento = new DateTimePicker();
            txtCedula = new TextBox();

            btnGuardar = new Button();

            // lblNombre
            lblNombre.Text = "Nombre";
            lblNombre.Location = new Point(30, 30);

            // txtNombre
            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(180, 30);
            txtNombre.Size = new Size(200, 23);

            // lblApellido
            lblApellido.Text = "Apellido";
            lblApellido.Location = new Point(30, 80);

            // txtApellido
            txtApellido.Name = "txtApellido";
            txtApellido.Location = new Point(180, 80);
            txtApellido.Size = new Size(200, 23);

            // lblFechaNacimiento
            lblFechaNacimiento.Text = "Fecha de Nacimiento";
            lblFechaNacimiento.Location = new Point(30, 130);

            // dtpFechaNacimiento
            dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            dtpFechaNacimiento.Location = new Point(180, 130);
            dtpFechaNacimiento.Size = new Size(200, 23);

            // lblCedula
            lblCedula.Text = "Cédula";
            lblCedula.Location = new Point(30, 180);

            // txtCedula
            txtCedula.Name = "txtCedula";
            txtCedula.Location = new Point(180, 180);
            txtCedula.Size = new Size(200, 23);

            // btnGuardar
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(180, 240);
            btnGuardar.Size = new Size(100, 35);
            btnGuardar.Click += btnGuardar_Click;

            // ChoferForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 330);

            Controls.Add(lblNombre);
            Controls.Add(txtNombre);

            Controls.Add(lblApellido);
            Controls.Add(txtApellido);

            Controls.Add(lblFechaNacimiento);
            Controls.Add(dtpFechaNacimiento);

            Controls.Add(lblCedula);
            Controls.Add(txtCedula);

            Controls.Add(btnGuardar);

            Name = "ChoferForm";
            Text = "Registro de Choferes";
        }
    }
}