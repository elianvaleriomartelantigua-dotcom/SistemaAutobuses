using Datos.Repositories;
using System.Data;

namespace Presentacion;

public partial class AsignacionForm : Form
{
    private readonly AsignacionRepository repository = new AsignacionRepository();

    public AsignacionForm()
    {
        InitializeComponent();
        CargarDatos();
    }

    private void CargarDatos()
    {
        DataTable choferes = repository.ObtenerChoferesDisponibles();
        cmbChofer.DataSource = choferes;
        cmbChofer.DisplayMember = "Nombre";
        cmbChofer.ValueMember = "Id";

        DataTable autobuses = repository.ObtenerAutobusesDisponibles();
        cmbAutobus.DataSource = autobuses;
        cmbAutobus.DisplayMember = "Marca";
        cmbAutobus.ValueMember = "Id";

        DataTable rutas = repository.ObtenerRutasDisponibles();
        cmbRuta.DataSource = rutas;
        cmbRuta.DisplayMember = "NombreRuta";
        cmbRuta.ValueMember = "Id";
    }

    private void btnAsignar_Click(object sender, EventArgs e)
    {
        int choferId = Convert.ToInt32(cmbChofer.SelectedValue);
        int autobusId = Convert.ToInt32(cmbAutobus.SelectedValue);
        int rutaId = Convert.ToInt32(cmbRuta.SelectedValue);

        repository.Asignar(choferId, autobusId, rutaId);

        MessageBox.Show("Asignación realizada correctamente");

        CargarDatos();
    }
}