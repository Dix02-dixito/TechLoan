/* ============================================================
   TechLoan - PARTE 1: estructura (SQL Server)
   ============================================================ */
Use master;
Go
If DB_ID('BDTechLoan') Is Null Create Database BDTechLoan;
Go
/* Para empezar de cero (BORRA TODO), quita los comentarios:
Alter Database BDTechLoan Set Single_User With Rollback Immediate;
Drop Database BDTechLoan;
Create Database BDTechLoan;
*/
Use BDTechLoan;
Go

/* ===================== TABLAS ===================== */
Create Table Persona(
    IdPersona int Identity(1,1) Not Null,
    Dni char(8) Not Null,
    Nombres nvarchar(80) Not Null,
    Apellidos nvarchar(80) Not Null,
    CorreoInstitucional nvarchar(120) Not Null,
    TipoPersona tinyint Not Null,          -- 1 Estudiante, 2 Docente, 3 Encargado, 4 Administrador
    Activo bit Not Null Constraint DF_Persona_Activo Default 1,
    Constraint PK_Persona Primary Key (IdPersona),
    Constraint UQ_Persona_Dni Unique (Dni),
    Constraint UQ_Persona_Correo Unique (CorreoInstitucional),
    Constraint CK_Persona_Dni Check (Len(Dni) = 8 And Dni Not Like '%[^0-9]%'),
    Constraint CK_Persona_Tipo Check (TipoPersona Between 1 And 4)
);
Go
Create Table Estudiante(
    IdEstudiante int Identity(1,1) Not Null,
    IdPersona int Not Null,
    CodigoEstudiante nvarchar(20) Not Null,
    ActivoEnPadron bit Not Null Constraint DF_Estudiante_Activo Default 1,
    Constraint PK_Estudiante Primary Key (IdEstudiante),
    Constraint UQ_Estudiante_Persona Unique (IdPersona),
    Constraint UQ_Estudiante_Codigo Unique (CodigoEstudiante),
    Constraint FK_Estudiante_Persona Foreign Key (IdPersona) References Persona(IdPersona)
);
Go
Create Table Docente(
    IdDocente int Identity(1,1) Not Null,
    IdPersona int Not Null,
    CodigoDocente nvarchar(20) Not Null,
    ActivoEnPadron bit Not Null Constraint DF_Docente_Activo Default 1,
    Constraint PK_Docente Primary Key (IdDocente),
    Constraint UQ_Docente_Persona Unique (IdPersona),
    Constraint UQ_Docente_Codigo Unique (CodigoDocente),
    Constraint FK_Docente_Persona Foreign Key (IdPersona) References Persona(IdPersona)
);
Go
Create Table Cuenta(
    IdCuenta int Identity(1,1) Not Null,
    IdPersona int Not Null,
    Rol tinyint Not Null,                  -- 1 Estudiante, 2 Docente, 3 Encargado, 4 Administrador
    Activa bit Not Null Constraint DF_Cuenta_Activa Default 1,
    ContrasenaHash nvarchar(200) Not Null,
    DebeCambiarContrasena bit Not Null Constraint DF_Cuenta_Cambiar Default 0,
    FechaCreacion datetime2 Not Null Constraint DF_Cuenta_Fecha Default SysDateTime(),
    Constraint PK_Cuenta Primary Key (IdCuenta),
    Constraint UQ_Cuenta_Persona Unique (IdPersona),   -- una persona, una sola cuenta (aunque esté inactiva)
    Constraint FK_Cuenta_Persona Foreign Key (IdPersona) References Persona(IdPersona),
    Constraint CK_Cuenta_Rol Check (Rol Between 1 And 4)
);
Go
Create Table CodigoVerificacion(
    IdVerificacion int Identity(1,1) Not Null,
    IdPersona int Not Null,
    Proposito tinyint Not Null,            -- 1 Registro, 2 Recuperación de contraseña
    CodigoHash nvarchar(200) Not Null,
    FechaVencimiento datetime2 Not Null,
    FechaUso datetime2 Null,
    IntentosFallidos tinyint Not Null Constraint DF_CodVer_Intentos Default 0,
    Constraint PK_CodigoVerificacion Primary Key (IdVerificacion),
    Constraint FK_CodVer_Persona Foreign Key (IdPersona) References Persona(IdPersona),
    Constraint CK_CodVer_Proposito Check (Proposito In (1, 2))
);
Go
Create Table Categoria(
    IdCategoria int Identity(1,1) Not Null,
    Nombre nvarchar(50) Not Null,
    Activa bit Not Null Constraint DF_Categoria_Activa Default 1,
    Constraint PK_Categoria Primary Key (IdCategoria),
    Constraint UQ_Categoria_Nombre Unique (Nombre)
);
Go
Create Table ModeloEquipo(
    IdModelo int Identity(1,1) Not Null,
    IdCategoria int Not Null,
    Nombre nvarchar(100) Not Null,
    Marca nvarchar(50) Not Null,
    FotoUrl nvarchar(300) Null,
    Accesorios nvarchar(300) Null,
    Activo bit Not Null Constraint DF_Modelo_Activo Default 1,
    Constraint PK_ModeloEquipo Primary Key (IdModelo),
    Constraint UQ_Modelo_Nombre Unique (Nombre),
    Constraint FK_Modelo_Categoria Foreign Key (IdCategoria) References Categoria(IdCategoria)
);
Go
Create Table Equipo(
    IdEquipo int Identity(1,1) Not Null,
    IdModelo int Not Null,
    CodigoInventario nvarchar(20) Not Null,
    Ubicacion nvarchar(100) Not Null,
    EstadoTecnico tinyint Not Null Constraint DF_Equipo_Estado Default 1,  -- 1 Operativo, 2 Mantenimiento, 3 Baja
    Constraint PK_Equipo Primary Key (IdEquipo),
    Constraint UQ_Equipo_Codigo Unique (CodigoInventario),
    Constraint FK_Equipo_Modelo Foreign Key (IdModelo) References ModeloEquipo(IdModelo),
    Constraint CK_Equipo_Estado Check (EstadoTecnico Between 1 And 3)
);
Go
Create Table Solicitud(
    IdSolicitud int Identity(1,1) Not Null,
    CodigoSolicitud As ('SP' + Right('0000000' + Cast(IdSolicitud As varchar(10)), 7)),  -- ej. SP0000012
    IdSolicitante int Not Null,
    IdModelo int Not Null,
    IdEquipoAsignado int Null,
    Motivo nvarchar(300) Not Null,
    FechaRegistro datetime2 Not Null Constraint DF_Solicitud_Fecha Default SysDateTime(),
    RecojoProgramado datetime2 Not Null,
    DevolucionLimite datetime2 Not Null,
    LugarRecojo nvarchar(100) Null,
    Estado tinyint Not Null Constraint DF_Solicitud_Estado Default 1,
        -- 1 En revisión, 2 Aprobada (esperando recojo), 3 Entregada (préstamo activo),
        -- 4 Devuelta, 5 Rechazada, 6 Cancelada, 7 Reserva anulada   ("Vencido" se calcula, no se guarda)
    MotivoCierre nvarchar(300) Null,       -- motivo de rechazo, cancelación o anulación de reserva
    IdAtendidoPor int Null,                -- Cuenta que aprobó o rechazó
    IdCerradoPor int Null,                 -- Cuenta que cerró el trámite
    Constraint PK_Solicitud Primary Key (IdSolicitud),
    Constraint FK_Solicitud_Solicitante Foreign Key (IdSolicitante) References Persona(IdPersona),
    Constraint FK_Solicitud_Modelo Foreign Key (IdModelo) References ModeloEquipo(IdModelo),
    Constraint FK_Solicitud_Equipo Foreign Key (IdEquipoAsignado) References Equipo(IdEquipo),
    Constraint FK_Solicitud_Atendido Foreign Key (IdAtendidoPor) References Cuenta(IdCuenta),
    Constraint FK_Solicitud_Cerrado Foreign Key (IdCerradoPor) References Cuenta(IdCuenta),
    Constraint CK_Solicitud_Estado Check (Estado Between 1 And 7),
    Constraint CK_Solicitud_Fechas Check (DevolucionLimite > RecojoProgramado
                                          And DevolucionLimite <= DateAdd(Day, 7, RecojoProgramado)),  -- máximo 7 días
    Constraint CK_Solicitud_Unidad Check (Estado Not In (2, 3, 4) Or IdEquipoAsignado Is Not Null)
);
Go
Create Table Prestamo(
    IdPrestamo int Identity(1,1) Not Null,
    IdSolicitud int Not Null,
    FechaEntregaReal datetime2 Not Null,
    CondicionEntrega nvarchar(300) Not Null,
    AccesoriosEntrega nvarchar(300) Null,
    FotoEntregaUrl nvarchar(300) Null,
    IdEntregadoPor int Not Null,
    FechaDevolucionReal datetime2 Null,
    CondicionDevolucion nvarchar(300) Null,
    AccesoriosDevolucion nvarchar(300) Null,
    IdRecibidoPor int Null,
    Constraint PK_Prestamo Primary Key (IdPrestamo),
    Constraint UQ_Prestamo_Solicitud Unique (IdSolicitud),
    Constraint FK_Prestamo_Solicitud Foreign Key (IdSolicitud) References Solicitud(IdSolicitud),
    Constraint FK_Prestamo_Entregado Foreign Key (IdEntregadoPor) References Cuenta(IdCuenta),
    Constraint FK_Prestamo_Recibido Foreign Key (IdRecibidoPor) References Cuenta(IdCuenta)
);
Go
Create Table Incidencia(
    IdIncidencia int Identity(1,1) Not Null,
    IdPrestamo int Not Null,
    Tipo tinyint Not Null,                 -- 1 Atraso, 2 Daño nuevo, 3 Accesorio faltante
    FechaRegistro datetime2 Not Null Constraint DF_Incidencia_Fecha Default SysDateTime(),
    Observacion nvarchar(500) Null,
    FotoUrl nvarchar(300) Null,
    Estado tinyint Not Null Constraint DF_Incidencia_Estado Default 1,   -- 1 Pendiente de revisión, 2 Revisada
    IdRegistradoPor int Not Null,
    IdRevisadoPor int Null,
    FechaRevision datetime2 Null,
    Constraint PK_Incidencia Primary Key (IdIncidencia),
    Constraint FK_Incidencia_Prestamo Foreign Key (IdPrestamo) References Prestamo(IdPrestamo),
    Constraint FK_Incidencia_Registrado Foreign Key (IdRegistradoPor) References Cuenta(IdCuenta),
    Constraint FK_Incidencia_Revisado Foreign Key (IdRevisadoPor) References Cuenta(IdCuenta),
    Constraint CK_Incidencia_Tipo Check (Tipo Between 1 And 3),
    Constraint CK_Incidencia_Estado Check (Estado In (1, 2))
);
Go
Create Table Sancion(
    IdSancion int Identity(1,1) Not Null,
    IdIncidencia int Not Null,
    IdPersona int Not Null,                -- usuario sancionado
    Tipo tinyint Not Null,                 -- 1 Advertencia (no bloquea), 2 Restricción (bloquea hasta FechaFin)
    Motivo nvarchar(300) Not Null,
    FechaInicio datetime2 Not Null Constraint DF_Sancion_Inicio Default SysDateTime(),
    FechaFin datetime2 Null,
    FechaAnulacion datetime2 Null,
    MotivoAnulacion nvarchar(300) Null,
    IdAplicadoPor int Not Null,
    IdAnuladoPor int Null,
    Constraint PK_Sancion Primary Key (IdSancion),
    Constraint FK_Sancion_Incidencia Foreign Key (IdIncidencia) References Incidencia(IdIncidencia),
    Constraint FK_Sancion_Persona Foreign Key (IdPersona) References Persona(IdPersona),
    Constraint FK_Sancion_Aplicado Foreign Key (IdAplicadoPor) References Cuenta(IdCuenta),
    Constraint FK_Sancion_Anulado Foreign Key (IdAnuladoPor) References Cuenta(IdCuenta),
    Constraint CK_Sancion_Tipo Check (Tipo In (1, 2)),
    Constraint CK_Sancion_Fechas Check ((Tipo = 1 Or FechaFin Is Not Null) And (FechaFin Is Null Or FechaFin > FechaInicio)),
    Constraint CK_Sancion_Anulacion Check (FechaAnulacion Is Null Or (IdAnuladoPor Is Not Null And MotivoAnulacion Is Not Null))
);
Go

