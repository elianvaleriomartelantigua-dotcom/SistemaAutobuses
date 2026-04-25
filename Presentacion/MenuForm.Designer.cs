namespace Presentacion
{
    partial class MenuForm
    {
        private System.ComponentModel.IContainer components = null;

        private Button btnChoferes;
        private Button btnAutobuses;
        private Button btnRutas;
        private Button btnAsignacion;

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
            btnChoferes = new Button();
            btnAutobuses = new Button();
            btnRutas = new Button();
            btnAsignacion = new Button();

            // Botón Choferes
            btnChoferes.Text = "Choferes";
            btnChoferes.Location = new Point(70, 40);
            btnChoferes.Size = new Size(160, 40);
            btnChoferes.Click += btnChoferes_Click;

            // Botón Autobuses
            btnAutobuses.Text = "Autobuses";
            btnAutobuses.Location = new Point(70, 100);
            btnAutobuses.Size = new Size(160, 40);
            btnAutobuses.Click += btnAutobuses_Click;

            // Botón Rutas
            btnRutas.Text = "Rutas";
            btnRutas.Location = new Point(70, 160);
            btnRutas.Size = new Size(160, 40);
            btnRutas.Click += btnRutas_Click;

            // Botón Asignación
            btnAsignacion.Text = "Asignación";
            btnAsignacion.Location = new Point(70, 220);
            btnAsignacion.Size = new Size(160, 40);
            btnAsignacion.Click += btnAsignacion_Click;

            // MenuForm
            ClientSize = new Size(300, 330);

            Controls.Add(btnChoferes);
            Controls.Add(btnAutobuses);
            Controls.Add(btnRutas);
            Controls.Add(btnAsignacion);

            Name = "MenuForm";
            Text = "Menú Principal";
        }
    }
}