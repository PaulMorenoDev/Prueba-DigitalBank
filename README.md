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
| [BD-DGBK-Prueba](BD-DGBK-Prueba/) | Proyecto SQL con el esquema en `dbo/` y scripts de instalación manual en `Scripts/` |
| `DigitalBank.Usuarios.Servicio/` | Contrato WCF (`IUsuarioService`), implementación, reglas de negocio y acceso a datos |
| `DigitalBank.Usuarios.Web/` | Página **usuario** (`Usuario.aspx`) y página **usuario consulta** (`UsuarioConsulta.aspx`) |

## Requisitos

- Visual Studio 2022 con la carga de trabajo "ASP.NET y desarrollo web" y el componente "Windows Communication Foundation".
- .NET Framework 4.8.
- SQL Server 2016 SP1 o superior (LocalDB o SQL Express sirven).

## Cómo ejecutar

Abrir [Prueba-DigitalBank.sln](Prueba-DigitalBank.sln) en Visual Studio. Incluye el servicio WCF y la aplicación Web Forms. Para preparar la base de datos con los scripts basta con tener acceso a SQL Server.

Para trabajar también con el proyecto SQL, abrir [Prueba-DigitalBank.slnx](Prueba-DigitalBank.slnx) en una instalación compatible con ese formato y con proyectos SQL de tipo SDK.

1. Conectarse a SQL Server en SSMS o VS Code y ejecutar los archivos de [Scripts](BD-DGBK-Prueba/Scripts/) en orden, en la misma instancia. El perfil local y el servicio usan `localhost` con autenticación de Windows.
   - [01_CrearBaseDatos.sql](BD-DGBK-Prueba/Scripts/01_CrearBaseDatos.sql) crea `DigitalBankPrueba` si no existe.
   - [02_TablaUsuario.sql](BD-DGBK-Prueba/Scripts/02_TablaUsuario.sql) crea la tabla `dbo.Usuario`.
   - [03_usp_Usuario_CRUD.sql](BD-DGBK-Prueba/Scripts/03_usp_Usuario_CRUD.sql) crea o actualiza el procedimiento CRUD.
   - [04_DatosPrueba.sql](BD-DGBK-Prueba/Scripts/04_DatosPrueba.sql) es opcional. Cada ejecución agrega dos usuarios y muestra la lista.

   Si ya se publicó el esquema con el proyecto SQL, se pueden omitir los pasos 01 a 03. Los scripts manuales quedan fuera de la compilación y la publicación.
2. En `DigitalBank.Usuarios.Servicio/Web.config` revisar la cadena de conexión `DigitalBankDb`.
3. Clic derecho en la solución > Propiedades > Proyectos de inicio múltiples: iniciar **Servicio** y **Web**.
4. F5. Abrir `Usuario.aspx` para registrar y `UsuarioConsulta.aspx` para ver, modificar y eliminar.

Si la URL del servicio cambia, en el proyecto Web: `Connected Services > UsuarioServiceRef > Update Service Reference`.

## Decisiones

- **Id en la tabla:** la prueba pide Nombre, Fecha de nacimiento y Sexo; se agrega `Id INT IDENTITY` como llave primaria para poder modificar y eliminar cada registro sin ambigüedad.
- **Nombre `NVARCHAR(100)`:** admite tildes y ñ. **Sexo `CHAR(1)`** con restricción `CHECK ('M','F')`.
- **Un solo procedimiento almacenado** (`usp_Usuario_CRUD`) con parámetro `@Accion` (`C`, `R`, `U`, `D`), como pide el enunciado.
- **Validaciones en dos niveles:** en la página (campos obligatorios) y en el servicio WCF (reglas de negocio: longitud, fecha no futura, sexo válido). El servicio no confía en el cliente.
- **Errores controlados:** el servicio responde con `FaultException` y mensajes legibles; no expone detalles de SQL.
- **Proxy WCF bien cerrado:** `ClienteUsuarios.Ejecutar` hace `Close` o `Abort` según el resultado.
- **Sin SQL concatenado:** todo pasa por parámetros tipados al procedimiento.