/* ===================== ÍNDICES ===================== */
Create Index IX_Solicitud_Equipo_Fechas On Solicitud(IdEquipoAsignado, RecojoProgramado, DevolucionLimite) Include (Estado);
Create Index IX_Solicitud_Solicitante On Solicitud(IdSolicitante, Estado);
Create Index IX_Sancion_Persona On Sancion(IdPersona, FechaFin);
Go

/* ===================== FUNCIONES ===================== */
-- Convierte 'SP0000012', 'sp12' o '12' en el IdSolicitud (devuelve NULL si no es un código válido)
Create or Alter Function dbo.fn_IdSolicitudDesdeCodigo(@Codigo nvarchar(20))
Returns int
As
Begin
    Declare @Texto nvarchar(20) = Upper(LTrim(RTrim(@Codigo)));
    If @Texto Like N'SP%' Set @Texto = Substring(@Texto, 3, 20);
    Return Try_Cast(@Texto As int);
End
Go
-- Unidades que están ocupadas en un rango de fechas: reservadas (2) o prestadas (3).
-- Un préstamo sin devolver (3) sigue ocupando la unidad aunque ya haya vencido.
Create or Alter Function dbo.fn_UnidadesOcupadas(@Recojo datetime2, @Limite datetime2)
Returns Table
As Return
(
    Select Distinct IdEquipoAsignado As IdEquipo
    From Solicitud
    Where IdEquipoAsignado Is Not Null
      And Estado In (2, 3)
      And RecojoProgramado < @Limite
      And (DevolucionLimite > @Recojo Or Estado = 3)
);
Go

/* ===================== VISTAS ===================== */
-- Estado actual de cada unidad (Disponible, Reservado, Prestado, En mantenimiento, Dado de baja)
Create or Alter View vw_EstadoUnidad As
Select e.IdEquipo, e.CodigoInventario, e.IdModelo,
    Case When e.EstadoTecnico = 3 Then N'Dado de baja'
         When e.EstadoTecnico = 2 Then N'En mantenimiento'
         When Exists (Select 1 From Solicitud s Where s.IdEquipoAsignado = e.IdEquipo And s.Estado = 3) Then N'Prestado'
         When Exists (Select 1 From Solicitud s Where s.IdEquipoAsignado = e.IdEquipo And s.Estado = 2
                      And s.DevolucionLimite > SysDateTime()) Then N'Reservado'
         Else N'Disponible' End As EstadoActual
From Equipo e;
Go
-- Usuarios que no pueden solicitar: restricción vigente o préstamo vencido sin devolver
Create or Alter View vw_BloqueoUsuario As
Select s.IdPersona, N'Sanción vigente' As Motivo, s.FechaFin As HastaCuando, s.Motivo As Detalle
From Sancion s
Where s.Tipo = 2 And s.FechaAnulacion Is Null And s.FechaFin > SysDateTime()
Union All
Select sol.IdSolicitante, N'Préstamo vencido', Cast(Null As datetime2), N'Debes devolver el equipo ' + e.CodigoInventario
From Solicitud sol
Join Equipo e On e.IdEquipo = sol.IdEquipoAsignado
Where sol.Estado = 3 And sol.DevolucionLimite < SysDateTime();
Go
-- Solicitud con datos calculados (vencida, devuelta con atraso, con incidencia). Base de todos los listados.
Create or Alter View vw_SolicitudResumen As
Select s.IdSolicitud, s.CodigoSolicitud, s.IdSolicitante, p.Nombres + N' ' + p.Apellidos As Solicitante,
       s.IdModelo, m.Nombre As Modelo, s.IdEquipoAsignado, eq.CodigoInventario,
       s.FechaRegistro, s.RecojoProgramado, s.DevolucionLimite, s.Estado,
       Cast(Case When s.Estado = 3 And s.DevolucionLimite < SysDateTime() Then 1 Else 0 End As bit) As EstaVencida,
       Cast(Case When pr.FechaDevolucionReal > s.DevolucionLimite Then 1 Else 0 End As bit) As DevueltoConAtraso,
       Cast(Case When Exists (Select 1 From Incidencia i Where i.IdPrestamo = pr.IdPrestamo And i.Tipo In (2, 3))
                 Then 1 Else 0 End As bit) As DevueltoConIncidencia
From Solicitud s
Join Persona p On p.IdPersona = s.IdSolicitante
Join ModeloEquipo m On m.IdModelo = s.IdModelo
Left Join Equipo eq On eq.IdEquipo = s.IdEquipoAsignado
Left Join Prestamo pr On pr.IdSolicitud = s.IdSolicitud;
Go
-- Sanción con su estado calculado: 1 Vigente, 2 Vencida, 3 Anulada
Create or Alter View vw_SancionResumen As
Select sa.IdSancion, sa.IdIncidencia, sa.IdPersona, p.Nombres + N' ' + p.Apellidos As Usuario,
       sa.Tipo, sa.Motivo, sa.FechaInicio, sa.FechaFin, sa.FechaAnulacion, sa.MotivoAnulacion,
       Cast(Case When sa.FechaAnulacion Is Not Null Then 3
                 When sa.FechaFin Is Null Or sa.FechaFin > SysDateTime() Then 1
                 Else 2 End As tinyint) As EstadoSancion,
       s.IdSolicitud, s.CodigoSolicitud
From Sancion sa
Join Persona p On p.IdPersona = sa.IdPersona
Join Incidencia i On i.IdIncidencia = sa.IdIncidencia
Join Prestamo pr On pr.IdPrestamo = i.IdPrestamo
Join Solicitud s On s.IdSolicitud = pr.IdSolicitud;
Go

/* ============================================================
   TechLoan - PARTE 2: procedimientos almacenados
   Los errores de negocio usan THROW con número 50001-50999
   (el mensaje ya está en español para mostrarlo al usuario).
   Los parámetros @IdEncargado / @IdAdministrador son IdCuenta.
   ============================================================ */
Use BDTechLoan;
Go

/* ########################################################################
   INTEGRANTE 1: USUARIOS Y ACCESO
   ######################################################################## */

-- Registro: el código y el correo deben coincidir con una persona activa del padrón sin cuenta
Create or Alter Procedure usp_ValidarPadronRegistro
    @Codigo nvarchar(20), @Correo nvarchar(120)
As
Begin
    Set Nocount On;
    Declare @IdPersona int;
    Select @IdPersona = p.IdPersona
    From Persona p
    Left Join Estudiante e On e.IdPersona = p.IdPersona And e.ActivoEnPadron = 1 And e.CodigoEstudiante = @Codigo
    Left Join Docente d On d.IdPersona = p.IdPersona And d.ActivoEnPadron = 1 And d.CodigoDocente = @Codigo
    Where p.CorreoInstitucional = @Correo And p.Activo = 1 And p.TipoPersona In (1, 2)
      And (e.IdEstudiante Is Not Null Or d.IdDocente Is Not Null);
    If @IdPersona Is Null
        Throw 50101, N'El código y el correo no coinciden con una persona activa del padrón.', 1;
    If Exists (Select 1 From Cuenta Where IdPersona = @IdPersona)
        Throw 50102, N'Esta persona ya tiene una cuenta.', 1;
    Select IdPersona, Nombres, Apellidos, CorreoInstitucional, TipoPersona From Persona Where IdPersona = @IdPersona;
End
Go
-- Guarda un código de verificación (invalida los anteriores sin usar del mismo propósito).
-- OJO: el hash del código debe ser determinista (SHA-256), no BCrypt, porque se compara por igualdad.
Create or Alter Procedure usp_RegistrarCodigoVerificacion
    @IdPersona int, @Proposito tinyint, @CodigoHash nvarchar(200), @SegundosVigencia int = 60
As
Begin
    Set Nocount On;
    Update CodigoVerificacion Set FechaUso = SysDateTime()
    Where IdPersona = @IdPersona And Proposito = @Proposito And FechaUso Is Null;
    Insert Into CodigoVerificacion(IdPersona, Proposito, CodigoHash, FechaVencimiento)
    Values (@IdPersona, @Proposito, @CodigoHash, DateAdd(Second, @SegundosVigencia, SysDateTime()));
    Select Cast(Scope_Identity() As int) As IdVerificacion;
End
Go
-- Verifica el código con límite de intentos. Devuelve Valido = 1 o 0.
Create or Alter Procedure usp_VerificarCodigo
    @IdPersona int, @Proposito tinyint, @CodigoHash nvarchar(200), @MaxIntentos tinyint = 3
