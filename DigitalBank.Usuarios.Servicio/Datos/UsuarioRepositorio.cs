using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using DigitalBank.Usuarios.Servicio.Contratos;

namespace DigitalBank.Usuarios.Servicio.Datos
{
    /// <summary>Acceso a datos con ADO.NET contra el procedimiento dbo.usp_Usuario_CRUD.</summary>
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        #region Configuración y constructores
        private const string Procedimiento = "dbo.usp_Usuario_CRUD";
        private readonly string _cadenaConexion;

        public UsuarioRepositorio()
            : this(ConfigurationManager.ConnectionStrings["DigitalBankDb"].ConnectionString) { }

        public UsuarioRepositorio(string cadenaConexion)
        {
            _cadenaConexion = cadenaConexion;
        }
        #endregion

        #region CRUD
        public int Agregar(UsuarioDto u)
        {
            using (var cn = new SqlConnection(_cadenaConexion))
            using (var cmd = CrearComando(cn, "C"))
            {
                AgregarDatos(cmd, u);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public bool Modificar(UsuarioDto u)
        {
            using (var cn = new SqlConnection(_cadenaConexion))
            using (var cmd = CrearComando(cn, "U"))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = u.Id;
                AgregarDatos(cmd, u);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public List<UsuarioDto> Consultar(int? id)
        {
            var lista = new List<UsuarioDto>();

            using (var cn = new SqlConnection(_cadenaConexion))
            using (var cmd = CrearComando(cn, "R"))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = (object)id ?? DBNull.Value;
                cn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new UsuarioDto
                        {
                            Id = dr.GetInt32(dr.GetOrdinal("Id")),
                            Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                            FechaNacimiento = dr.GetDateTime(dr.GetOrdinal("FechaNacimiento")),
                            Sexo = dr.GetString(dr.GetOrdinal("Sexo"))
                        });
                    }
                }
            }

            return lista;
        }

        public bool Eliminar(int id)
        {
            using (var cn = new SqlConnection(_cadenaConexion))
            using (var cmd = CrearComando(cn, "D"))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }
        #endregion

        #region Helpers
        private static SqlCommand CrearComando(SqlConnection cn, string accion)
        {
            var cmd = new SqlCommand(Procedimiento, cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Accion", SqlDbType.Char, 1).Value = accion;
            return cmd;
        }

        private static void AgregarDatos(SqlCommand cmd, UsuarioDto u)
        {
            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = u.Nombre;
            cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = u.FechaNacimiento.Date;
            cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = u.Sexo;
        }
        #endregion
    }
}
