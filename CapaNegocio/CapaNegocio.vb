' =============================================
' CAPA DE NEGOCIO
' Archivo: CapaNegocio.vb
' =============================================

Imports System.Text.RegularExpressions
Imports CapaDatos.Datos
Imports CapaEntidades.Entidades


Namespace Negocio
    ''' <summary>
    ''' Clase para la lógica de negocio de Pacientes
    ''' </summary>
    Public Class PacienteNegocio
        Private ReadOnly _pacienteDatos As New PacienteDatos()

        ''' <summary>
        ''' Registra un nuevo paciente con validaciones
        ''' </summary>
        Public Function RegistrarPaciente(paciente As Paciente) As (Exito As Boolean, Mensaje As String)
            Try
                ' Validaciones
                Dim validacion = ValidarPaciente(paciente)
                If Not validacion.EsValido Then
                    Return (False, validacion.Mensaje)
                End If

                ' Verificar si ya existe un paciente con esa cédula
                Dim pacienteExistente = _pacienteDatos.BuscarPorCedula(paciente.Cedula)
                If pacienteExistente IsNot Nothing Then
                    Return (False, "Ya existe un paciente registrado con esa cédula.")
                End If

                ' Insertar paciente
                Dim resultado = _pacienteDatos.InsertarPaciente(paciente)
                If resultado Then
                    Return (True, "Paciente registrado exitosamente.")
                Else
                    Return (False, "No se pudo registrar el paciente.")
                End If

            Catch ex As Exception
                Return (False, $"Error al registrar paciente: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Actualiza los datos de un paciente con validaciones
        ''' </summary>
        Public Function ActualizarPaciente(paciente As Paciente) As (Exito As Boolean, Mensaje As String)
            Try
                ' Validaciones
                Dim validacion = ValidarPaciente(paciente)
                If Not validacion.EsValido Then
                    Return (False, validacion.Mensaje)
                End If

                ' Actualizar paciente
                Dim resultado = _pacienteDatos.ActualizarPaciente(paciente)
                If resultado Then
                    Return (True, "Paciente actualizado exitosamente.")
                Else
                    Return (False, "No se pudo actualizar el paciente.")
                End If

            Catch ex As Exception
                Return (False, $"Error al actualizar paciente: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Elimina un paciente
        ''' </summary>
        Public Function EliminarPaciente(pacienteID As Integer) As (Exito As Boolean, Mensaje As String)
            Try
                If pacienteID <= 0 Then
                    Return (False, "ID de paciente inválido.")
                End If

                Dim resultado = _pacienteDatos.EliminarPaciente(pacienteID)
                If resultado Then
                    Return (True, "Paciente eliminado exitosamente.")
                Else
                    Return (False, "No se pudo eliminar el paciente.")
                End If

            Catch ex As Exception
                Return (False, $"Error al eliminar paciente: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Obtiene todos los pacientes
        ''' </summary>
        Public Function ObtenerTodosPacientes() As List(Of Paciente)
            Try
                Return _pacienteDatos.ObtenerTodosPacientes()
            Catch ex As Exception
                Throw New Exception($"Error al obtener pacientes: {ex.Message}", ex)
            End Try
        End Function

        ''' <summary>
        ''' Busca un paciente por cédula
        ''' </summary>
        Public Function BuscarPorCedula(cedula As String) As Paciente
            Try
                If String.IsNullOrWhiteSpace(cedula) Then
                    Return Nothing
                End If
                Return _pacienteDatos.BuscarPorCedula(cedula.Trim())
            Catch ex As Exception
                Throw New Exception($"Error al buscar paciente: {ex.Message}", ex)
            End Try
        End Function

        ''' <summary>
        ''' Busca pacientes por nombre o cédula
        ''' </summary>
        Public Function BuscarPacientes(busqueda As String) As List(Of Paciente)
            Try
                If String.IsNullOrWhiteSpace(busqueda) Then
                    Return ObtenerTodosPacientes()
                End If
                Return _pacienteDatos.BuscarPacientes(busqueda.Trim())
            Catch ex As Exception
                Throw New Exception($"Error al buscar pacientes: {ex.Message}", ex)
            End Try
        End Function

        ''' <summary>
        ''' Valida los datos de un paciente
        ''' </summary>
        Private Function ValidarPaciente(paciente As Paciente) As (EsValido As Boolean, Mensaje As String)
            ' Validar cédula
            If String.IsNullOrWhiteSpace(paciente.Cedula) Then
                Return (False, "La cédula es obligatoria.")
            End If

            If paciente.Cedula.Length < 8 Or paciente.Cedula.Length > 20 Then
                Return (False, "La cédula debe tener entre 8 y 20 caracteres.")
            End If

            ' Validar nombres
            If String.IsNullOrWhiteSpace(paciente.Nombres) Then
                Return (False, "Los nombres son obligatorios.")
            End If

            If paciente.Nombres.Length < 2 Or paciente.Nombres.Length > 100 Then
                Return (False, "Los nombres deben tener entre 2 y 100 caracteres.")
            End If

            ' Validar apellidos
            If String.IsNullOrWhiteSpace(paciente.Apellidos) Then
                Return (False, "Los apellidos son obligatorios.")
            End If

            If paciente.Apellidos.Length < 2 Or paciente.Apellidos.Length > 100 Then
                Return (False, "Los apellidos deben tener entre 2 y 100 caracteres.")
            End If

            ' Validar fecha de nacimiento
            If paciente.FechaNacimiento > DateTime.Today Then
                Return (False, "La fecha de nacimiento no puede ser futura.")
            End If

            If paciente.FechaNacimiento < DateTime.Today.AddYears(-120) Then
                Return (False, "La fecha de nacimiento no es válida.")
            End If

            ' Validar género
            If String.IsNullOrWhiteSpace(paciente.Genero) Then
                Return (False, "El género es obligatorio.")
            End If

            ' Validar email si está presente
            If Not String.IsNullOrWhiteSpace(paciente.Email) Then
                If Not ValidarEmail(paciente.Email) Then
                    Return (False, "El formato del email no es válido.")
                End If
            End If

            Return (True, String.Empty)
        End Function

        ''' <summary>
        ''' Valida el formato de un email
        ''' </summary>
        Private Function ValidarEmail(email As String) As Boolean
            Try
                Dim patron As String = "^[^@\s]+@[^@\s]+\.[^@\s]+$"
                Return Regex.IsMatch(email, patron, RegexOptions.IgnoreCase)
            Catch
                Return False
            End Try
        End Function
    End Class

    ''' <summary>
    ''' Clase para la lógica de negocio de Consultas Médicas
    ''' </summary>
    Public Class ConsultaNegocio
        Private ReadOnly _consultaDatos As New ConsultaDatos()

        ''' <summary>
        ''' Registra una nueva consulta médica con validaciones
        ''' </summary>
        Public Function RegistrarConsulta(consulta As ConsultaMedica) As (Exito As Boolean, Mensaje As String)
            Try
                ' Validaciones
                Dim validacion = ValidarConsulta(consulta)
                If Not validacion.EsValido Then
                    Return (False, validacion.Mensaje)
                End If

                ' Insertar consulta
                Dim resultado = _consultaDatos.InsertarConsulta(consulta)
                If resultado Then
                    Return (True, "Consulta registrada exitosamente.")
                Else
                    Return (False, "No se pudo registrar la consulta.")
                End If

            Catch ex As Exception
                Return (False, $"Error al registrar consulta: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Obtiene el historial de consultas de un paciente
        ''' </summary>
        Public Function ObtenerHistorialPaciente(pacienteID As Integer) As List(Of ConsultaMedica)
            Try
                If pacienteID <= 0 Then
                    Return New List(Of ConsultaMedica)()
                End If
                Return _consultaDatos.ObtenerHistorialPaciente(pacienteID)
            Catch ex As Exception
                Throw New Exception($"Error al obtener historial: {ex.Message}", ex)
            End Try
        End Function

        ''' <summary>
        ''' Valida los datos de una consulta médica
        ''' </summary>
        Private Function ValidarConsulta(consulta As ConsultaMedica) As (EsValido As Boolean, Mensaje As String)
            ' Validar paciente
            If consulta.PacienteID <= 0 Then
                Return (False, "Debe seleccionar un paciente válido.")
            End If

            ' Validar fecha de consulta
            If consulta.FechaConsulta > DateTime.Now Then
                Return (False, "La fecha de consulta no puede ser futura.")
            End If

            ' Validar que al menos un campo importante esté completo
            If String.IsNullOrWhiteSpace(consulta.Diagnostico) AndAlso
               String.IsNullOrWhiteSpace(consulta.Sintomas) AndAlso
               String.IsNullOrWhiteSpace(consulta.Tratamiento) Then
                Return (False, "Debe completar al menos el diagnóstico, síntomas o tratamiento.")
            End If

            ' Validar valores numéricos si están presentes
            If consulta.Peso < 0 Or consulta.Peso > 500 Then
                Return (False, "El peso debe estar entre 0 y 500 kg.")
            End If

            If consulta.Altura < 0 Or consulta.Altura > 300 Then
                Return (False, "La altura debe estar entre 0 y 300 cm.")
            End If

            ' Validar próxima cita si está presente
            If consulta.ProximaCita.HasValue AndAlso consulta.ProximaCita.Value < DateTime.Today Then
                Return (False, "La próxima cita no puede ser en el pasado.")
            End If

            Return (True, String.Empty)
        End Function

        ''' <summary>
        ''' Obtiene el IMC más reciente de un paciente
        ''' </summary>
        ''' <param name="pacienteID">ID del paciente</param>
        ''' <returns>Tupla con IMC, clasificación y fecha de última medición</returns>
        Public Function ObtenerIMCReciente(pacienteID As Integer) As (IMC As Decimal, Clasificacion As String, FechaConsulta As DateTime, TieneIMC As Boolean)
            Try
                If pacienteID <= 0 Then
                    Return (0, "Sin datos", Nothing, False)
                End If

                ' Obtener el historial de consultas del paciente
                Dim consultas = _consultaDatos.ObtenerHistorialPaciente(pacienteID)

                ' Buscar la consulta más reciente con peso y altura registrados
                Dim consultaConIMC = consultas _
            .Where(Function(c) c.Peso > 0 AndAlso c.Altura > 0) _
            .OrderByDescending(Function(c) c.FechaConsulta) _
            .FirstOrDefault()

                If consultaConIMC IsNot Nothing Then
                    Dim imc As Decimal = consultaConIMC.IMC
                    Dim clasificacion As String = ClasificarIMC(imc)
                    Return (imc, clasificacion, consultaConIMC.FechaConsulta, True)
                Else
                    Return (0, "Sin mediciones", Nothing, False)
                End If

            Catch ex As Exception
                Throw New Exception($"Error al obtener IMC: {ex.Message}", ex)
            End Try
        End Function

        ''' <summary>
        ''' Clasifica el IMC según estándares de la OMS
        ''' </summary>
        ''' <param name="imc">Valor del IMC a clasificar</param>
        ''' <returns>Clasificación textual del IMC</returns>
        Private Function ClasificarIMC(imc As Decimal) As String
            If imc < 18.5 Then
                Return "Bajo peso 💀"
            ElseIf imc >= 18.5 AndAlso imc < 25 Then
                Return "Peso normal 👍"
            ElseIf imc >= 25 AndAlso imc < 30 Then
                Return "Sobrepeso 🤦‍"
            ElseIf imc >= 30 AndAlso imc < 35 Then
                Return "Obesidad I  🐷"
            ElseIf imc >= 35 AndAlso imc < 40 Then
                Return "Obesidad II  🐷"
            Else
                Return "Obesidad III  🐷"
            End If
        End Function

    End Class

    ''' <summary>
    ''' Clase para la lógica de negocio de Estadísticas
    ''' </summary>
    Public Class EstadisticasNegocio
        Private ReadOnly _estadisticasDatos As New EstadisticasDatos()

        ''' <summary>
        ''' Obtiene las estadísticas del sistema
        ''' </summary>
        Public Function ObtenerEstadisticas() As Estadisticas
            Try
                Return _estadisticasDatos.ObtenerEstadisticas()
            Catch ex As Exception
                Throw New Exception($"Error al obtener estadísticas: {ex.Message}", ex)
            End Try
        End Function
    End Class
End Namespace