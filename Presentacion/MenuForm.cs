namespace Presentacion;

public partial class MenuForm : Form
{
    public MenuForm()
    {
        InitializeComponent();
    }

    private void btnChoferes_Click(object sender, EventArgs e)
    {
        ChoferForm form = new ChoferForm();
        form.Show();
    }

    private void btnAutobuses_Click(object sender, EventArgs e)
    {
        AutobusForm form = new AutobusForm();
        form.Show();
    }

    private void btnRutas_Click(object sender, EventArgs e)
    {
        RutaForm form = new RutaForm();
        form.Show();
    }

    private void btnAsignacion_Click(object sender, EventArgs e)
    {
        AsignacionForm form = new AsignacionForm();
        form.Show();
    }
}