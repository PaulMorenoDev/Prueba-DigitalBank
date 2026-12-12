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
| `Database/` | Scripts en orden: base de datos, tabla, procedimiento CRUD, datos de prueba |
| `DigitalBank.Usuarios.Servicio/` | Contrato WCF (`IUsuarioService`), implementación, reglas de negocio y acceso a datos |
| `DigitalBank.Usuarios.Web/` | Página **usuario** (`Usuario.aspx`) y página **usuario consulta** (`UsuarioConsulta.aspx`) |

## Requisitos

- Visual Studio 2022 con la carga de trabajo "ASP.NET y desarrollo web" y el componente "Windows Communication Foundation".
- .NET Framework 4.8.
- SQL Server 2016 SP1 o superior (LocalDB o SQL Express sirven).

## Cómo ejecutar

1. Ejecutar en orden los scripts de `Database/` (01 a 04).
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
