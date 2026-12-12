<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UsuarioConsulta.aspx.cs" Inherits="DigitalBank.Usuarios.Web.UsuarioConsulta" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>Usuario consulta</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server" class="container py-4">
        <nav class="mb-3">
            <a href="Usuario.aspx">Nuevo usuario</a> | <a href="UsuarioConsulta.aspx">Consultar usuarios</a>
        </nav>

        <h1 class="h3 mb-3">Usuarios registrados</h1>
        <asp:Label ID="lblMensaje" runat="server" Visible="false" />

        <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false" DataKeyNames="Id"
            CssClass="table table-striped table-bordered bg-white" GridLines="None"
            OnRowCommand="gvUsuarios_RowCommand"
            EmptyDataText="No hay usuarios registrados.">
            <Columns>
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="FechaNacimiento" HeaderText="Fecha de nacimiento" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Sexo">
                    <ItemTemplate><%# (string)Eval("Sexo") == "M" ? "Masculino" : "Femenino" %></ItemTemplate>
                </asp:TemplateField>
                <asp:HyperLinkField Text="Modificar" HeaderText="Acciones"
                    DataNavigateUrlFields="Id" DataNavigateUrlFormatString="Usuario.aspx?id={0}"
                    ControlStyle-CssClass="btn btn-sm btn-outline-primary" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton runat="server" Text="Eliminar" CommandName="Eliminar"
                            CommandArgument='<%# Eval("Id") %>' CausesValidation="false"
                            CssClass="btn btn-sm btn-outline-danger"
                            OnClientClick="return confirm('¿Seguro que desea eliminar este usuario?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
