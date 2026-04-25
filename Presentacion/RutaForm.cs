using Negocio.Services;
using Entidades.Models;

namespace Presentacion;

public partial class RutaForm : Form
{
    private readonly RutaService rutaService = new RutaService();

    public RutaForm()
    {
        InitializeComponent();
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        Ruta ruta = new Ruta
        {
            NombreRuta = txtNombreRuta.Text
        };

        rutaService.Guardar(ruta);

        MessageBox.Show("Ruta guardada correctamente");
    }
}