As
Begin
    Set Nocount On;
    Declare @IdVerificacion int, @HashGuardado nvarchar(200), @Intentos tinyint;
    Select Top 1 @IdVerificacion = IdVerificacion, @HashGuardado = CodigoHash, @Intentos = IntentosFallidos
    From CodigoVerificacion
    Where IdPersona = @IdPersona And Proposito = @Proposito And FechaUso Is Null And FechaVencimiento > SysDateTime()
    Order By IdVerificacion Desc;
    If @IdVerificacion Is Null
        Throw 50103, N'El código no existe o ya venció. Solicita uno nuevo.', 1;
    If @Intentos >= @MaxIntentos
        Throw 50104, N'Superaste el límite de intentos. Solicita un código nuevo.', 1;
    If @HashGuardado = @CodigoHash
    Begin
        Update CodigoVerificacion Set FechaUso = SysDateTime() Where IdVerificacion = @IdVerificacion;
        Select Cast(1 As bit) As Valido, @Intentos As IntentosFallidos;
    End
    Else
    Begin
        Update CodigoVerificacion Set IntentosFallidos = IntentosFallidos + 1 Where IdVerificacion = @IdVerificacion;
        Select Cast(0 As bit) As Valido, Cast(@Intentos + 1 As tinyint) As IntentosFallidos;
    End
End
Go
-- Crea la cuenta de un estudiante o docente del padrón (el rol se toma de la persona)
Create or Alter Procedure usp_CrearCuenta
    @IdPersona int, @ContrasenaHash nvarchar(200)
As
Begin
    Set Nocount On;
    Declare @Rol tinyint;
    Select @Rol = TipoPersona From Persona Where IdPersona = @IdPersona And Activo = 1 And TipoPersona In (1, 2);
    If @Rol Is Null
        Throw 50101, N'La persona no está activa en el padrón.', 1;
    If Exists (Select 1 From Cuenta Where IdPersona = @IdPersona)
        Throw 50102, N'Esta persona ya tiene una cuenta.', 1;
    Insert Into Cuenta(IdPersona, Rol, ContrasenaHash) Values (@IdPersona, @Rol, @ContrasenaHash);
    Select Cast(Scope_Identity() As int) As IdCuenta;
