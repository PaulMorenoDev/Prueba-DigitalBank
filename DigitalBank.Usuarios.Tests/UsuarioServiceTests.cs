using System;
using System.Collections.Generic;
using System.ServiceModel;
using DigitalBank.Usuarios.Servicio;
using DigitalBank.Usuarios.Servicio.Contratos;
using DigitalBank.Usuarios.Servicio.Datos;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DigitalBank.Usuarios.Tests
{
    [TestClass]
    public class UsuarioServiceTests
    {
        [TestMethod]
        public void Agregar_NombreEnBlanco_RechazaSinGuardar()
        {
            var repositorio = new RepositorioEspia();
            var servicio = new UsuarioService(repositorio);
            var usuario = new UsuarioDto
            {
                Nombre = "   ",
                FechaNacimiento = new DateTime(1995, 3, 14),
                Sexo = "F"
            };

            var error = Assert.ThrowsException<FaultException>(() => servicio.Agregar(usuario));

            StringAssert.Contains(error.Message, "nombre es obligatorio");
            Assert.AreEqual(0, repositorio.LlamadasAgregar);
        }

        [TestMethod]
        public void Agregar_DatosValidos_NormalizaGuardaUnaVezYDevuelveId()
        {
            var repositorio = new RepositorioEspia();
            var servicio = new UsuarioService(repositorio);
            var usuario = new UsuarioDto
            {
                Nombre = "  Ana María  ",
                FechaNacimiento = new DateTime(1995, 3, 14, 10, 30, 0),
                Sexo = " f "
            };

            int id = servicio.Agregar(usuario);

            Assert.AreEqual(42, id);
            Assert.AreEqual(1, repositorio.LlamadasAgregar);
            Assert.AreEqual("Ana María", repositorio.Guardado.Nombre);
            Assert.AreEqual("F", repositorio.Guardado.Sexo);
            Assert.AreEqual(new DateTime(1995, 3, 14), repositorio.Guardado.FechaNacimiento);
        }

        private sealed class RepositorioEspia : IUsuarioRepositorio
        {
            public int LlamadasAgregar { get; private set; }
            public UsuarioDto Guardado { get; private set; }

            public int Agregar(UsuarioDto usuario)
            {
                LlamadasAgregar++;
                Guardado = usuario;
                return 42;
            }

            public bool Modificar(UsuarioDto usuario) => throw new NotSupportedException();
            public List<UsuarioDto> Consultar(int? id) => throw new NotSupportedException();
            public bool Eliminar(int id) => throw new NotSupportedException();
        }
    }
}
