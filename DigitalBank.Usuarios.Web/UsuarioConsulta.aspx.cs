using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using DigitalBank.Usuarios.Web.Servicios;

namespace DigitalBank.Usuarios.Web
{
    public partial class UsuarioConsulta : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (Request.QueryString["ok"] == "editado")
                MostrarMensaje("Usuario modificado correctamente.", esError: false);

            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                gvUsuarios.DataSource = ClienteUsuarios.Ejecutar(c => c.Consultar(null));
                gvUsuarios.DataBind();
            }
            catch (Exception ex)
            {
                MostrarMensaje(ClienteUsuarios.MensajeError(ex), esError: true);
            }
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar") return;

            try
            {
                var id = Convert.ToInt32(e.CommandArgument);
                var eliminado = ClienteUsuarios.Ejecutar(c => c.Eliminar(id));
                MostrarMensaje(eliminado ? "Usuario eliminado." : "El usuario ya no existe.", esError: !eliminado);
            }
            catch (Exception ex)
            {
                MostrarMensaje(ClienteUsuarios.MensajeError(ex), esError: true);
            }

            CargarGrilla();
        }

        private void MostrarMensaje(string texto, bool esError)
        {
            lblMensaje.Text = Server.HtmlEncode(texto);
            lblMensaje.CssClass = esError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMensaje.Visible = true;
        }
    }
}