End
Go
-- Login: devuelve la cuenta por correo (la contraseña se compara en C# con BCrypt)
Create or Alter Procedure usp_ObtenerCuentaLogin
    @Correo nvarchar(120)
As
Begin
    Set Nocount On;
    Select c.IdCuenta, c.IdPersona, c.Rol, c.ContrasenaHash, c.DebeCambiarContrasena,
           p.Nombres, p.Apellidos, p.CorreoInstitucional
    From Cuenta c
    Join Persona p On p.IdPersona = c.IdPersona
    Where p.CorreoInstitucional = @Correo And c.Activa = 1 And p.Activo = 1;
End
Go
Create or Alter Procedure usp_ObtenerCuentaPorId
    @IdCuenta int
As
Begin
    Set Nocount On;
    Select c.IdCuenta, c.IdPersona, c.Rol, c.ContrasenaHash, c.DebeCambiarContrasena,
           p.Dni, p.Nombres, p.Apellidos, p.CorreoInstitucional
    From Cuenta c
    Join Persona p On p.IdPersona = c.IdPersona
    Where c.IdCuenta = @IdCuenta;
End
Go
-- Cambio o recuperación de contraseña (también quita la marca de "debe cambiar contraseña")
Create or Alter Procedure usp_CambiarContrasena
    @IdCuenta int, @NuevaContrasenaHash nvarchar(200)
As
Begin
    Set Nocount On;
    Update Cuenta Set ContrasenaHash = @NuevaContrasenaHash, DebeCambiarContrasena = 0 Where IdCuenta = @IdCuenta;
    If @@Rowcount = 0
        Throw 50105, N'No se encontró la cuenta.', 1;
End
Go
-- Mantenimiento de usuarios: listar (busca por nombre, código, DNI o correo)
Create or Alter Procedure usp_ListarUsuarios
    @Busqueda nvarchar(100) = Null, @TipoPersona tinyint = Null, @Activo bit = Null,
    @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Select p.IdPersona, p.Dni, p.Nombres, p.Apellidos, p.CorreoInstitucional, p.TipoPersona, p.Activo,
           Coalesce(e.CodigoEstudiante, d.CodigoDocente) As Codigo,
           Cast(Case When c.IdCuenta Is Null Then 0 Else 1 End As bit) As TieneCuenta,
           Count(*) Over() As TotalRegistros
    From Persona p
    Left Join Estudiante e On e.IdPersona = p.IdPersona
    Left Join Docente d On d.IdPersona = p.IdPersona
    Left Join Cuenta c On c.IdPersona = p.IdPersona
    Where (@TipoPersona Is Null Or p.TipoPersona = @TipoPersona)
      And (@Activo Is Null Or p.Activo = @Activo)
      And (@Busqueda Is Null Or p.Dni = @Busqueda
           Or p.CorreoInstitucional Like N'%' + @Busqueda + N'%'
           Or (p.Nombres + N' ' + p.Apellidos) Like N'%' + @Busqueda + N'%'
           Or e.CodigoEstudiante = @Busqueda Or d.CodigoDocente = @Busqueda)
    Order By p.Apellidos, p.Nombres
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
Create or Alter Procedure usp_ObtenerUsuario
    @IdPersona int
As
Begin
    Set Nocount On;
    Select p.IdPersona, p.Dni, p.Nombres, p.Apellidos, p.CorreoInstitucional, p.TipoPersona, p.Activo,
           Coalesce(e.CodigoEstudiante, d.CodigoDocente) As Codigo,
           Cast(Case When c.IdCuenta Is Null Then 0 Else 1 End As bit) As TieneCuenta
    From Persona p
    Left Join Estudiante e On e.IdPersona = p.IdPersona
    Left Join Docente d On d.IdPersona = p.IdPersona
    Left Join Cuenta c On c.IdPersona = p.IdPersona
    Where p.IdPersona = @IdPersona;
End
Go
-- Agrega un estudiante (1) o docente (2) al padrón
Create or Alter Procedure usp_RegistrarPersonaPadron
    @Dni char(8), @Nombres nvarchar(80), @Apellidos nvarchar(80), @Correo nvarchar(120),
    @TipoPersona tinyint, @Codigo nvarchar(20)
As
Begin
    Set Nocount On; Set Xact_Abort On;
    If @TipoPersona Not In (1, 2)
        Throw 50106, N'Solo se registran estudiantes (1) o docentes (2) en el padrón.', 1;
    If Exists (Select 1 From Persona Where Dni = @Dni Or CorreoInstitucional = @Correo)
       Or Exists (Select 1 From Estudiante Where CodigoEstudiante = @Codigo)
       Or Exists (Select 1 From Docente Where CodigoDocente = @Codigo)
        Throw 50107, N'El DNI, el correo o el código ya están registrados.', 1;
    Begin Transaction;
    Insert Into Persona(Dni, Nombres, Apellidos, CorreoInstitucional, TipoPersona)
    Values (@Dni, @Nombres, @Apellidos, @Correo, @TipoPersona);
    Declare @IdPersona int = Scope_Identity();
    If @TipoPersona = 1
        Insert Into Estudiante(IdPersona, CodigoEstudiante) Values (@IdPersona, @Codigo);
    Else
        Insert Into Docente(IdPersona, CodigoDocente) Values (@IdPersona, @Codigo);
    Commit Transaction;
    Select @IdPersona As IdPersona;
End
Go
-- Crea un encargado con contraseña temporal (debe cambiarla en el primer ingreso)
Create or Alter Procedure usp_CrearEncargado
    @Dni char(8), @Nombres nvarchar(80), @Apellidos nvarchar(80), @Correo nvarchar(120),
    @ContrasenaTemporalHash nvarchar(200)
As
Begin
    Set Nocount On; Set Xact_Abort On;
    If Exists (Select 1 From Persona Where Dni = @Dni Or CorreoInstitucional = @Correo)
        Throw 50107, N'El DNI o el correo ya están registrados.', 1;
    Begin Transaction;
    Insert Into Persona(Dni, Nombres, Apellidos, CorreoInstitucional, TipoPersona)
    Values (@Dni, @Nombres, @Apellidos, @Correo, 3);
    Declare @IdPersona int = Scope_Identity();
    Insert Into Cuenta(IdPersona, Rol, ContrasenaHash, DebeCambiarContrasena)
    Values (@IdPersona, 3, @ContrasenaTemporalHash, 1);
    Declare @IdCuenta int = Scope_Identity();
    Commit Transaction;
    Select @IdPersona As IdPersona, @IdCuenta As IdCuenta;
End
Go
-- Actualiza nombres, apellidos y correo (el DNI y el código no se editan)
Create or Alter Procedure usp_ActualizarUsuario
    @IdPersona int, @Nombres nvarchar(80), @Apellidos nvarchar(80), @Correo nvarchar(120)
As
Begin
    Set Nocount On;
    If Not Exists (Select 1 From Persona Where IdPersona = @IdPersona)
        Throw 50108, N'No se encontró el usuario.', 1;
    If Exists (Select 1 From Persona Where CorreoInstitucional = @Correo And IdPersona <> @IdPersona)
        Throw 50107, N'Ese correo ya está registrado.', 1;
    Update Persona Set Nombres = @Nombres, Apellidos = @Apellidos, CorreoInstitucional = @Correo
    Where IdPersona = @IdPersona;
End
Go
-- Activa o desactiva al usuario y su cuenta
Create or Alter Procedure usp_CambiarEstadoUsuario
    @IdPersona int, @Activo bit
As
Begin
    Set Nocount On; Set Xact_Abort On;
    If Not Exists (Select 1 From Persona Where IdPersona = @IdPersona)
        Throw 50108, N'No se encontró el usuario.', 1;
    If @Activo = 0 And Exists (Select 1 From Solicitud Where IdSolicitante = @IdPersona And Estado In (2, 3))
        Throw 50109, N'No se puede desactivar: tiene reservas o préstamos pendientes.', 1;
    Begin Transaction;
    Update Persona Set Activo = @Activo Where IdPersona = @IdPersona;
    Update Cuenta Set Activa = @Activo Where IdPersona = @IdPersona;
    Commit Transaction;
End
Go

/* ########################################################################
   INTEGRANTE 2: CATÁLOGO Y SOLICITUDES
   ######################################################################## */

-- ----- Categorías -----
Create or Alter Procedure usp_ListarCategorias
    @SoloActivas bit = 0
As
Begin
    Set Nocount On;
    Select IdCategoria, Nombre, Activa From Categoria
    Where @SoloActivas = 0 Or Activa = 1
    Order By Nombre;
End
Go
Create or Alter Procedure usp_RegistrarCategoria
    @Nombre nvarchar(50)
As
Begin
    Set Nocount On;
    If Exists (Select 1 From Categoria Where Nombre = @Nombre)
        Throw 50201, N'Ya existe una categoría con ese nombre.', 1;
    Insert Into Categoria(Nombre) Values (@Nombre);
    Select Cast(Scope_Identity() As int) As IdCategoria;
End
Go
Create or Alter Procedure usp_ActualizarCategoria
    @IdCategoria int, @Nombre nvarchar(50)
As
Begin
    Set Nocount On;
    If Exists (Select 1 From Categoria Where Nombre = @Nombre And IdCategoria <> @IdCategoria)
        Throw 50201, N'Ya existe una categoría con ese nombre.', 1;
    Update Categoria Set Nombre = @Nombre Where IdCategoria = @IdCategoria;
    If @@Rowcount = 0
        Throw 50202, N'No se encontró la categoría.', 1;
End
Go
Create or Alter Procedure usp_CambiarEstadoCategoria
    @IdCategoria int, @Activa bit
As
Begin
    Set Nocount On;
    Update Categoria Set Activa = @Activa Where IdCategoria = @IdCategoria;
    If @@Rowcount = 0
        Throw 50202, N'No se encontró la categoría.', 1;
End
Go

-- ----- Modelos de equipo -----
Create or Alter Procedure usp_ListarModelos
    @Busqueda nvarchar(100) = Null, @IdCategoria int = Null, @SoloActivos bit = 0,
    @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Select m.IdModelo, m.Nombre, m.Marca, m.FotoUrl, m.Accesorios, m.Activo, c.IdCategoria, c.Nombre As Categoria,
           (Select Count(*) From Equipo e Where e.IdModelo = m.IdModelo And e.EstadoTecnico <> 3) As Unidades,
           Count(*) Over() As TotalRegistros
    From ModeloEquipo m
    Join Categoria c On c.IdCategoria = m.IdCategoria
    Where (@IdCategoria Is Null Or m.IdCategoria = @IdCategoria)
      And (@SoloActivos = 0 Or m.Activo = 1)
      And (@Busqueda Is Null Or m.Nombre Like N'%' + @Busqueda + N'%' Or m.Marca Like N'%' + @Busqueda + N'%')
    Order By m.Nombre
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
Create or Alter Procedure usp_ObtenerModelo
    @IdModelo int
As
Begin
    Set Nocount On;
    Select m.IdModelo, m.Nombre, m.Marca, m.FotoUrl, m.Accesorios, m.Activo, c.IdCategoria, c.Nombre As Categoria
    From ModeloEquipo m
    Join Categoria c On c.IdCategoria = m.IdCategoria
    Where m.IdModelo = @IdModelo;
End
Go
Create or Alter Procedure usp_RegistrarModelo
    @IdCategoria int, @Nombre nvarchar(100), @Marca nvarchar(50), @FotoUrl nvarchar(300) = Null,
    @Accesorios nvarchar(300) = Null
As
Begin
    Set Nocount On;
    If Not Exists (Select 1 From Categoria Where IdCategoria = @IdCategoria And Activa = 1)
        Throw 50203, N'La categoría no existe o está desactivada.', 1;
    If Exists (Select 1 From ModeloEquipo Where Nombre = @Nombre)
        Throw 50204, N'Ya existe un modelo con ese nombre.', 1;
    Insert Into ModeloEquipo(IdCategoria, Nombre, Marca, FotoUrl, Accesorios)
    Values (@IdCategoria, @Nombre, @Marca, @FotoUrl, @Accesorios);
    Select Cast(Scope_Identity() As int) As IdModelo;
End
Go
Create or Alter Procedure usp_ActualizarModelo
    @IdModelo int, @IdCategoria int, @Nombre nvarchar(100), @Marca nvarchar(50),
    @FotoUrl nvarchar(300) = Null, @Accesorios nvarchar(300) = Null
As
Begin
    Set Nocount On;
    If Not Exists (Select 1 From Categoria Where IdCategoria = @IdCategoria And Activa = 1)
        Throw 50203, N'La categoría no existe o está desactivada.', 1;
    If Exists (Select 1 From ModeloEquipo Where Nombre = @Nombre And IdModelo <> @IdModelo)
        Throw 50204, N'Ya existe un modelo con ese nombre.', 1;
    Update ModeloEquipo
    Set IdCategoria = @IdCategoria, Nombre = @Nombre, Marca = @Marca, FotoUrl = @FotoUrl, Accesorios = @Accesorios
    Where IdModelo = @IdModelo;
    If @@Rowcount = 0
        Throw 50205, N'No se encontró el modelo.', 1;
End
Go
Create or Alter Procedure usp_CambiarEstadoModelo
    @IdModelo int, @Activo bit
As
Begin
    Set Nocount On;
    If @Activo = 0 And Exists (Select 1 From Solicitud Where IdModelo = @IdModelo And Estado In (1, 2, 3))
        Throw 50206, N'No se puede desactivar: el modelo tiene solicitudes, reservas o préstamos pendientes.', 1;
    Update ModeloEquipo Set Activo = @Activo Where IdModelo = @IdModelo;
    If @@Rowcount = 0
        Throw 50205, N'No se encontró el modelo.', 1;
End
Go

-- ----- Catálogo y disponibilidad -----
-- Sin fechas, muestra la disponibilidad de este momento
Create or Alter Procedure usp_ListarCatalogo
    @Busqueda nvarchar(100) = Null, @IdCategoria int = Null,
    @Recojo datetime2 = Null, @Limite datetime2 = Null,
    @Pagina int = 1, @RegistrosPorPagina int = 12
As
Begin
    Set Nocount On;
    Declare @R datetime2 = Coalesce(@Recojo, SysDateTime());
    Declare @L datetime2 = Coalesce(@Limite, DateAdd(Hour, 1, SysDateTime()));
    Select m.IdModelo, m.Nombre, m.Marca, m.FotoUrl, m.Accesorios, c.Nombre As Categoria,
           (Select Count(*) From Equipo e
            Where e.IdModelo = m.IdModelo And e.EstadoTecnico = 1
              And e.IdEquipo Not In (Select IdEquipo From dbo.fn_UnidadesOcupadas(@R, @L))) As UnidadesDisponibles,
           Count(*) Over() As TotalRegistros
    From ModeloEquipo m
    Join Categoria c On c.IdCategoria = m.IdCategoria
    Where m.Activo = 1 And c.Activa = 1
      And (@IdCategoria Is Null Or m.IdCategoria = @IdCategoria)
      And (@Busqueda Is Null Or m.Nombre Like N'%' + @Busqueda + N'%' Or c.Nombre Like N'%' + @Busqueda + N'%')
    Order By m.Nombre
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
Create or Alter Procedure usp_ConsultarDisponibilidad
    @IdModelo int, @Recojo datetime2, @Limite datetime2
As
Begin
    Set Nocount On;
    Select Count(*) As UnidadesDisponibles
    From Equipo e
    Where e.IdModelo = @IdModelo And e.EstadoTecnico = 1
      And e.IdEquipo Not In (Select IdEquipo From dbo.fn_UnidadesOcupadas(@Recojo, @Limite));
End
Go
-- Avisos para deshabilitar "Solicitar equipo" (0 filas = el usuario puede solicitar)
Create or Alter Procedure usp_ObtenerBloqueoUsuario
    @IdPersona int
As
Begin
    Set Nocount On;
    Select Motivo, HastaCuando, Detalle From vw_BloqueoUsuario Where IdPersona = @IdPersona;
End
Go

-- ----- Solicitudes del usuario -----
Create or Alter Procedure usp_RegistrarSolicitud
    @IdSolicitante int, @IdModelo int, @Motivo nvarchar(300),
    @RecojoProgramado datetime2, @DevolucionLimite datetime2
As
Begin
    Set Nocount On;
    If Not Exists (Select 1 From Persona Where IdPersona = @IdSolicitante And Activo = 1 And TipoPersona In (1, 2))
        Throw 50207, N'El usuario no puede solicitar equipos.', 1;
    If Exists (Select 1 From vw_BloqueoUsuario Where IdPersona = @IdSolicitante)
        Throw 50208, N'Tienes una sanción vigente o un préstamo vencido sin devolver.', 1;
    If Not Exists (Select 1 From ModeloEquipo m Join Categoria c On c.IdCategoria = m.IdCategoria
                   Where m.IdModelo = @IdModelo And m.Activo = 1 And c.Activa = 1)
        Throw 50209, N'El modelo no está disponible en el catálogo.', 1;
    If @RecojoProgramado < SysDateTime() Or @DevolucionLimite <= @RecojoProgramado
       Or @DevolucionLimite > DateAdd(Day, 7, @RecojoProgramado)
        Throw 50210, N'Fechas inválidas: el recojo no puede ser pasado y el préstamo dura como máximo 7 días.', 1;
    If Not Exists (Select 1 From Equipo e
                   Where e.IdModelo = @IdModelo And e.EstadoTecnico = 1
                     And e.IdEquipo Not In (Select IdEquipo From dbo.fn_UnidadesOcupadas(@RecojoProgramado, @DevolucionLimite)))
        Throw 50211, N'Sin disponibilidad para las fechas seleccionadas.', 1;
    Insert Into Solicitud(IdSolicitante, IdModelo, Motivo, RecojoProgramado, DevolucionLimite)
    Values (@IdSolicitante, @IdModelo, @Motivo, @RecojoProgramado, @DevolucionLimite);
    Select IdSolicitud, CodigoSolicitud From Solicitud Where IdSolicitud = Scope_Identity();
End
Go
-- "Mis solicitudes": busca por código (SP0000012), filtra por estado y fechas (hoy / semana / total = @Desde y @Hasta)
Create or Alter Procedure usp_ListarMisSolicitudes
    @IdPersona int, @Busqueda nvarchar(100) = Null, @Estado tinyint = Null,
    @Desde datetime2 = Null, @Hasta datetime2 = Null,
    @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Declare @IdBuscado int = dbo.fn_IdSolicitudDesdeCodigo(@Busqueda);
    Select v.IdSolicitud, v.CodigoSolicitud, v.Modelo, v.CodigoInventario, v.FechaRegistro,
           v.RecojoProgramado, v.DevolucionLimite, v.Estado,
           v.EstaVencida, v.DevueltoConAtraso, v.DevueltoConIncidencia,
           Count(*) Over() As TotalRegistros
    From vw_SolicitudResumen v
    Where v.IdSolicitante = @IdPersona
      And (@Estado Is Null Or v.Estado = @Estado)
      And (@Desde Is Null Or v.FechaRegistro >= @Desde)
      And (@Hasta Is Null Or v.FechaRegistro < @Hasta)
      And (@Busqueda Is Null Or v.IdSolicitud = @IdBuscado)
    Order By v.FechaRegistro Desc
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
-- Detalle de una solicitud. Si @IdPersona viene con valor, solo la devuelve si es suya (usuarios);
-- el encargado y el administrador lo llaman sin @IdPersona.
-- Resultset 1: solicitud y préstamo. Resultset 2: incidencias y sanciones relacionadas.
Create or Alter Procedure usp_ObtenerDetalleSolicitud
    @IdSolicitud int, @IdPersona int = Null
As
Begin
    Set Nocount On;
    Select v.*, s.Motivo, s.LugarRecojo, s.MotivoCierre,
           pr.FechaEntregaReal, pr.CondicionEntrega, pr.AccesoriosEntrega, pr.FotoEntregaUrl,
           pr.FechaDevolucionReal, pr.CondicionDevolucion, pr.AccesoriosDevolucion,
           Case When s.Estado In (3, 4) And Coalesce(pr.FechaDevolucionReal, SysDateTime()) > s.DevolucionLimite
                Then DateDiff(Minute, s.DevolucionLimite, Coalesce(pr.FechaDevolucionReal, SysDateTime()))
                Else 0 End As MinutosAtraso
    From vw_SolicitudResumen v
    Join Solicitud s On s.IdSolicitud = v.IdSolicitud
    Left Join Prestamo pr On pr.IdSolicitud = s.IdSolicitud
    Where v.IdSolicitud = @IdSolicitud And (@IdPersona Is Null Or v.IdSolicitante = @IdPersona);
    If @@Rowcount = 0
        Throw 50212, N'No se encontró la solicitud.', 1;

    Select i.IdIncidencia, i.Tipo As TipoIncidencia, i.Observacion,
           sa.IdSancion, sa.Tipo As TipoSancion, sa.Motivo As MotivoSancion,
           sa.FechaInicio, sa.FechaFin, sa.FechaAnulacion
    From Prestamo pr
    Join Incidencia i On i.IdPrestamo = pr.IdPrestamo
    Left Join Sancion sa On sa.IdIncidencia = i.IdIncidencia
    Where pr.IdSolicitud = @IdSolicitud;
End
Go
Create or Alter Procedure usp_CancelarSolicitud
    @IdSolicitud int, @IdPersona int
As
Begin
    Set Nocount On;
    Declare @IdCuenta int = (Select IdCuenta From Cuenta Where IdPersona = @IdPersona);
    Update Solicitud
    Set Estado = 6, MotivoCierre = N'Cancelada por el usuario', IdCerradoPor = @IdCuenta
    Where IdSolicitud = @IdSolicitud And IdSolicitante = @IdPersona And Estado = 1;
    If @@Rowcount = 0
        Throw 50213, N'Solo puedes cancelar tus solicitudes que siguen en revisión.', 1;
End
Go
-- Dashboard del usuario. RS1: contadores. RS2: solicitudes en curso. RS3: avisos (vencido / sanción).
Create or Alter Procedure usp_DashboardUsuario
    @IdPersona int
As
Begin
    Set Nocount On;
    Select Count(Case When Estado = 1 Then 1 End) As EnRevision,
           Count(Case When Estado = 2 Then 1 End) As PorRecoger,
           Count(Case When Estado = 3 Then 1 End) As PrestamosActivos
    From Solicitud Where IdSolicitante = @IdPersona;

    Select Top 10 IdSolicitud, CodigoSolicitud, Modelo, CodigoInventario, RecojoProgramado, DevolucionLimite, Estado, EstaVencida
    From vw_SolicitudResumen
    Where IdSolicitante = @IdPersona And Estado In (1, 2, 3)
    Order By DevolucionLimite;

    Select Motivo, HastaCuando, Detalle From vw_BloqueoUsuario Where IdPersona = @IdPersona;
End
Go

/* ########################################################################
   INTEGRANTE 3: INVENTARIO Y APROBACIONES
   ######################################################################## */

-- ----- Unidades físicas -----
-- @EstadoActual: N'Disponible', N'Reservado', N'Prestado', N'En mantenimiento' o N'Dado de baja'
Create or Alter Procedure usp_ListarEquipos
    @Busqueda nvarchar(100) = Null, @IdCategoria int = Null, @EstadoActual nvarchar(20) = Null,
    @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Select e.IdEquipo, e.CodigoInventario, m.Nombre As Modelo, m.Marca, c.Nombre As Categoria,
           e.Ubicacion, e.EstadoTecnico, v.EstadoActual,
           Count(*) Over() As TotalRegistros
    From Equipo e
    Join ModeloEquipo m On m.IdModelo = e.IdModelo
    Join Categoria c On c.IdCategoria = m.IdCategoria
    Join vw_EstadoUnidad v On v.IdEquipo = e.IdEquipo
    Where (@IdCategoria Is Null Or m.IdCategoria = @IdCategoria)
      And (@EstadoActual Is Null Or v.EstadoActual = @EstadoActual)
      And (@Busqueda Is Null Or e.CodigoInventario Like N'%' + @Busqueda + N'%'
           Or m.Nombre Like N'%' + @Busqueda + N'%' Or c.Nombre Like N'%' + @Busqueda + N'%')
    Order By e.CodigoInventario
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
Create or Alter Procedure usp_ObtenerEquipo
    @IdEquipo int
As
Begin
    Set Nocount On;
    Select e.IdEquipo, e.CodigoInventario, e.Ubicacion, e.EstadoTecnico, v.EstadoActual,
           m.IdModelo, m.Nombre As Modelo, m.Marca, m.FotoUrl, m.Accesorios, c.Nombre As Categoria
    From Equipo e
    Join ModeloEquipo m On m.IdModelo = e.IdModelo
    Join Categoria c On c.IdCategoria = m.IdCategoria
    Join vw_EstadoUnidad v On v.IdEquipo = e.IdEquipo
    Where e.IdEquipo = @IdEquipo;
End
Go
Create or Alter Procedure usp_RegistrarEquipo
    @IdModelo int, @CodigoInventario nvarchar(20), @Ubicacion nvarchar(100)
As
Begin
    Set Nocount On;
    If Not Exists (Select 1 From ModeloEquipo Where IdModelo = @IdModelo And Activo = 1)
        Throw 50301, N'El modelo no existe o está desactivado.', 1;
    If Exists (Select 1 From Equipo Where CodigoInventario = @CodigoInventario)
        Throw 50302, N'Ya existe una unidad con ese código de inventario.', 1;
    Insert Into Equipo(IdModelo, CodigoInventario, Ubicacion) Values (@IdModelo, @CodigoInventario, @Ubicacion);
    Select Cast(Scope_Identity() As int) As IdEquipo;
End
Go
Create or Alter Procedure usp_ActualizarEquipo
    @IdEquipo int, @IdModelo int, @Ubicacion nvarchar(100)
As
Begin
    Set Nocount On;
    Declare @ModeloActual int = (Select IdModelo From Equipo Where IdEquipo = @IdEquipo);
    If @ModeloActual Is Null
        Throw 50303, N'No se encontró la unidad.', 1;
    If @ModeloActual <> @IdModelo And Exists (Select 1 From Solicitud Where IdEquipoAsignado = @IdEquipo And Estado In (2, 3))
        Throw 50304, N'No se puede cambiar el modelo: la unidad tiene una reserva o un préstamo pendiente.', 1;
    Update Equipo Set IdModelo = @IdModelo, Ubicacion = @Ubicacion Where IdEquipo = @IdEquipo;
End
Go
-- 1 Operativo (habilitar), 2 En mantenimiento, 3 Dado de baja
Create or Alter Procedure usp_CambiarEstadoTecnico
    @IdEquipo int, @EstadoTecnico tinyint
As
Begin
    Set Nocount On; Set Xact_Abort On;
    Begin Transaction;
    Declare @Actual tinyint;
    Select @Actual = EstadoTecnico From Equipo With (Updlock, Rowlock) Where IdEquipo = @IdEquipo;
    If @Actual Is Null
        Throw 50303, N'No se encontró la unidad.', 1;
    If @Actual = 3
        Throw 50305, N'Una unidad dada de baja no se puede reactivar.', 1;
    If @EstadoTecnico In (2, 3) And Exists (Select 1 From Solicitud Where IdEquipoAsignado = @IdEquipo And Estado In (2, 3))
        Throw 50306, N'La unidad tiene una reserva o un préstamo pendiente: resuélvelo primero.', 1;
    Update Equipo Set EstadoTecnico = @EstadoTecnico Where IdEquipo = @IdEquipo;
    Commit Transaction;
End
Go

-- ----- Solicitudes por revisar -----
-- Listado para encargado y administrador: busca por código (SP0000012) o nombre del usuario
Create or Alter Procedure usp_ListarSolicitudes
    @Busqueda nvarchar(100) = Null, @Estado tinyint = Null,
    @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Declare @IdBuscado int = dbo.fn_IdSolicitudDesdeCodigo(@Busqueda);
    Select v.IdSolicitud, v.CodigoSolicitud, v.Solicitante, v.Modelo, v.FechaRegistro,
           v.RecojoProgramado, v.DevolucionLimite, v.Estado, v.EstaVencida,
           Count(*) Over() As TotalRegistros
    From vw_SolicitudResumen v
    Where (@Estado Is Null Or v.Estado = @Estado)
      And (@Busqueda Is Null Or v.IdSolicitud = @IdBuscado Or v.Solicitante Like N'%' + @Busqueda + N'%')
    Order By Case When v.Estado = 1 Then 0 Else 1 End, v.FechaRegistro
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
-- Unidades que el encargado puede asignar a esa solicitud (modelo igual, operativas y libres en esas fechas)
Create or Alter Procedure usp_ListarUnidadesDisponibles
    @IdSolicitud int
As
Begin
    Set Nocount On;
    Declare @IdModelo int, @R datetime2, @L datetime2;
    Select @IdModelo = IdModelo, @R = RecojoProgramado, @L = DevolucionLimite
    From Solicitud Where IdSolicitud = @IdSolicitud And Estado = 1;
    Select e.IdEquipo, e.CodigoInventario, e.Ubicacion
    From Equipo e
    Where e.IdModelo = @IdModelo And e.EstadoTecnico = 1
      And e.IdEquipo Not In (Select IdEquipo From dbo.fn_UnidadesOcupadas(@R, @L))
    Order By e.CodigoInventario;
End
Go
-- APROBAR (anti doble reserva): bloquea la unidad y la solicitud dentro de una transacción,
-- vuelve a validar la disponibilidad y recién entonces asigna. Error 50001 = unidad ya no disponible.
Create or Alter Procedure usp_AprobarSolicitud
    @IdSolicitud int, @IdEquipo int, @LugarRecojo nvarchar(100), @IdEncargado int
As
Begin
    Set Nocount On; Set Xact_Abort On;
    Begin Transaction;

    -- 1. Bloquea la unidad: otra aprobación sobre la misma unidad espera aquí
    Declare @EstadoTecnico tinyint, @ModeloUnidad int;
    Select @EstadoTecnico = EstadoTecnico, @ModeloUnidad = IdModelo
    From Equipo With (Updlock, Rowlock) Where IdEquipo = @IdEquipo;

    -- 2. Bloquea la solicitud y verifica que siga en revisión
    Declare @Recojo datetime2, @Limite datetime2, @ModeloSolicitado int;
    Select @Recojo = RecojoProgramado, @Limite = DevolucionLimite, @ModeloSolicitado = IdModelo
    From Solicitud With (Updlock, Rowlock) Where IdSolicitud = @IdSolicitud And Estado = 1;

    If @Recojo Is Null
        Throw 50002, N'La solicitud ya no está en revisión.', 1;
    If @EstadoTecnico Is Null Or @ModeloUnidad <> @ModeloSolicitado
        Throw 50003, N'La unidad no existe o no corresponde al modelo solicitado.', 1;

    -- 3. Valida disponibilidad con la unidad ya bloqueada
    If @EstadoTecnico <> 1
       Or Exists (Select 1 From dbo.fn_UnidadesOcupadas(@Recojo, @Limite) Where IdEquipo = @IdEquipo)
        Throw 50001, N'La unidad ya no está disponible para esas fechas.', 1;

    -- 4. Asigna
    Update Solicitud
    Set IdEquipoAsignado = @IdEquipo, Estado = 2, LugarRecojo = @LugarRecojo, IdAtendidoPor = @IdEncargado
    Where IdSolicitud = @IdSolicitud;

    Commit Transaction;
End
Go
Create or Alter Procedure usp_RechazarSolicitud
    @IdSolicitud int, @Motivo nvarchar(300), @IdEncargado int
As
Begin
    Set Nocount On;
    If Len(Coalesce(LTrim(RTrim(@Motivo)), N'')) = 0
        Throw 50307, N'Debes escribir el motivo del rechazo.', 1;
    Update Solicitud
    Set Estado = 5, MotivoCierre = @Motivo, IdAtendidoPor = @IdEncargado, IdCerradoPor = @IdEncargado
    Where IdSolicitud = @IdSolicitud And Estado = 1;
    If @@Rowcount = 0
        Throw 50002, N'La solicitud ya no está en revisión.', 1;
End
Go

-- ----- Dashboards del encargado y del administrador -----
Create or Alter Procedure usp_DashboardEncargado
As
Begin
    Set Nocount On;
    Select Count(Case When Estado = 1 Then 1 End) As EnRevision,
           Count(Case When Estado = 2 Then 1 End) As PorRecoger,
           Count(Case When Estado = 3 And DevolucionLimite >= SysDateTime() Then 1 End) As PrestamosActivos,
           Count(Case When Estado = 3 And DevolucionLimite < SysDateTime() Then 1 End) As PrestamosVencidos
    From Solicitud;
End
Go
-- RS1: igual al del encargado. RS2: inventario, mantenimiento e incidencias. RS3 y RS4: modelos más y menos pedidos.
Create or Alter Procedure usp_DashboardAdministrador
As
Begin
    Set Nocount On;
    Exec usp_DashboardEncargado;

    Select (Select Count(*) From Equipo Where EstadoTecnico <> 3) As EquiposEnInventario,
           (Select Count(*) From Equipo Where EstadoTecnico = 2) As EquiposEnMantenimiento,
           (Select Count(*) From Incidencia Where Estado = 1) As IncidenciasPendientes;

    Select Top 5 m.Nombre As Modelo, Count(s.IdSolicitud) As TotalSolicitudes
    From ModeloEquipo m
    Left Join Solicitud s On s.IdModelo = m.IdModelo And s.Estado Not In (5, 6)
    Group By m.Nombre
    Order By Count(s.IdSolicitud) Desc, m.Nombre;

    Select Top 5 m.Nombre As Modelo, Count(s.IdSolicitud) As TotalSolicitudes
    From ModeloEquipo m
    Left Join Solicitud s On s.IdModelo = m.IdModelo And s.Estado Not In (5, 6)
    Group By m.Nombre
    Order By Count(s.IdSolicitud), m.Nombre;
End
Go

/* ########################################################################
   INTEGRANTE 4: ENTREGAS, DEVOLUCIONES Y SANCIONES (+ historial y reportes)
   ######################################################################## */

-- ----- Entregas -----
Create or Alter Procedure usp_ListarEntregasPendientes
    @Busqueda nvarchar(100) = Null, @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Declare @IdBuscado int = dbo.fn_IdSolicitudDesdeCodigo(@Busqueda);
    Select v.IdSolicitud, v.CodigoSolicitud, v.Solicitante, v.Modelo, v.CodigoInventario,
           v.RecojoProgramado, v.DevolucionLimite, s.LugarRecojo,
           Count(*) Over() As TotalRegistros
    From vw_SolicitudResumen v
    Join Solicitud s On s.IdSolicitud = v.IdSolicitud
    Where v.Estado = 2
      And (@Busqueda Is Null Or v.IdSolicitud = @IdBuscado Or v.Solicitante Like N'%' + @Busqueda + N'%')
    Order By v.RecojoProgramado
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
-- Confirmar entrega: crea el préstamo y la solicitud pasa a Entregada (3)
Create or Alter Procedure usp_ConfirmarEntrega
    @IdSolicitud int, @IdEncargado int, @CondicionEntrega nvarchar(300),
    @AccesoriosEntrega nvarchar(300) = Null, @FotoEntregaUrl nvarchar(300) = Null
As
Begin
    Set Nocount On; Set Xact_Abort On;
    If Len(Coalesce(LTrim(RTrim(@CondicionEntrega)), N'')) = 0
        Throw 50401, N'Debes registrar la condición en que se entrega el equipo.', 1;
    Begin Transaction;
    Declare @IdEquipo int, @Estado tinyint;
    Select @IdEquipo = IdEquipoAsignado, @Estado = Estado
    From Solicitud With (Updlock, Rowlock) Where IdSolicitud = @IdSolicitud;
    If @Estado Is Null Or @Estado <> 2
        Throw 50402, N'La solicitud no está aprobada esperando recojo.', 1;
    Declare @EstadoTecnico tinyint;
    Select @EstadoTecnico = EstadoTecnico From Equipo With (Updlock, Rowlock) Where IdEquipo = @IdEquipo;
    If @EstadoTecnico <> 1
        Throw 50403, N'La unidad no está operativa.', 1;
    If Exists (Select 1 From Solicitud Where IdEquipoAsignado = @IdEquipo And Estado = 3)
        Throw 50404, N'La unidad todavía no ha sido devuelta del préstamo anterior.', 1;
    Insert Into Prestamo(IdSolicitud, FechaEntregaReal, CondicionEntrega, AccesoriosEntrega, FotoEntregaUrl, IdEntregadoPor)
    Values (@IdSolicitud, SysDateTime(), @CondicionEntrega, @AccesoriosEntrega, @FotoEntregaUrl, @IdEncargado);
    Declare @IdPrestamo int = Scope_Identity();
    Update Solicitud Set Estado = 3 Where IdSolicitud = @IdSolicitud;
    Commit Transaction;
    Select @IdPrestamo As IdPrestamo;
End
Go
-- Anular la reserva (el usuario no recogió): libera la unidad
Create or Alter Procedure usp_AnularReserva
    @IdSolicitud int, @Motivo nvarchar(300), @IdEncargado int
As
Begin
    Set Nocount On;
    If Len(Coalesce(LTrim(RTrim(@Motivo)), N'')) = 0
        Throw 50405, N'Debes escribir el motivo.', 1;
    Update Solicitud Set Estado = 7, MotivoCierre = @Motivo, IdCerradoPor = @IdEncargado
    Where IdSolicitud = @IdSolicitud And Estado = 2;
    If @@Rowcount = 0
        Throw 50402, N'La solicitud no está aprobada esperando recojo.', 1;
End
Go

-- ----- Devoluciones -----
-- Busca por código de solicitud, código del equipo o nombre del usuario
Create or Alter Procedure usp_ListarDevolucionesPendientes
    @Busqueda nvarchar(100) = Null, @SoloVencidos bit = 0,
    @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Declare @IdBuscado int = dbo.fn_IdSolicitudDesdeCodigo(@Busqueda);
    Select v.IdSolicitud, v.CodigoSolicitud, v.Solicitante, v.Modelo, v.CodigoInventario,
           v.DevolucionLimite, v.EstaVencida,
           Case When v.EstaVencida = 1 Then DateDiff(Minute, v.DevolucionLimite, SysDateTime()) Else 0 End As MinutosAtraso,
           Count(*) Over() As TotalRegistros
    From vw_SolicitudResumen v
    Where v.Estado = 3
      And (@SoloVencidos = 0 Or v.EstaVencida = 1)
      And (@Busqueda Is Null Or v.IdSolicitud = @IdBuscado Or v.CodigoInventario = @Busqueda
           Or v.Solicitante Like N'%' + @Busqueda + N'%')
    Order By v.DevolucionLimite
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
-- Datos de la entrega para compararlos al recibir el equipo
Create or Alter Procedure usp_ObtenerEntrega
    @IdSolicitud int
As
Begin
    Set Nocount On;
    Select pr.IdPrestamo, eq.CodigoInventario, pr.FechaEntregaReal, pr.CondicionEntrega, pr.AccesoriosEntrega,
           pr.FotoEntregaUrl, s.DevolucionLimite,
           Case When SysDateTime() > s.DevolucionLimite Then DateDiff(Minute, s.DevolucionLimite, SysDateTime()) Else 0 End As MinutosAtraso
    From Prestamo pr
    Join Solicitud s On s.IdSolicitud = pr.IdSolicitud
    Join Equipo eq On eq.IdEquipo = s.IdEquipoAsignado
    Where pr.IdSolicitud = @IdSolicitud;
End
Go
-- Confirmar devolución: registra el atraso y las incidencias; si el daño afecta el funcionamiento, la unidad pasa a Mantenimiento
Create or Alter Procedure usp_ConfirmarDevolucion
    @IdSolicitud int, @IdEncargado int, @AccesoriosRecibidos nvarchar(300), @CondicionDevolucion nvarchar(300),
    @DanoNuevo bit = 0, @AccesorioFaltante bit = 0, @DanoAfectaFuncionamiento bit = 0,
    @Observacion nvarchar(500) = Null, @FotoUrl nvarchar(300) = Null
As
Begin
    Set Nocount On; Set Xact_Abort On;
    Begin Transaction;
    Declare @IdPrestamo int, @IdEquipo int, @Limite datetime2, @Ahora datetime2 = SysDateTime(), @Incidencias int = 0;
    Select @IdPrestamo = pr.IdPrestamo, @IdEquipo = s.IdEquipoAsignado, @Limite = s.DevolucionLimite
    From Solicitud s With (Updlock, Rowlock)
    Join Prestamo pr On pr.IdSolicitud = s.IdSolicitud
    Where s.IdSolicitud = @IdSolicitud And s.Estado = 3;
    If @IdPrestamo Is Null
        Throw 50406, N'La solicitud no tiene un préstamo activo.', 1;

    Update Prestamo
    Set FechaDevolucionReal = @Ahora, CondicionDevolucion = @CondicionDevolucion,
        AccesoriosDevolucion = @AccesoriosRecibidos, IdRecibidoPor = @IdEncargado
    Where IdPrestamo = @IdPrestamo;
    Update Solicitud Set Estado = 4, IdCerradoPor = @IdEncargado Where IdSolicitud = @IdSolicitud;

    If @Ahora > @Limite
    Begin
        Insert Into Incidencia(IdPrestamo, Tipo, Observacion, IdRegistradoPor)
        Values (@IdPrestamo, 1, Concat(N'Atraso de ', DateDiff(Minute, @Limite, @Ahora), N' minutos'), @IdEncargado);
        Set @Incidencias += 1;
    End
    If @DanoNuevo = 1
    Begin
        Insert Into Incidencia(IdPrestamo, Tipo, Observacion, FotoUrl, IdRegistradoPor)
        Values (@IdPrestamo, 2, @Observacion, @FotoUrl, @IdEncargado);
        Set @Incidencias += 1;
    End
    If @AccesorioFaltante = 1
    Begin
        Insert Into Incidencia(IdPrestamo, Tipo, Observacion, FotoUrl, IdRegistradoPor)
        Values (@IdPrestamo, 3, @Observacion, @FotoUrl, @IdEncargado);
        Set @Incidencias += 1;
    End
    If @DanoAfectaFuncionamiento = 1
        Update Equipo Set EstadoTecnico = 2 Where IdEquipo = @IdEquipo;

    Commit Transaction;
    Select @IdPrestamo As IdPrestamo,
           Case When @Ahora > @Limite Then DateDiff(Minute, @Limite, @Ahora) Else 0 End As MinutosAtraso,
           @Incidencias As IncidenciasRegistradas;
End
Go

-- ----- Incidencias y sanciones -----
-- @Estado: 1 Pendiente de revisión, 2 Revisada
Create or Alter Procedure usp_ListarIncidencias
    @Estado tinyint = Null, @Busqueda nvarchar(100) = Null, @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Declare @IdBuscado int = dbo.fn_IdSolicitudDesdeCodigo(@Busqueda);
    Select i.IdIncidencia, i.Tipo, i.FechaRegistro, i.Estado,
           v.CodigoSolicitud, v.Solicitante, v.Modelo, v.CodigoInventario,
           Count(*) Over() As TotalRegistros
    From Incidencia i
    Join Prestamo pr On pr.IdPrestamo = i.IdPrestamo
    Join vw_SolicitudResumen v On v.IdSolicitud = pr.IdSolicitud
    Where (@Estado Is Null Or i.Estado = @Estado)
      And (@Busqueda Is Null Or v.IdSolicitud = @IdBuscado Or v.Solicitante Like N'%' + @Busqueda + N'%')
    Order By i.Estado, i.FechaRegistro Desc
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
-- RS1: incidencia con su solicitud. RS2: sanciones aplicadas por esa incidencia.
Create or Alter Procedure usp_ObtenerDetalleIncidencia
    @IdIncidencia int
As
Begin
    Set Nocount On;
    Select i.IdIncidencia, i.Tipo, i.FechaRegistro, i.Observacion, i.FotoUrl, i.Estado, i.FechaRevision,
           v.IdSolicitud, v.CodigoSolicitud, v.IdSolicitante, v.Solicitante, v.Modelo, v.CodigoInventario,
           pr.CondicionEntrega, pr.CondicionDevolucion
    From Incidencia i
    Join Prestamo pr On pr.IdPrestamo = i.IdPrestamo
    Join vw_SolicitudResumen v On v.IdSolicitud = pr.IdSolicitud
    Where i.IdIncidencia = @IdIncidencia;
    If @@Rowcount = 0
        Throw 50407, N'No se encontró la incidencia.', 1;

    Select * From vw_SancionResumen Where IdIncidencia = @IdIncidencia;
End
Go
-- Revisar una incidencia sin aplicar sanción
Create or Alter Procedure usp_MarcarIncidenciaRevisada
    @IdIncidencia int, @IdAdministrador int
As
Begin
    Set Nocount On;
    Update Incidencia Set Estado = 2, IdRevisadoPor = @IdAdministrador, FechaRevision = SysDateTime()
    Where IdIncidencia = @IdIncidencia And Estado = 1;
    If @@Rowcount = 0
        Throw 50407, N'La incidencia no existe o ya fue revisada.', 1;
End
Go
-- Aplicar sanción: @Tipo 1 Advertencia (no bloquea, @Dias se ignora), 2 Restricción (bloquea @Dias días)
Create or Alter Procedure usp_AplicarSancion
    @IdIncidencia int, @Tipo tinyint, @Motivo nvarchar(300), @Dias int = Null, @IdAdministrador int
As
Begin
    Set Nocount On; Set Xact_Abort On;
    Declare @IdPersona int;
    Select @IdPersona = s.IdSolicitante
    From Incidencia i
    Join Prestamo pr On pr.IdPrestamo = i.IdPrestamo
    Join Solicitud s On s.IdSolicitud = pr.IdSolicitud
    Where i.IdIncidencia = @IdIncidencia;
    If @IdPersona Is Null
        Throw 50407, N'No se encontró la incidencia.', 1;
    If @Tipo Not In (1, 2)
        Throw 50408, N'Tipo de sanción inválido (1 Advertencia, 2 Restricción).', 1;
    If @Tipo = 2 And Coalesce(@Dias, 0) <= 0
        Throw 50409, N'La restricción debe tener una duración en días.', 1;
    If Len(Coalesce(LTrim(RTrim(@Motivo)), N'')) = 0
        Throw 50410, N'Debes escribir el motivo.', 1;
    Begin Transaction;
    Insert Into Sancion(IdIncidencia, IdPersona, Tipo, Motivo, FechaFin, IdAplicadoPor)
    Values (@IdIncidencia, @IdPersona, @Tipo, @Motivo,
            Case When @Tipo = 2 Then DateAdd(Day, @Dias, SysDateTime()) End, @IdAdministrador);
    Declare @IdSancion int = Scope_Identity();
    Update Incidencia Set Estado = 2, IdRevisadoPor = @IdAdministrador, FechaRevision = SysDateTime()
    Where IdIncidencia = @IdIncidencia And Estado = 1;
    Commit Transaction;
    Select @IdSancion As IdSancion;
End
Go
-- @Estado: 1 Vigente, 2 Vencida, 3 Anulada. Busca por nombre del usuario o código de solicitud.
-- (Una advertencia no vence: queda Vigente hasta que se anule.)
Create or Alter Procedure usp_ListarSanciones
    @Busqueda nvarchar(100) = Null, @Estado tinyint = Null, @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Declare @IdBuscado int = dbo.fn_IdSolicitudDesdeCodigo(@Busqueda);
    Select IdSancion, Usuario, CodigoSolicitud, Tipo, Motivo, FechaInicio, FechaFin, EstadoSancion,
           Count(*) Over() As TotalRegistros
    From vw_SancionResumen
    Where (@Estado Is Null Or EstadoSancion = @Estado)
      And (@Busqueda Is Null Or IdSolicitud = @IdBuscado Or Usuario Like N'%' + @Busqueda + N'%')
    Order By FechaInicio Desc
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
Create or Alter Procedure usp_ObtenerDetalleSancion
    @IdSancion int
As
Begin
    Set Nocount On;
    Select * From vw_SancionResumen Where IdSancion = @IdSancion;
End
Go
-- Anular una sanción aplicada por error (guarda el motivo y quién la anuló)
Create or Alter Procedure usp_AnularSancion
    @IdSancion int, @Motivo nvarchar(300), @IdAdministrador int
As
Begin
    Set Nocount On;
    If Len(Coalesce(LTrim(RTrim(@Motivo)), N'')) = 0
        Throw 50410, N'Debes escribir el motivo de la anulación.', 1;
    Update Sancion
    Set FechaAnulacion = SysDateTime(), MotivoAnulacion = @Motivo, IdAnuladoPor = @IdAdministrador
    Where IdSancion = @IdSancion And FechaAnulacion Is Null;
    If @@Rowcount = 0
        Throw 50411, N'La sanción no existe o ya estaba anulada.', 1;
End
Go

-- ----- Historial y reportes (administrador) -----
Create or Alter Procedure usp_ListarHistorialPrestamos
    @Busqueda nvarchar(100) = Null, @Estado tinyint = Null,
    @Desde datetime2 = Null, @Hasta datetime2 = Null,
    @Pagina int = 1, @RegistrosPorPagina int = 10
As
Begin
    Set Nocount On;
    Declare @IdBuscado int = dbo.fn_IdSolicitudDesdeCodigo(@Busqueda);
    Select v.IdSolicitud, v.CodigoSolicitud, v.Solicitante, v.Modelo, v.CodigoInventario, v.FechaRegistro,
           v.RecojoProgramado, v.DevolucionLimite, v.Estado, v.EstaVencida, v.DevueltoConAtraso, v.DevueltoConIncidencia,
           Count(*) Over() As TotalRegistros
    From vw_SolicitudResumen v
    Where (@Estado Is Null Or v.Estado = @Estado)
      And (@Desde Is Null Or v.FechaRegistro >= @Desde)
      And (@Hasta Is Null Or v.FechaRegistro < @Hasta)
      And (@Busqueda Is Null Or v.IdSolicitud = @IdBuscado Or v.CodigoInventario = @Busqueda
           Or v.Solicitante Like N'%' + @Busqueda + N'%')
    Order By v.FechaRegistro Desc
    Offset (@Pagina - 1) * @RegistrosPorPagina Rows Fetch Next @RegistrosPorPagina Rows Only;
End
Go
-- RS1: solicitudes por estado. RS2: solicitudes por categoría. RS3: usuarios con equipos vencidos ahora.
Create or Alter Procedure usp_ReporteResumen
    @Desde datetime2 = Null, @Hasta datetime2 = Null
As
Begin
    Set Nocount On;
    Declare @D datetime2 = Coalesce(@Desde, Cast('19000101' As datetime2));
    Declare @H datetime2 = Coalesce(@Hasta, Cast('99991231' As datetime2));

    Select Estado, Count(*) As Total From Solicitud
    Where FechaRegistro >= @D And FechaRegistro < @H
    Group By Estado Order By Estado;

    Select c.Nombre As Categoria, Count(s.IdSolicitud) As Total
    From Categoria c
    Left Join ModeloEquipo m On m.IdCategoria = c.IdCategoria
    Left Join Solicitud s On s.IdModelo = m.IdModelo And s.FechaRegistro >= @D And s.FechaRegistro < @H
    Group By c.Nombre Order By Total Desc, c.Nombre;

    Select Solicitante, Modelo, CodigoInventario, DevolucionLimite,
           DateDiff(Minute, DevolucionLimite, SysDateTime()) As MinutosAtraso
    From vw_SolicitudResumen Where EstaVencida = 1 Order By DevolucionLimite;
End
Go

/* ============================================================
   TechLoan - PARTE 3: datos de prueba y pruebas rápidas
   ============================================================ */
Use BDTechLoan;
Go
Insert Into Categoria(Nombre) Values (N'Laptops'), (N'Proyectores'), (N'Tablets');

Insert Into ModeloEquipo(IdCategoria, Nombre, Marca, Accesorios) Values
((Select IdCategoria From Categoria Where Nombre = N'Proyectores'), N'Epson PowerLite E20',   N'Epson',   N'Cable HDMI'),
((Select IdCategoria From Categoria Where Nombre = N'Laptops'),     N'Lenovo ThinkPad E14',   N'Lenovo',  N'Cargador'),
((Select IdCategoria From Categoria Where Nombre = N'Tablets'),     N'Samsung Galaxy Tab A8', N'Samsung', N'Cargador y funda');

Insert Into Equipo(IdModelo, CodigoInventario, Ubicacion) Values
((Select IdModelo From ModeloEquipo Where Nombre = N'Epson PowerLite E20'),   N'PRO-001', N'Área de recojo de equipos, primer piso'),
((Select IdModelo From ModeloEquipo Where Nombre = N'Epson PowerLite E20'),   N'PRO-002', N'Área de recojo de equipos, primer piso'),
((Select IdModelo From ModeloEquipo Where Nombre = N'Epson PowerLite E20'),   N'PRO-003', N'Área de recojo de equipos, primer piso'),
((Select IdModelo From ModeloEquipo Where Nombre = N'Lenovo ThinkPad E14'),   N'LAP-001', N'Área de recojo de equipos, primer piso'),
((Select IdModelo From ModeloEquipo Where Nombre = N'Lenovo ThinkPad E14'),   N'LAP-002', N'Área de recojo de equipos, primer piso'),
((Select IdModelo From ModeloEquipo Where Nombre = N'Samsung Galaxy Tab A8'), N'TAB-001', N'Área de recojo de equipos, primer piso');

-- Tipo: 1 Estudiante, 2 Docente, 3 Encargado, 4 Administrador
Insert Into Persona(Dni, Nombres, Apellidos, CorreoInstitucional, TipoPersona) Values
('72110499', N'Ana',    N'Torres Quispe', N'IO72110499@techloan.edu.pe', 1),
('70123456', N'Luis',   N'Ramos Díaz',    N'IO70123456@techloan.edu.pe', 1),   -- en el padrón pero SIN cuenta (para probar el registro)
('45825459', N'Marta',  N'Salazar Vega',  N'OX45825459@techloan.edu.pe', 2),
('41234567', N'Carlos', N'Rojas Medina',  N'carlos.rojas@techloan.edu.pe', 3),
('40123456', N'Rosa',   N'Paredes León',  N'administrador@techloan.edu.pe', 4);

Insert Into Estudiante(IdPersona, CodigoEstudiante) Values
((Select IdPersona From Persona Where Dni = '72110499'), N'I202506118'),
((Select IdPersona From Persona Where Dni = '70123456'), N'I202506119');
Insert Into Docente(IdPersona, CodigoDocente) Values
((Select IdPersona From Persona Where Dni = '45825459'), N'D0001');

-- OJO: 'REEMPLAZAR_HASH' es un marcador. Genera los hashes reales desde la app (por ejemplo con BCrypt.Net-Next).
Insert Into Cuenta(IdPersona, Rol, ContrasenaHash, DebeCambiarContrasena) Values
((Select IdPersona From Persona Where Dni = '72110499'), 1, N'REEMPLAZAR_HASH', 0),
((Select IdPersona From Persona Where Dni = '45825459'), 2, N'REEMPLAZAR_HASH', 0),
((Select IdPersona From Persona Where Dni = '41234567'), 3, N'REEMPLAZAR_HASH', 1),
((Select IdPersona From Persona Where Dni = '40123456'), 4, N'REEMPLAZAR_HASH', 0);

-- Dos solicitudes que se cruzan en fechas sobre el mismo modelo (SP0000001 y SP0000002)
Declare @Manana datetime2 = DateAdd(Hour, 8, Cast(Cast(DateAdd(Day, 1, SysDateTime()) As date) As datetime2));
Declare @Modelo int = (Select IdModelo From ModeloEquipo Where Nombre = N'Epson PowerLite E20');
Declare @Pro3 int = (Select IdEquipo From Equipo Where CodigoInventario = N'PRO-003');
Declare @Encargado int = (Select c.IdCuenta From Cuenta c Join Persona p On p.IdPersona = c.IdPersona Where p.Dni = '41234567');

-- SP0000001 aprobada: Ana tiene reservado PRO-003 mañana por 2 días
Insert Into Solicitud(IdSolicitante, IdModelo, IdEquipoAsignado, Motivo, RecojoProgramado, DevolucionLimite,
                      LugarRecojo, Estado, IdAtendidoPor)
Values ((Select IdPersona From Persona Where Dni = '72110499'), @Modelo, @Pro3,
        N'Presentación del proyecto final', @Manana, DateAdd(Day, 2, @Manana),
        N'Área de recojo de equipos, primer piso', 2, @Encargado);
-- SP0000002 en revisión: la docente pide el mismo modelo en fechas que se cruzan
Insert Into Solicitud(IdSolicitante, IdModelo, Motivo, RecojoProgramado, DevolucionLimite)
Values ((Select IdPersona From Persona Where Dni = '45825459'), @Modelo,
        N'Clase de exposiciones', DateAdd(Day, 1, @Manana), DateAdd(Day, 3, @Manana));
Go

/* ===================== PRUEBAS RÁPIDAS ===================== */
Select * From vw_EstadoUnidad;                       -- PRO-003 debe salir 'Reservado'
Exec usp_ListarCatalogo;                             -- Epson: 3 unidades hoy
Declare @R datetime2 = DateAdd(Day, 1, SysDateTime()), @L datetime2 = DateAdd(Day, 2, SysDateTime());
Exec usp_ListarCatalogo @Recojo = @R, @Limite = @L;  -- Epson: 2 disponibles (PRO-003 está reservada)
Exec usp_ListarSolicitudes @Busqueda = N'SP0000002'; -- búsqueda por código visible
Exec usp_ListarSolicitudes @Busqueda = N'sp1';       -- también funciona sin ceros
Exec usp_ListarUnidadesDisponibles @IdSolicitud = 2; -- no debe incluir PRO-003

-- Debe FALLAR con el error 50001 (PRO-003 ya está reservada en esas fechas):
Declare @IdEnc int = (Select Top 1 IdCuenta From Cuenta Where Rol = 3);
Declare @IdPro3 int = (Select IdEquipo From Equipo Where CodigoInventario = N'PRO-003');
Exec usp_AprobarSolicitud @IdSolicitud = 2, @IdEquipo = @IdPro3, @LugarRecojo = N'Primer piso', @IdEncargado = @IdEnc;

/* Flujo completo (quita los comentarios para probarlo; cambia los datos de prueba):
Declare @IdEnc int = (Select Top 1 IdCuenta From Cuenta Where Rol = 3);
Declare @IdPro1 int = (Select IdEquipo From Equipo Where CodigoInventario = N'PRO-001');
Exec usp_AprobarSolicitud @IdSolicitud = 2, @IdEquipo = @IdPro1, @LugarRecojo = N'Primer piso', @IdEncargado = @IdEnc;  -- aprueba con PRO-001
Exec usp_ConfirmarEntrega @IdSolicitud = 1, @IdEncargado = @IdEnc, @CondicionEntrega = N'Operativo', @AccesoriosEntrega = N'Cable HDMI';
Exec usp_ConfirmarDevolucion @IdSolicitud = 1, @IdEncargado = @IdEnc, @AccesoriosRecibidos = N'Sin cable HDMI',
     @CondicionDevolucion = N'Operativo', @AccesorioFaltante = 1, @Observacion = N'Falta el cable HDMI';
Exec usp_ListarIncidencias @Estado = 1;
*/