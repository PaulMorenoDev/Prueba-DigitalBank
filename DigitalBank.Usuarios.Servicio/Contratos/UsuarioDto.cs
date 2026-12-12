using System;
using System.Runtime.Serialization;

namespace DigitalBank.Usuarios.Servicio.Contratos
{
    [DataContract]
    public class UsuarioDto
    {
        [DataMember]
        public int Id { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public DateTime FechaNacimiento { get; set; }

        /// <summary>'M' o 'F'.</summary>
        [DataMember]
        public string Sexo { get; set; }
    }
}
