using System;
using System.ServiceModel;
using DigitalBank.Usuarios.Servicio.Contratos;
using DigitalBank.Usuarios.Servicio.Negocio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DigitalBank.Usuarios.Tests
{
    [TestClass]
    public class UsuarioValidadorTests
    {
        private static UsuarioDto UsuarioValido() => new UsuarioDto
        {
            Nombre = "Ana",
            FechaNacimiento = new DateTime(1995, 3, 14),
            Sexo = "F"
        };

        [TestMethod]
        public void Validar_AltaSinIdConNombreDe100Caracteres_Acepta()
        {
            var usuario = UsuarioValido();
            usuario.Nombre = new string('A', 100);

            UsuarioValidador.Validar(usuario, esNuevo: true);
        }

        [TestMethod]
        public void Validar_NombreDe101Caracteres_Rechaza()
        {
            var usuario = UsuarioValido();
            usuario.Nombre = new string('A', 101);

            var error = Assert.ThrowsException<FaultException>(
                () => UsuarioValidador.Validar(usuario, esNuevo: true));
            StringAssert.Contains(error.Message, "100 caracteres");
        }

        [TestMethod]
        public void Validar_FechaFutura_Rechaza()
        {
            var usuario = UsuarioValido();
            usuario.FechaNacimiento = DateTime.Today.AddDays(1);

            var error = Assert.ThrowsException<FaultException>(
                () => UsuarioValidador.Validar(usuario, esNuevo: true));
            StringAssert.Contains(error.Message, "futura");
        }

        [TestMethod]
        public void Validar_FechaAnteriorA1900_Rechaza()
        {
            var usuario = UsuarioValido();
            usuario.FechaNacimiento = new DateTime(1899, 12, 31);

            Assert.ThrowsException<FaultException>(
                () => UsuarioValidador.Validar(usuario, esNuevo: true));
        }

        [TestMethod]
        public void Validar_SexoFueraDelCatalogo_Rechaza()
        {
            var usuario = UsuarioValido();
            usuario.Sexo = "X";

            Assert.ThrowsException<FaultException>(
                () => UsuarioValidador.Validar(usuario, esNuevo: true));
        }

        [TestMethod]
        public void Validar_ModificacionSinId_Rechaza()
        {
            var usuario = UsuarioValido();

            var error = Assert.ThrowsException<FaultException>(
                () => UsuarioValidador.Validar(usuario, esNuevo: false));
            StringAssert.Contains(error.Message, "Id");
        }
    }
}
