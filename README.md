# Prueba técnica – Desarrollador .NET (Grupo Digital Bank)

CRUD de usuarios con arquitectura por capas:

```
[Presentación]  DigitalBank.Usuarios.Web        ASP.NET Web Forms (.NET Framework 4.8)
      │  Service Reference (SOAP)
      ▼
[Negocio]       DigitalBank.Usuarios.Servicio   Servicio WCF: Agregar, Modificar, Consultar, Eliminar
      │  ADO.NET (la conexión a la BD vive en esta capa)
      ▼
[Datos]         SQL Server: tabla dbo.Usuario + procedimiento dbo.usp_Usuario_CRUD
```

## Estructura

| Carpeta | Contenido |
|---|---|
| [docs/sql](docs/sql/) | Scripts para crear la base, la tabla y el procedimiento CRUD y cargar datos de prueba. |
| `DigitalBank.Usuarios.Servicio/` | Contrato WCF (`IUsuarioService`), implementación, reglas de negocio y acceso a datos |
| `DigitalBank.Usuarios.Web/` | Página **usuario** (`Usuario.aspx`) y página **usuario consulta** (`UsuarioConsulta.aspx`) |
| [DigitalBank.Usuarios.Tests](DigitalBank.Usuarios.Tests/) | Pruebas MSTest del validador y del servicio con un repositorio en memoria. |

## Requisitos

- Visual Studio 2022 o 2026 con la carga de trabajo "ASP.NET y desarrollo web" y el componente "Windows Communication Foundation".
- .NET Framework 4.8.
- SQL Server 2016 SP1 o superior (LocalDB o SQL Express sirven).

## Cómo ejecutar

Abrir [Prueba-DigitalBank.sln](Prueba-DigitalBank.sln) y restaurar los paquetes NuGet. Si Visual Studio admite el formato [Prueba-DigitalBank.slnx](Prueba-DigitalBank.slnx), también se puede usar esa solución. Ambas incluyen los mismos tres proyectos y los scripts en la carpeta Database. No se requiere SSDT para compilar.

1. Conectarse a SQL Server en SSMS o VS Code y ejecutar los archivos de [Scripts](docs/sql/) en orden, en la misma instancia. El servicio usa `localhost` con autenticación de Windows.
   - [01_CrearBaseDatos.sql](docs/sql/01_CrearBaseDatos.sql) crea `DigitalBankPrueba` si no existe.
   - [02_TablaUsuario.sql](docs/sql/02_TablaUsuario.sql) crea la tabla `dbo.Usuario`.
   - [03_usp_Usuario_CRUD.sql](docs/sql/03_usp_Usuario_CRUD.sql) crea o actualiza el procedimiento CRUD.
   - [04_DatosPrueba.sql](docs/sql/04_DatosPrueba.sql) es opcional. Cada ejecución agrega dos usuarios y muestra la lista.

2. En [Web.config del servicio](DigitalBank.Usuarios.Servicio/Web.config), comprobar que `DigitalBankDb` apunta a la instancia del paso 1 y a la base `DigitalBankPrueba`. Para SQL Express o LocalDB, ajustar `Data Source` a la instancia correspondiente, por ejemplo `.\SQLEXPRESS` o `(localdb)\MSSQLLocalDB`.
3. En **Propiedades de la solución → Proyectos de inicio múltiples**, seleccionar **Iniciar** para `DigitalBank.Usuarios.Servicio` y `DigitalBank.Usuarios.Web`, en ese orden. Dejar el proyecto de pruebas sin iniciar.
4. Pulsar **F5** y comprobar que abre el [servicio WCF](http://localhost:51482/UsuarioService.svc).

Si cambia la dirección del servicio, actualizar el atributo `address` del endpoint en [Web.config del frontend](DigitalBank.Usuarios.Web/Web.config).

## Comprobación manual del CRUD

Crear un registro de prueba en [Nuevo usuario](http://localhost:51483/Usuario.aspx). En [Consultar usuarios](http://localhost:51483/UsuarioConsulta.aspx), localizarlo, modificar el nombre y recargar la página para comprobar que el cambio persiste. Eliminar ese mismo registro y verificar que desaparece de la lista.

## Pruebas unitarias

Abrir cualquiera de las soluciones en Visual Studio y restaurar los paquetes NuGet.
En **Prueba → Explorador de pruebas**, seleccionar **DigitalBank.Usuarios.Tests** y ejecutar sus pruebas.
Las pruebas llaman directamente al validador y al servicio. Un repositorio de prueba registra los intentos de guardado en memoria, por lo que se pueden ejecutar sin iniciar IIS Express ni preparar SQL Server.

## Decisiones

- **Id en la tabla:** la prueba pide Nombre, Fecha de nacimiento y Sexo; se agrega `Id INT IDENTITY` como llave primaria para poder modificar y eliminar cada registro sin ambigüedad.
- **Nombre `NVARCHAR(100)`:** admite tildes y ñ. **Sexo `CHAR(1)`** con restricción `CHECK ('M','F')`.
- **Un solo procedimiento almacenado** (`usp_Usuario_CRUD`) con parámetro `@Accion` (`C`, `R`, `U`, `D`), como pide el enunciado.
- **Validaciones en dos niveles:** en la página (campos obligatorios) y en el servicio WCF (reglas de negocio: longitud, fecha no futura, sexo válido). El servicio no confía en el cliente.
- **Errores controlados:** el servicio responde con `FaultException` y mensajes legibles; no expone detalles de SQL.
- **Proxy WCF bien cerrado:** `ClienteUsuarios.Ejecutar` hace `Close` o `Abort` según el resultado.
- **Sin SQL concatenado:** todo pasa por parámetros tipados al procedimiento.
