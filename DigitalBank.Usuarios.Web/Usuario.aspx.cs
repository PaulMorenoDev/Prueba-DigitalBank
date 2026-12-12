using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using DigitalBank.Usuarios.Web.Servicios;
using DigitalBank.Usuarios.Web.UsuarioServiceRef;

namespace DigitalBank.Usuarios.Web
{
    public partial class Usuario : Page
    {
        private const string FormatoFecha = "yyyy-MM-dd"; // formato que usa <input type="date">

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            txtFechaNacimiento.Attributes["max"] = DateTime.Today.ToString(FormatoFecha);

            if (int.TryParse(Request.QueryString["id"], out var id) && id > 0)
                CargarUsuario(id);

            if (Request.QueryString["ok"] == "1")
                MostrarMensaje("Usuario guardado correctamente.", esError: false);
        }

        private void CargarUsuario(int id)
        {
            try
            {
                var usuario = ClienteUsuarios.Ejecutar(c => c.Consultar(id)).FirstOrDefault();
                if (usuario == null)
                {
                    MostrarMensaje("El usuario no existe.", esError: true);
                    btnGuardar.Enabled = false;
                    return;
                }

                litTitulo.Text = "Modificar usuario";
                hfId.Value = usuario.Id.ToString(CultureInfo.InvariantCulture);
                txtNombre.Text = usuario.Nombre;
                txtFechaNacimiento.Text = usuario.FechaNacimiento.ToString(FormatoFecha);
                ddlSexo.SelectedValue = usuario.Sexo;
            }
            catch (Exception ex)
            {
                MostrarMensaje(ClienteUsuarios.MensajeError(ex), esError: true);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            if (!DateTime.TryParseExact(txtFechaNacimiento.Text, FormatoFecha,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
            {
                MostrarMensaje("La fecha de nacimiento no es válida.", esError: true);
                return;
            }

            var dto = new UsuarioDto
            {
                Id = int.TryParse(hfId.Value, out var id) ? id : 0,
                Nombre = txtNombre.Text,
                FechaNacimiento = fecha,
                Sexo = ddlSexo.SelectedValue
            };

            try
            {
                if (dto.Id > 0)
                {
                    var actualizado = ClienteUsuarios.Ejecutar(c => c.Modificar(dto));
                    if (!actualizado)
                    {
                        MostrarMensaje("El usuario ya no existe.", esError: true);
                        return;
                    }
                    Response.Redirect("UsuarioConsulta.aspx?ok=editado", false);
                }
                else
                {
                    ClienteUsuarios.Ejecutar(c => c.Agregar(dto));
                    // PRG: evita que un F5 vuelva a insertar el registro
                    Response.Redirect("Usuario.aspx?ok=1", false);
                }
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                MostrarMensaje(ClienteUsuarios.MensajeError(ex), esError: true);
            }
        }

        private void MostrarMensaje(string texto, bool esError)
        {
            lblMensaje.Text = Server.HtmlEncode(texto);
            lblMensaje.CssClass = esError ? "alert alert-danger d-block" : "alert alert-success d-block";
            lblMensaje.Visible = true;
        }
    }
}
