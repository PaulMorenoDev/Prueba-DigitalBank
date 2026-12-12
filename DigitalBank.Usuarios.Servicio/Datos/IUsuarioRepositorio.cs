using System.Collections.Generic;
using DigitalBank.Usuarios.Servicio.Contratos;

namespace DigitalBank.Usuarios.Servicio.Datos
{
    public interface IUsuarioRepositorio
    {
        int Agregar(UsuarioDto usuario);
        bool Modificar(UsuarioDto usuario);

        /// <summary>Devuelve todos los usuarios si el identificador es nulo.</summary>
        List<UsuarioDto> Consultar(int? id);
        bool Eliminar(int id);
    }
}
