using Negocio.Services;
using Entidades.Models;

namespace Presentacion;

public partial class ChoferForm : Form
{
    private readonly ChoferService choferService = new ChoferService();

    public ChoferForm()
    {
        InitializeComponent();
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
        Chofer chofer = new Chofer
        {
            Nombre = txtNombre.Text,
            Apellido = txtApellido.Text,
            FechaNacimiento = dtpFechaNacimiento.Value,
            Cedula = txtCedula.Text
        };

        choferService.Guardar(chofer);

        MessageBox.Show("Chofer guardado correctamente");
    }
}