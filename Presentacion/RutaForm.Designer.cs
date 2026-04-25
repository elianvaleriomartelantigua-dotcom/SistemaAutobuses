namespace Presentacion
{
    partial class RutaForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblNombreRuta;
        private System.Windows.Forms.TextBox txtNombreRuta;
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
            lblNombreRuta = new Label();
            txtNombreRuta = new TextBox();
            btnGuardar = new Button();

            // Label
            lblNombreRuta.Text = "Nombre de Ruta";
            lblNombreRuta.Location = new Point(30, 40);

            // TextBox
            txtNombreRuta.Name = "txtNombreRuta";
            txtNombreRuta.Location = new Point(160, 40);
            txtNombreRuta.Size = new Size(200, 23);

            // Button
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(160, 100);
            btnGuardar.Size = new Size(100, 35);
            btnGuardar.Click += btnGuardar_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 200);

            Controls.Add(lblNombreRuta);
            Controls.Add(txtNombreRuta);
            Controls.Add(btnGuardar);

            Name = "RutaForm";
            Text = "Registro de Rutas";
        }
    }
}