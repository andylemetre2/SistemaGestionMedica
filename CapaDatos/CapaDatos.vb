' =============================================
' CAPA DE DATOS
' Archivo: CapaDatos.vb
' =============================================

Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports CapaEntidades.Entidades


Namespace Datos
    ''' <summary>
    ''' Clase base para conexión a la base de datos
    ''' </summary>
    Public Class ConexionBD
        Private Shared _cadenaConexion As String = "Data Source=(localdb)\MSSQLLocalDB.;Initial Catalog=SistemaGestionMedica;Integrated Security=True;TrustServerCertificate=True"

        ''' <summary>
        ''' Obtiene la cadena de conexión
        ''' </summary>
        Public Shared ReadOnly Property CadenaConexion As String
            Get
                Return _cadenaConexion
            End Get
        End Property

        ''' <summary>
        ''' Establece una nueva cadena de conexión
        ''' </summary>
        Public Shared Sub EstablecerCadenaConexion(cadena As String)
            _cadenaConexion = cadena
        End Sub

        ''' <summary>
        ''' Obtiene una nueva conexión SQL
        ''' </summary>
        Public Shared Function ObtenerConexion() As SqlConnection
            Return New SqlConnection(_cadenaConexion)
        End Function

        ''' <summary>
        ''' Prueba la conexión a la base de datos
        ''' </summary>
        Public Shared Function ProbarConexion() As Boolean
            Try
                Using conn As SqlConnection = ObtenerConexion()
                    conn.Open()
                    Return True
                End Using
            Catch ex As Exception
                Return False
            End Try
        End Function
    End Class

    ''' <summary>
    ''' Clase para operaciones CRUD de Pacientes
    ''' </summary>
    Public Class PacienteDatos
        ''' <summary>
        ''' Inserta un nuevo paciente
        ''' </summary>
        Public Function InsertarPaciente(paciente As Paciente) As Boolean
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_InsertarPaciente", conn)
                        cmd.CommandType = CommandType.StoredProcedure

                        cmd.Parameters.AddWithValue("@Cedula", paciente.Cedula)
                        cmd.Parameters.AddWithValue("@Nombres", paciente.Nombres)
                        cmd.Parameters.AddWithValue("@Apellidos", paciente.Apellidos)
                        cmd.Parameters.AddWithValue("@FechaNacimiento", paciente.FechaNacimiento)
                        cmd.Parameters.AddWithValue("@Genero", paciente.Genero)
                        cmd.Parameters.AddWithValue("@Telefono", If(String.IsNullOrEmpty(paciente.Telefono), DBNull.Value, paciente.Telefono))
                        cmd.Parameters.AddWithValue("@Email", If(String.IsNullOrEmpty(paciente.Email), DBNull.Value, paciente.Email))
                        cmd.Parameters.AddWithValue("@Direccion", If(String.IsNullOrEmpty(paciente.Direccion), DBNull.Value, paciente.Direccion))
                        cmd.Parameters.AddWithValue("@TipoSangre", If(String.IsNullOrEmpty(paciente.TipoSangre), DBNull.Value, paciente.TipoSangre))
                        cmd.Parameters.AddWithValue("@Alergias", If(String.IsNullOrEmpty(paciente.Alergias), DBNull.Value, paciente.Alergias))

                        conn.Open()
                        Dim resultado = cmd.ExecuteScalar()
                        If resultado IsNot Nothing Then
                            paciente.PacienteID = Convert.ToInt32(resultado)
                            Return True
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar paciente: " & ex.Message, ex)
            End Try
            Return False
        End Function

        ''' <summary>
        ''' Actualiza los datos de un paciente
        ''' </summary>
        Public Function ActualizarPaciente(paciente As Paciente) As Boolean
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_ActualizarPaciente", conn)
                        cmd.CommandType = CommandType.StoredProcedure

                        cmd.Parameters.AddWithValue("@PacienteID", paciente.PacienteID)
                        cmd.Parameters.AddWithValue("@Cedula", paciente.Cedula)
                        cmd.Parameters.AddWithValue("@Nombres", paciente.Nombres)
                        cmd.Parameters.AddWithValue("@Apellidos", paciente.Apellidos)
                        cmd.Parameters.AddWithValue("@FechaNacimiento", paciente.FechaNacimiento)
                        cmd.Parameters.AddWithValue("@Genero", paciente.Genero)
                        cmd.Parameters.AddWithValue("@Telefono", If(String.IsNullOrEmpty(paciente.Telefono), DBNull.Value, paciente.Telefono))
                        cmd.Parameters.AddWithValue("@Email", If(String.IsNullOrEmpty(paciente.Email), DBNull.Value, paciente.Email))
                        cmd.Parameters.AddWithValue("@Direccion", If(String.IsNullOrEmpty(paciente.Direccion), DBNull.Value, paciente.Direccion))
                        cmd.Parameters.AddWithValue("@TipoSangre", If(String.IsNullOrEmpty(paciente.TipoSangre), DBNull.Value, paciente.TipoSangre))
                        cmd.Parameters.AddWithValue("@Alergias", If(String.IsNullOrEmpty(paciente.Alergias), DBNull.Value, paciente.Alergias))

                        conn.Open()
                        cmd.ExecuteNonQuery()
                        Return True
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al actualizar paciente: " & ex.Message, ex)
            End Try
            Return False
        End Function

        ''' <summary>
        ''' Elimina un paciente (eliminación lógica)
        ''' </summary>
        Public Function EliminarPaciente(pacienteID As Integer) As Boolean
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_EliminarPaciente", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@PacienteID", pacienteID)

                        conn.Open()
                        cmd.ExecuteNonQuery()
                        Return True
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al eliminar paciente: " & ex.Message, ex)
            End Try
            Return False
        End Function

        ''' <summary>
        ''' Obtiene todos los pacientes activos
        ''' </summary>
        Public Function ObtenerTodosPacientes() As List(Of Paciente)
            Dim pacientes As New List(Of Paciente)
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_ObtenerPacientes", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        conn.Open()

                        Using reader As SqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                pacientes.Add(MapearPaciente(reader))
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener pacientes: " & ex.Message, ex)
            End Try
            Return pacientes
        End Function

        ''' <summary>
        ''' Busca un paciente por cédula
        ''' </summary>
        Public Function BuscarPorCedula(cedula As String) As Paciente
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_BuscarPacientePorCedula", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@Cedula", cedula)
                        conn.Open()

                        Using reader As SqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                Return MapearPaciente(reader)
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al buscar paciente: " & ex.Message, ex)
            End Try
            Return Nothing
        End Function

        ''' <summary>
        ''' Busca pacientes por nombre o cédula
        ''' </summary>
        Public Function BuscarPacientes(busqueda As String) As List(Of Paciente)
            Dim pacientes As New List(Of Paciente)
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_BuscarPacientes", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@Busqueda", busqueda)
                        conn.Open()

                        Using reader As SqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                pacientes.Add(MapearPaciente(reader))
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al buscar pacientes: " & ex.Message, ex)
            End Try
            Return pacientes
        End Function

        ''' <summary>
        ''' Mapea un SqlDataReader a un objeto Paciente
        ''' </summary>
        Private Function MapearPaciente(reader As SqlDataReader) As Paciente
            Dim paciente As New Paciente With {
                .PacienteID = Convert.ToInt32(reader("PacienteID")),
                .Cedula = reader("Cedula").ToString(),
                .Nombres = reader("Nombres").ToString(),
                .Apellidos = reader("Apellidos").ToString(),
                .FechaNacimiento = Convert.ToDateTime(reader("FechaNacimiento")),
                .Genero = reader("Genero").ToString(),
                .Telefono = If(IsDBNull(reader("Telefono")), "", reader("Telefono").ToString()),
                .Email = If(IsDBNull(reader("Email")), "", reader("Email").ToString()),
                .Direccion = If(IsDBNull(reader("Direccion")), "", reader("Direccion").ToString()),
                .TipoSangre = If(IsDBNull(reader("TipoSangre")), "", reader("TipoSangre").ToString()),
                .Alergias = If(IsDBNull(reader("Alergias")), "", reader("Alergias").ToString()),
                .FechaRegistro = Convert.ToDateTime(reader("FechaRegistro"))
            }
            Return paciente
        End Function
    End Class

    ''' <summary>
    ''' Clase para operaciones CRUD de Consultas Médicas
    ''' </summary>
    Public Class ConsultaDatos
        ''' <summary>
        ''' Inserta una nueva consulta médica
        ''' </summary>
        Public Function InsertarConsulta(consulta As ConsultaMedica) As Boolean
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_InsertarConsulta", conn)
                        cmd.CommandType = CommandType.StoredProcedure

                        cmd.Parameters.AddWithValue("@PacienteID", consulta.PacienteID)
                        cmd.Parameters.AddWithValue("@FechaConsulta", consulta.FechaConsulta)
                        cmd.Parameters.AddWithValue("@Diagnostico", If(String.IsNullOrEmpty(consulta.Diagnostico), DBNull.Value, consulta.Diagnostico))
                        cmd.Parameters.AddWithValue("@Sintomas", If(String.IsNullOrEmpty(consulta.Sintomas), DBNull.Value, consulta.Sintomas))
                        cmd.Parameters.AddWithValue("@Tratamiento", If(String.IsNullOrEmpty(consulta.Tratamiento), DBNull.Value, consulta.Tratamiento))
                        cmd.Parameters.AddWithValue("@Medicamentos", If(String.IsNullOrEmpty(consulta.Medicamentos), DBNull.Value, consulta.Medicamentos))
                        cmd.Parameters.AddWithValue("@Observaciones", If(String.IsNullOrEmpty(consulta.Observaciones), DBNull.Value, consulta.Observaciones))
                        cmd.Parameters.AddWithValue("@PresionArterial", If(String.IsNullOrEmpty(consulta.PresionArterial), DBNull.Value, consulta.PresionArterial))
                        cmd.Parameters.AddWithValue("@Temperatura", If(String.IsNullOrEmpty(consulta.Temperatura), DBNull.Value, consulta.Temperatura))
                        cmd.Parameters.AddWithValue("@Peso", If(consulta.Peso = 0, DBNull.Value, consulta.Peso))
                        cmd.Parameters.AddWithValue("@Altura", If(consulta.Altura = 0, DBNull.Value, consulta.Altura))
                        cmd.Parameters.AddWithValue("@ProximaCita", If(consulta.ProximaCita.HasValue, consulta.ProximaCita.Value, DBNull.Value))

                        conn.Open()
                        Dim resultado = cmd.ExecuteScalar()
                        If resultado IsNot Nothing Then
                            consulta.ConsultaID = Convert.ToInt32(resultado)
                            Return True
                        End If
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al insertar consulta: " & ex.Message, ex)
            End Try
            Return False
        End Function

        ''' <summary>
        ''' Obtiene el historial de consultas de un paciente
        ''' </summary>
        Public Function ObtenerHistorialPaciente(pacienteID As Integer) As List(Of ConsultaMedica)
            Dim consultas As New List(Of ConsultaMedica)
            Try
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    Using cmd As New SqlCommand("sp_ObtenerHistorialPaciente", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@PacienteID", pacienteID)
                        conn.Open()

                        Using reader As SqlDataReader = cmd.ExecuteReader()
                            While reader.Read()
                                consultas.Add(MapearConsulta(reader))
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Throw New Exception("Error al obtener historial: " & ex.Message, ex)
            End Try
            Return consultas
        End Function

        ''' <summary>
        ''' Mapea un SqlDataReader a un objeto ConsultaMedica
        ''' </summary>
        Private Function MapearConsulta(reader As SqlDataReader) As ConsultaMedica
            Dim consulta As New ConsultaMedica With {
                .ConsultaID = Convert.ToInt32(reader("ConsultaID")),
                .PacienteID = Convert.ToInt32(reader("PacienteID")),
                .FechaConsulta = Convert.ToDateTime(reader("FechaConsulta")),
                .Diagnostico = If(IsDBNull(reader("Diagnostico")), "", reader("Diagnostico").ToString()),
                .Sintomas = If(IsDBNull(reader("Sintomas")), "", reader("Sintomas").ToString()),
                .Tratamiento = If(IsDBNull(reader("Tratamiento")), "", reader("Tratamiento").ToString()),
                .Medicamentos = If(IsDBNull(reader("Medicamentos")), "", reader("Medicamentos").ToString()),
                .Observaciones = If(IsDBNull(reader("Observaciones")), "", reader("Observaciones").ToString()),
                .PresionArterial = If(IsDBNull(reader("PresionArterial")), "", reader("PresionArterial").ToString()),
                .Temperatura = If(IsDBNull(reader("Temperatura")), "", reader("Temperatura").ToString()),
                .Peso = If(IsDBNull(reader("Peso")), 0, Convert.ToDecimal(reader("Peso"))),
                .Altura = If(IsDBNull(reader("Altura")), 0, Convert.ToDecimal(reader("Altura"))),
                .FechaRegistro = Convert.ToDateTime(reader("FechaRegistro"))
            }

            If Not IsDBNull(reader("ProximaCita")) Then
                consulta.ProximaCita = Convert.ToDateTime(reader("ProximaCita"))
            End If

            Return consulta
        End Function
    End Class

    ''' <summary>
    ''' Clase para obtener estadísticas del sistema
    ''' </summary>
    Public Class EstadisticasDatos
        ''' <summary>
        ''' Obtiene las estadísticas generales del sistema
        ''' </summary>
        ''' <returns>Objeto Estadisticas con los totales de pacientes, hombres, mujeres y consultas</returns>
        Public Function ObtenerEstadisticas() As Estadisticas
            ' Crear una instancia de Estadisticas para almacenar los resultados
            Dim stats As New Estadisticas()
            Try
                ' Abrir una conexión a la base de datos
                Using conn As SqlConnection = ConexionBD.ObtenerConexion()
                    ' Crear el comando para ejecutar el procedimiento almacenado
                    Using cmd As New SqlCommand("sp_ObtenerEstadisticas", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        conn.Open()

                        ' Ejecutar el procedimiento y leer los resultados
                        Using reader As SqlDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                ' Asignar los valores obtenidos a la instancia de Estadisticas
                                stats.TotalPacientes = Convert.ToInt32(reader("TotalPacientes"))
                                stats.TotalHombres = Convert.ToInt32(reader("TotalHombres"))
                                stats.TotalMujeres = Convert.ToInt32(reader("TotalMujeres"))
                                stats.TotalConsultas = Convert.ToInt32(reader("TotalConsultas"))
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                ' Lanzar una excepción personalizada si ocurre un error
                Throw New Exception("Error al obtener estadísticas: " & ex.Message, ex)
            End Try
            ' Retornar el objeto Estadisticas con los datos obtenidos
            Return stats
        End Function
    End Class
End Namespace