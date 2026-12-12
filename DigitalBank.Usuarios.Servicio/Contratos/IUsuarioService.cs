using System.Collections.Generic;
using System.ServiceModel;

namespace DigitalBank.Usuarios.Servicio.Contratos
{
    [ServiceContract]
    public interface IUsuarioService
    {
        /// <summary>Crea un usuario y devuelve su Id.</summary>
        [OperationContract]
        int Agregar(UsuarioDto usuario);

        /// <summary>Actualiza un usuario. Devuelve false si no existe.</summary>
        [OperationContract]
        bool Modificar(UsuarioDto usuario);

        /// <summary>Sin id devuelve todos; con id devuelve solo ese usuario.</summary>
        [OperationContract]
        List<UsuarioDto> Consultar(int? id);

        /// <summary>Elimina un usuario. Devuelve false si no existe.</summary>
        [OperationContract]
        bool Eliminar(int id);
    }
}
