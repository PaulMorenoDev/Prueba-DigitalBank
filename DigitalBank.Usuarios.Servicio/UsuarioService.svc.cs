using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.ServiceModel;
using DigitalBank.Usuarios.Servicio.Contratos;
using DigitalBank.Usuarios.Servicio.Datos;
using DigitalBank.Usuarios.Servicio.Negocio;

namespace DigitalBank.Usuarios.Servicio
{
    /// <summary>
    /// Capa de negocio expuesta como servicio WCF.
    /// La conexión a la base de datos se hace desde aquí (cadena "DigitalBankDb" en el Web.config del servicio).
    /// </summary>
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepositorio _repositorio;

        public UsuarioService() : this(new UsuarioRepositorio()) { }

        public UsuarioService(IUsuarioRepositorio repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        public int Agregar(UsuarioDto usuario)
        {
            UsuarioValidador.Validar(usuario, esNuevo: true);
            return Ejecutar(() => _repositorio.Agregar(Normalizar(usuario)));
        }

        public bool Modificar(UsuarioDto usuario)
        {
            UsuarioValidador.Validar(usuario, esNuevo: false);
            return Ejecutar(() => _repositorio.Modificar(Normalizar(usuario)));
        }

        public List<UsuarioDto> Consultar(int? id)
        {
            return Ejecutar(() => _repositorio.Consultar(id));
        }

        public bool Eliminar(int id)
        {
            if (id <= 0)
                throw new FaultException("El Id del usuario no es válido.");

            return Ejecutar(() => _repositorio.Eliminar(id));
        }

        private static UsuarioDto Normalizar(UsuarioDto u)
        {
            return new UsuarioDto
            {
                Id = u.Id,
                Nombre = u.Nombre.Trim(),
                FechaNacimiento = u.FechaNacimiento.Date,
                Sexo = u.Sexo.Trim().ToUpperInvariant()
            };
        }

        // No se exponen detalles de SQL al cliente: se devuelve un mensaje controlado.
        private static T Ejecutar<T>(Func<T> accion)
        {
            try
            {
                return accion();
            }
            catch (SqlException)
            {
                // Aquí se puede registrar el error (log) antes de responder.
                throw new FaultException("No fue posible completar la operación en la base de datos.");
            }
        }
    }
}
