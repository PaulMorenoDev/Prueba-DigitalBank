using System;
using System.ServiceModel;
using DigitalBank.Usuarios.Web.UsuarioServiceRef;

namespace DigitalBank.Usuarios.Web.Servicios
{
    /// <summary>
    /// Envuelve el proxy WCF para cerrarlo siempre bien (Close si todo salió bien, Abort si falló).
    /// "UsuarioServiceRef" es el namespace que se elige al hacer Add Service Reference.
    /// </summary>
    public static class ClienteUsuarios
    {
        public static T Ejecutar<T>(Func<UsuarioServiceClient, T> accion)
        {
            var cliente = new UsuarioServiceClient();
            try
            {
                var resultado = accion(cliente);
                cliente.Close();
                return resultado;
            }
            catch
            {
                cliente.Abort();
                throw;
            }
        }

        /// <summary>Mensaje legible para mostrar en pantalla.</summary>
        public static string MensajeError(Exception ex)
        {
            if (ex is FaultException)
                return ex.Message;

            if (ex is CommunicationException || ex is TimeoutException)
                return "No fue posible comunicarse con el servicio. Intente de nuevo.";

            return "Ocurrió un error inesperado.";
        }
    }
}
