<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuario.aspx.cs" Inherits="DigitalBank.Usuarios.Web.Usuario" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>Usuario</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server" class="container py-4" style="max-width: 560px;">
        <nav class="mb-3">
            <a href="Usuario.aspx">Nuevo usuario</a> | <a href="UsuarioConsulta.aspx">Consultar usuarios</a>
        </nav>

        <h1 class="h3 mb-3"><asp:Literal ID="litTitulo" runat="server" Text="Registrar usuario" /></h1>

        <asp:HiddenField ID="hfId" runat="server" />
        <asp:ValidationSummary ID="vsErrores" runat="server" CssClass="alert alert-danger" />
        <asp:Label ID="lblMensaje" runat="server" Visible="false" />

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtNombre" CssClass="form-label" Text="Nombre" />
            <asp:TextBox ID="txtNombre" runat="server" MaxLength="100" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtNombre"
                ErrorMessage="El nombre es obligatorio." Display="None" />
        </div>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="txtFechaNacimiento" CssClass="form-label" Text="Fecha de nacimiento" />
            <%-- TextMode="Date" muestra el selector de calendario del navegador. Alternativa: control asp:Calendar. --%>
            <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date" CssClass="form-control" />
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFechaNacimiento"
                ErrorMessage="La fecha de nacimiento es obligatoria." Display="None" />
        </div>

        <div class="mb-3">
            <asp:Label runat="server" AssociatedControlID="ddlSexo" CssClass="form-label" Text="Sexo" />
            <asp:DropDownList ID="ddlSexo" runat="server" CssClass="form-select">
                <asp:ListItem Value="" Text="-- Seleccione --" />
                <asp:ListItem Value="M" Text="Masculino" />
                <asp:ListItem Value="F" Text="Femenino" />
            </asp:DropDownList>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlSexo" InitialValue=""
                ErrorMessage="Seleccione el sexo." Display="None" />
        </div>

        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
        <asp:HyperLink runat="server" NavigateUrl="UsuarioConsulta.aspx" CssClass="btn btn-link" Text="Cancelar" />
    </form>
</body>
</html>
