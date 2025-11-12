' =============================================
' CAPA DE ENTIDADES
' Archivo: Entidades.vb
' =============================================

Imports System

Namespace Entidades
    ''' <summary>
    ''' Clase que representa un Paciente
    ''' </summary>
    Public Class Paciente
        Public Property PacienteID As Integer
        Public Property Cedula As String
        Public Property Nombres As String
        Public Property Apellidos As String
        Public Property FechaNacimiento As DateTime
        Public Property Genero As String
        Public Property Telefono As String
        Public Property Email As String
        Public Property Direccion As String
        Public Property TipoSangre As String
        Public Property Alergias As String
        Public Property FechaRegistro As DateTime
        Public Property Estado As Boolean

        ''' <summary>
        ''' Obtiene el nombre completo del paciente
        ''' </summary>
        Public ReadOnly Property NombreCompleto As String
            Get
                Return $"{Nombres} {Apellidos}"
            End Get
        End Property

        ''' <summary>
        ''' Calcula la edad del paciente
        ''' </summary>
        Public ReadOnly Property Edad As Integer
            Get
                Dim hoy As DateTime = DateTime.Today
                Dim Eedad As Integer = hoy.Year - FechaNacimiento.Year
                If FechaNacimiento.Date > hoy.AddYears(-Eedad) Then
                    Eedad -= 1
                End If
                Return Eedad
            End Get
        End Property

        ''' <summary>
        ''' Constructor vacío
        ''' </summary>
        Public Sub New()
            Estado = True
        End Sub

        ''' <summary>
        ''' Constructor con parámetros
        ''' </summary>
        Public Sub New(cedula As String, nombres As String, apellidos As String, fechaNac As DateTime, genero As String)
            Me.Cedula = cedula
            Me.Nombres = nombres
            Me.Apellidos = apellidos
            Me.FechaNacimiento = fechaNac
            Me.Genero = genero
            Me.Estado = True
        End Sub
    End Class

    ''' <summary>
    ''' Clase que representa una Consulta Médica
    ''' </summary>
    Public Class ConsultaMedica
        Public Property ConsultaID As Integer
        Public Property PacienteID As Integer
        Public Property FechaConsulta As DateTime
        Public Property Diagnostico As String
        Public Property Sintomas As String
        Public Property Tratamiento As String
        Public Property Medicamentos As String
        Public Property Observaciones As String
        Public Property PresionArterial As String
        Public Property Temperatura As String
        Public Property Peso As Decimal
        Public Property Altura As Decimal
        Public Property ProximaCita As DateTime?
        Public Property FechaRegistro As DateTime

        ''' <summary>
        ''' Calcula el IMC (Índice de Masa Corporal)
        ''' </summary>
        Public ReadOnly Property IMC As Decimal
            Get
                If Peso > 0 AndAlso Altura > 0 Then
                    Dim alturaMetros As Decimal = Altura / 100
                    Return Math.Round(Peso / (alturaMetros * alturaMetros), 2)
                End If
                Return 0
            End Get
        End Property

        ''' <summary>
        ''' Constructor vacío
        ''' </summary>
        Public Sub New()
            FechaConsulta = DateTime.Now
        End Sub

        ''' <summary>
        ''' Constructor con parámetros básicos
        ''' </summary>
        Public Sub New(pacienteID As Integer, fechaConsulta As DateTime)
            Me.PacienteID = pacienteID
            Me.FechaConsulta = fechaConsulta
        End Sub
    End Class

    ''' <summary>
    ''' Clase para estadísticas del sistema
    ''' </summary>
    Public Class Estadisticas
        Public Property TotalPacientes As Integer
        Public Property TotalHombres As Integer
        Public Property TotalMujeres As Integer
        Public Property TotalConsultas As Integer

        Public Sub New()
            TotalPacientes = 0
            TotalHombres = 0
            TotalMujeres = 0
            TotalConsultas = 0
        End Sub
    End Class
End Namespace