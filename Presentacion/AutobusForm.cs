using Negocio.Services;
using Entidades.Models;

namespace Presentacion;

public partial class AutobusForm : Form
{
    private readonly AutobusService autobusService = new AutobusService();

    public AutobusForm()
    {
        InitializeComponent();
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        Autobus autobus = new Autobus
        {
            Marca = txtMarca.Text,
            Modelo = txtModelo.Text,
            Placa = txtPlaca.Text,
            Color = txtColor.Text,
            Año = Convert.ToInt32(txtAño.Text)
        };

        autobusService.Guardar(autobus);

        MessageBox.Show("Autobús guardado correctamente");
    }
}