namespace Presentacion
{
    partial class AsignacionForm
    {
        private System.ComponentModel.IContainer components = null;

        private ComboBox cmbChofer;
        private ComboBox cmbAutobus;
        private ComboBox cmbRuta;

        private Label lblChofer;
        private Label lblAutobus;
        private Label lblRuta;

        private Button btnAsignar;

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
            cmbChofer = new ComboBox();
            cmbAutobus = new ComboBox();
            cmbRuta = new ComboBox();

            lblChofer = new Label();
            lblAutobus = new Label();
            lblRuta = new Label();

            btnAsignar = new Button();

            // Chofer
            lblChofer.Text = "Chofer";
            lblChofer.Location = new Point(30, 40);

            cmbChofer.Location = new Point(150, 40);
            cmbChofer.Size = new Size(200, 23);

            // Autobús
            lblAutobus.Text = "Autobús";
            lblAutobus.Location = new Point(30, 100);

            cmbAutobus.Location = new Point(150, 100);
            cmbAutobus.Size = new Size(200, 23);

            // Ruta
            lblRuta.Text = "Ruta";
            lblRuta.Location = new Point(30, 160);

            cmbRuta.Location = new Point(150, 160);
            cmbRuta.Size = new Size(200, 23);

            // Botón
            btnAsignar.Text = "Asignar";
            btnAsignar.Location = new Point(150, 230);
            btnAsignar.Size = new Size(100, 35);
            btnAsignar.Click += btnAsignar_Click;

            // Form
            ClientSize = new Size(420, 320);

            Controls.Add(lblChofer);
            Controls.Add(cmbChofer);

            Controls.Add(lblAutobus);
            Controls.Add(cmbAutobus);

            Controls.Add(lblRuta);
            Controls.Add(cmbRuta);

            Controls.Add(btnAsignar);

            Name = "AsignacionForm";
            Text = "Asignación";
        }
    }
}