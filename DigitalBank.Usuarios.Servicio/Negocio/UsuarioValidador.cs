using System;
using System.Collections.Generic;
using System.ServiceModel;
using DigitalBank.Usuarios.Servicio.Contratos;

namespace DigitalBank.Usuarios.Servicio.Negocio
{
    /// <summary>Reglas de negocio del usuario. Lanza FaultException con todos los errores juntos.</summary>
    public static class UsuarioValidador
    {
        private static readonly HashSet<string> SexosValidos = new HashSet<string> { "M", "F" }; // Tal vez convenga manejar numeros y en BD.

        public static void Validar(UsuarioDto usuario, bool esNuevo)
        {
            if (usuario == null)
                throw new FaultException("Debe enviar los datos del usuario.");

            var errores = new List<string>();

            if (!esNuevo && usuario.Id <= 0)
                errores.Add("El Id del usuario no es válido.");

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                errores.Add("El nombre es obligatorio.");
            else if (usuario.Nombre.Trim().Length > 100)
                errores.Add("El nombre no puede superar 100 caracteres.");

            if (usuario.FechaNacimiento.Date > DateTime.Today)
                errores.Add("La fecha de nacimiento no puede ser futura.");
            else if (usuario.FechaNacimiento.Year < 1900)
                errores.Add("La fecha de nacimiento no es válida.");

            var sexo = (usuario.Sexo ?? string.Empty).Trim().ToUpperInvariant();
            if (!SexosValidos.Contains(sexo))
                errores.Add("El sexo debe ser M o F.");

            if (errores.Count > 0)
                throw new FaultException(string.Join(" ", errores));
        }
    }
}
