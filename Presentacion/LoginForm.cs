using Datos.Repositories;
using Entidades.Models;

namespace Presentacion;

public partial class LoginForm : Form
{
    private readonly LoginRepository loginRepository = new LoginRepository();

    public LoginForm()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        Usuario usuario = loginRepository.ValidarLogin(
            txtUsername.Text,
            txtPassword.Text
        );

        if (usuario != null)
        {
            MessageBox.Show("Bienvenido " + usuario.Rol);

            if (usuario.Rol == "Administrador")
            {
                MenuForm menu = new MenuForm();
                menu.Show();
                this.Hide();
            }
            else
            {
                AsignacionForm form = new AsignacionForm();
                form.Show();
                this.Hide();
            }
        }
        else
        {
            MessageBox.Show("Credenciales incorrectas");
        }
    }
}