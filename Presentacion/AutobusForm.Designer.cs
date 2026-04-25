namespace Presentacion
{
    partial class AutobusForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblPlaca;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.Label lblAño;

        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.TextBox txtPlaca;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.TextBox txtAño;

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
            lblMarca = new Label();
            lblModelo = new Label();
            lblPlaca = new Label();
            lblColor = new Label();
            lblAño = new Label();

            txtMarca = new TextBox();
            txtModelo = new TextBox();
            txtPlaca = new TextBox();
            txtColor = new TextBox();
            txtAño = new TextBox();

            btnGuardar = new Button();

            // Marca
            lblMarca.Text = "Marca";
            lblMarca.Location = new Point(30, 30);

            txtMarca.Name = "txtMarca";
            txtMarca.Location = new Point(180, 30);
            txtMarca.Size = new Size(200, 23);

            // Modelo
            lblModelo.Text = "Modelo";
            lblModelo.Location = new Point(30, 80);

            txtModelo.Name = "txtModelo";
            txtModelo.Location = new Point(180, 80);
            txtModelo.Size = new Size(200, 23);

            // Placa
            lblPlaca.Text = "Placa";
            lblPlaca.Location = new Point(30, 130);

            txtPlaca.Name = "txtPlaca";
            txtPlaca.Location = new Point(180, 130);
            txtPlaca.Size = new Size(200, 23);

            // Color
            lblColor.Text = "Color";
            lblColor.Location = new Point(30, 180);

            txtColor.Name = "txtColor";
            txtColor.Location = new Point(180, 180);
            txtColor.Size = new Size(200, 23);

            // Año
            lblAño.Text = "Año";
            lblAño.Location = new Point(30, 230);

            txtAño.Name = "txtAño";
            txtAño.Location = new Point(180, 230);
            txtAño.Size = new Size(200, 23);

            // Botón
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new Point(180, 290);
            btnGuardar.Size = new Size(100, 35);
            btnGuardar.Click += btnGuardar_Click;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 380);

            Controls.Add(lblMarca);
            Controls.Add(txtMarca);

            Controls.Add(lblModelo);
            Controls.Add(txtModelo);

            Controls.Add(lblPlaca);
            Controls.Add(txtPlaca);

            Controls.Add(lblColor);
            Controls.Add(txtColor);

            Controls.Add(lblAño);
            Controls.Add(txtAño);

            Controls.Add(btnGuardar);

            Name = "AutobusForm";
            Text = "Registro de Autobuses";
        }
    }
}