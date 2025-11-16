' =============================================
' CAPA DE PRESENTACIÓN
' Archivo: InterfazForm.vb
' Formulario Principal del Sistema de Gestión Médica
' =============================================

Imports CapaEntidades.Entidades
Imports CapaNegocio.Negocio
' Imports System.Windows.Forms
Imports System.Linq

Public Class InterfazForm

#Region "Declaración de Variables y Objetos"

    ' =============================================
    ' OBJETOS DE LÓGICA DE NEGOCIO
    ' =============================================
    ' Estos objetos encapsulan la lógica de negocio y acceso a datos
    ' Permiten mantener la separación entre capas de la aplicación
    Private pacienteNegocio As New PacienteNegocio()
    Private consultaNegocio As New ConsultaNegocio()
    Private estadisticasNegocio As New EstadisticasNegocio()

    ' =============================================
    ' VARIABLES DE ESTADO DEL FORMULARIO
    ' =============================================

    ' Almacena el paciente seleccionado en la lista de pacientes (TabPage1)
    Private pacienteSeleccionado As Paciente = Nothing

    ' Almacena el paciente encontrado para registrar una nueva consulta (TabPage3)
    Private pacienteConsulta As Paciente = Nothing

    ' =============================================
    ' COLECCIÓN EN MEMORIA
    ' =============================================
    ' Lista temporal que almacena las consultas realizadas el día actual
    ' Se mantiene en memoria durante la sesión para visualización rápida
    Private consultasDelDia As New List(Of ConsultaDelDia)()

#End Region

#Region "Clase Interna ConsultaDelDia"

    ''' <summary>
    ''' Clase interna para representar las consultas del día actual
    ''' Utilizada para mostrar un resumen de las consultas en el DataGridView usando DataSet 
    ''' </summary>
    Private Class ConsultaDelDia
        ' Hora en formato "HH:mm" (ejemplo: "14:30")
        Public Property Hora As String

        ' Nombre completo del paciente
        Public Property Paciente As String

        ' Número de cédula del paciente
        Public Property Cedula As String

        ' Edad en formato texto (ejemplo: "35 años")
        Public Property Edad As String

        ' Diagnóstico registrado en la consulta
        Public Property Diagnostico As String

        ' Tratamiento prescrito en la consulta
        Public Property Tratamiento As String
    End Class

#End Region

#Region "Evento Load del Formulario"

    ''' <summary>
    ''' Evento que se ejecuta al cargar el formulario principal
    ''' Inicializa todos los controles y carga los datos iniciales
    ''' </summary>
    Private Sub InterfazForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Paso 1: Configurar todos los controles del formulario
            InicializarControles()

            ' Paso 2: Cargar lista de pacientes desde la base de datos
            CargarPacientes()

            ' Paso 3: Cargar estadísticas (contadores de pacientes)
            CargarEstadisticas()

            ' Paso 4: Inicializar la vista de consultas del día (vacía al inicio)
            CargarConsultasDelDia()

        Catch ex As Exception
            ' Mostrar mensaje de error si falla la inicialización
            MessageBox.Show($"Error al cargar el formulario: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "Inicialización de Controles"

    ''' <summary>
    ''' Inicializa y configura todos los controles del formulario
    ''' Establece propiedades, llena ComboBox y configura DataGridView
    ''' </summary>
    Private Sub InicializarControles()
        ' =============================================
        ' CONFIGURACIÓN DE COMBOBOX - GÉNERO (TAB REGISTRO)
        ' =============================================
        cboGenero.Items.Clear()
        cboGenero.Items.AddRange(New String() {"Masculino", "Femenino", "Otro"})

        ' =============================================
        ' CONFIGURACIÓN DE COMBOBOX - TIPO DE SANGRE (TAB REGISTRO)
        ' =============================================
        Dim tiposSangre As String() = {"A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"}
        cboTipoSangre.Items.Clear()
        cboTipoSangre.Items.AddRange(tiposSangre)

        ' =============================================
        ' CONFIGURACIÓN DE DATAGRIDVIEW
        ' =============================================
        ' Configurar grilla de pacientes (TabPage1)
        ConfigurarDataGridViewPacientes()

        ' Configurar grilla de historial/consultas del día (TabPage1 - panel derecho)
        ConfigurarDataGridViewConsultasDelDia()

        ' =============================================
        ' CONFIGURACIÓN DE DATETIMEPICKER
        ' =============================================
        ' La fecha de nacimiento no puede ser mayor a hoy
        dtpFechaNacimiento.MaxDate = DateTime.Today

        ' La fecha de consulta inicia con la fecha/hora actual
        dtpFechaConsulta.Value = DateTime.Now

        ' La próxima cita no puede ser anterior a hoy
        dtpProximaCita.MinDate = DateTime.Today
        dtpProximaCita.Enabled = False ' Deshabilitado hasta activar checkbox

        ' =============================================
        ' CONFIGURACIÓN DE CHECKBOX PRÓXIMA CITA
        ' =============================================
        ' Asociar evento para habilitar/deshabilitar el DateTimePicker
        AddHandler chkProximaCita.CheckedChanged, AddressOf chkProximaCita_CheckedChanged
    End Sub

    ''' <summary>
    ''' Configura las columnas y propiedades del DataGridView de Pacientes
    ''' Este control muestra la lista completa de pacientes registrados
    ''' </summary>
    Private Sub ConfigurarDataGridViewPacientes()
        ' Desactivar generación automática de columnas
        dgvPacientes.AutoGenerateColumns = False

        ' Configurar modo de selección (fila completa)
        dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPacientes.MultiSelect = False ' Solo una fila a la vez

        ' Configurar permisos de edición
        dgvPacientes.ReadOnly = True ' Solo lectura
        dgvPacientes.AllowUserToAddRows = False
        dgvPacientes.AllowUserToDeleteRows = False

        ' =============================================
        ' DEFINICIÓN DE COLUMNAS
        ' =============================================
        dgvPacientes.Columns.Clear()

        ' Columna PacienteID (oculta) - identificador único
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "PacienteID",
            .HeaderText = "ID",
            .DataPropertyName = "PacienteID",
            .Visible = False
        })

        ' Columna Cédula (visible)
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Cedula",
            .HeaderText = "Cédula",
            .DataPropertyName = "Cedula",
            .Width = 100
        })

        ' Columna Nombre Completo (visible)
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "NombreCompleto",
            .HeaderText = "Nombre Completo",
            .DataPropertyName = "NombreCompleto",
            .Width = 200
        })

        ' Columna Edad (visible)
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Edad",
            .HeaderText = "Edad",
            .DataPropertyName = "Edad",
            .Width = 60
        })

        ' Columna Género (visible)
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Genero",
            .HeaderText = "Género",
            .DataPropertyName = "Genero",
            .Width = 80
        })

        ' Columna Teléfono (visible)
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Telefono",
            .HeaderText = "Teléfono",
            .DataPropertyName = "Telefono",
            .Width = 100
        })

        ' =============================================
        ' ASOCIAR EVENTO DE SELECCIÓN
        ' =============================================
        ' Cuando el usuario selecciona una fila, se ejecuta dgvPacientes_SelectionChanged
        AddHandler dgvPacientes.SelectionChanged, AddressOf dgvPacientes_SelectionChanged
    End Sub

    ''' <summary>
    ''' Configura el DataGridView que muestra consultas del día o historial del paciente
    ''' Este control es dual: muestra consultas del día O historial según contexto
    ''' </summary>
    Private Sub ConfigurarDataGridViewConsultasDelDia()
        ' Título inicial del contenedor
        GroupBox3.Text = "📅 Consultas de Hoy"

        ' Configuración general
        dgvHistorial.AutoGenerateColumns = False
        dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistorial.MultiSelect = False
        dgvHistorial.ReadOnly = True
        dgvHistorial.AllowUserToAddRows = False
        dgvHistorial.AllowUserToDeleteRows = False
        dgvHistorial.RowHeadersVisible = False ' Ocultar columna de encabezados de fila

        ' =============================================
        ' DEFINICIÓN DE COLUMNAS
        ' =============================================
        dgvHistorial.Columns.Clear()

        ' Columna Hora
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Hora",
            .HeaderText = "Hora",
            .DataPropertyName = "Hora",
            .Width = 70
        })

        ' Columna Paciente
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Paciente",
            .HeaderText = "Paciente",
            .DataPropertyName = "Paciente",
            .Width = 180
        })

        ' Columna Cédula
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Cedula",
            .HeaderText = "Cédula",
            .DataPropertyName = "Cedula",
            .Width = 90
        })

        ' Columna Edad
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Edad",
            .HeaderText = "Edad",
            .DataPropertyName = "Edad",
            .Width = 50
        })

        ' Columna Diagnóstico (se expande para llenar espacio restante)
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Diagnostico",
            .HeaderText = "Diagnóstico",
            .DataPropertyName = "Diagnostico",
            .Width = 200,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })

        ' Columna Tratamiento (se expande para llenar espacio restante)
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Tratamiento",
            .HeaderText = "Tratamiento",
            .DataPropertyName = "Tratamiento",
            .Width = 200,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })
    End Sub

#End Region

#Region "TAB 1: Lista de Pacientes - Carga y Búsqueda"

    ''' <summary>
    ''' Carga todos los pacientes registrados en el DataGridView
    ''' Se ejecuta al inicio y cada vez que se modifica/elimina un paciente
    ''' </summary>
    Private Sub CargarPacientes()
        Try
            ' Obtener lista de pacientes desde la capa de negocio
            Dim pacientes = pacienteNegocio.ObtenerTodosPacientes()

            ' Limpiar origen de datos actual
            dgvPacientes.DataSource = Nothing

            ' Asignar nueva lista de pacientes
            dgvPacientes.DataSource = pacientes

        Catch ex As Exception
            MessageBox.Show($"Error al cargar pacientes: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Evento que se ejecuta cada vez que el usuario escribe en el campo de búsqueda
    ''' Filtra pacientes por cédula o nombre en tiempo real
    ''' </summary>
    Private Sub txtBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtBuscar.TextChanged
        Try
            ' Obtener texto de búsqueda sin espacios en blanco
            Dim busqueda As String = txtBuscar.Text.Trim()

            If String.IsNullOrWhiteSpace(busqueda) Then
                ' Si el campo está vacío, mostrar todos los pacientes
                CargarPacientes()
            Else
                ' Si hay texto, buscar pacientes que coincidan
                Dim pacientes = pacienteNegocio.BuscarPacientes(busqueda)
                dgvPacientes.DataSource = Nothing
                dgvPacientes.DataSource = pacientes
            End If

        Catch ex As Exception
            MessageBox.Show($"Error en la búsqueda: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Evento que se ejecuta cuando el usuario selecciona una fila del DataGridView
    ''' Muestra los detalles del paciente y carga su historial médico
    ''' </summary>
    Private Sub dgvPacientes_SelectionChanged(sender As Object, e As EventArgs)
        Try
            ' Verificar si hay una fila seleccionada
            If dgvPacientes.SelectedRows.Count > 0 Then
                ' Obtener el objeto Paciente de la fila seleccionada
                pacienteSeleccionado = TryCast(dgvPacientes.SelectedRows(0).DataBoundItem, Paciente)

                If pacienteSeleccionado IsNot Nothing Then
                    ' Mostrar detalles del paciente en el panel derecho
                    MostrarDetallesPaciente(pacienteSeleccionado)

                    ' Cargar historial médico del paciente
                    CargarHistorialPaciente(pacienteSeleccionado.PacienteID)
                End If
            Else
                ' Si no hay selección, mostrar consultas del día
                CargarConsultasDelDia()
            End If

        Catch ex As Exception
            ' Solo mostrar error si no es por limpieza de selección
            If Not ex.Message.Contains("PacienteID") Then
                MessageBox.Show($"Error al seleccionar paciente: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

#End Region

#Region "TAB 1: Lista de Pacientes - Detalles y Historial"

    ''' <summary>
    ''' Muestra los detalles del paciente seleccionado en las etiquetas del panel
    ''' </summary>
    ''' <param name="paciente">Objeto Paciente con la información a mostrar</param>
    Private Sub MostrarDetallesPaciente(paciente As Paciente)
        ' Información básica
        lblNombrePaciente.Text = paciente.NombreCompleto
        lblEdadPaciente.Text = $"{paciente.Edad} años"
        lblCedulaPaciente.Text = $"Cédula: {paciente.Cedula}"
        lblGeneroPaciente.Text = $"Género: {paciente.Genero}"

        ' Información de contacto (con valores por defecto si están vacíos)
        lblTelefonoPaciente.Text = $"Teléfono: {If(String.IsNullOrEmpty(paciente.Telefono), "No registrado", paciente.Telefono)}"
        lblEmailPaciente.Text = $"Email: {If(String.IsNullOrEmpty(paciente.Email), "No registrado", paciente.Email)}"
        lblDireccionPaciente.Text = $"Dirección: {If(String.IsNullOrEmpty(paciente.Direccion), "No registrada", paciente.Direccion)}"

        ' Información médica
        lblTipoSangrePaciente.Text = $"Tipo de Sangre: {If(String.IsNullOrEmpty(paciente.TipoSangre), "No registrado", paciente.TipoSangre)}"
        lblAlergiasPaciente.Text = $"Alergias: {If(String.IsNullOrEmpty(paciente.Alergias), "Ninguna", paciente.Alergias)}"

        Try
            Dim imcData = consultaNegocio.ObtenerIMCReciente(paciente.PacienteID)

            If imcData.TieneIMC Then
                ' Formatear el texto con IMC y clasificación
                lblIMCPaciente.Text = $"IMC: {imcData.IMC:F1} - {imcData.Clasificacion} (última medición: {imcData.FechaConsulta:dd/MM/yyyy})"

                ' Cambiar color según clasificación
                Select Case imcData.Clasificacion
                    Case "Peso normal"
                        lblIMCPaciente.ForeColor = Color.Green
                    Case "Bajo peso 💀"
                        lblIMCPaciente.ForeColor = Color.Blue
                    Case "Sobrepeso 🤦‍"
                        lblIMCPaciente.ForeColor = Color.Orange
                    Case "Obesidad I  🐷", "Obesidad II  🐷", "Obesidad III  🐷"
                        lblIMCPaciente.ForeColor = Color.Red
                    Case Else
                        lblIMCPaciente.ForeColor = Color.Black
                End Select

                lblIMCPaciente.Visible = True
            Else
                ' Si no tiene mediciones, mostrar mensaje
                lblIMCPaciente.Text = "IMC: Sin mediciones registradas"
                lblIMCPaciente.ForeColor = Color.Gray
                lblIMCPaciente.Visible = True
            End If

        Catch ex As Exception
            ' En caso de error, ocultar el label
            lblIMCPaciente.Text = "IMC: Error al obtener datos"
            lblIMCPaciente.ForeColor = Color.Red
            lblIMCPaciente.Visible = True
        End Try

    End Sub

    ''' <summary>
    ''' Carga el historial médico completo de un paciente
    ''' Obtiene todas las consultas registradas y las muestra en el DataGridView
    ''' </summary>
    ''' <param name="pacienteID">ID del paciente cuyo historial se desea cargar</param>
    Private Sub CargarHistorialPaciente(pacienteID As Integer)
        Try
            ' Actualizar título del GroupBox con el nombre del paciente
            If pacienteSeleccionado IsNot Nothing Then
                GroupBox3.Text = $"📋 Historial Médico - {pacienteSeleccionado.NombreCompleto}"
            End If

            ' Obtener historial desde la base de datos
            Dim historial = consultaNegocio.ObtenerHistorialPaciente(pacienteID)

            ' Lista para almacenar consultas formateadas
            Dim historialFormateado As New List(Of ConsultaDelDia)

            ' Procesar cada consulta del historial
            If historial IsNot Nothing Then
                For Each consulta In historial
                    Try
                        ' =============================================
                        ' EXTRAER FECHA DE LA CONSULTA
                        ' =============================================
                        Dim fechaTexto As String = "Sin fecha"

                        ' Opción 1: Verificar si es del tipo ConsultaMedica
                        If TypeOf consulta Is ConsultaMedica Then
                            Dim consultaMed As ConsultaMedica = DirectCast(consulta, ConsultaMedica)
                            If consultaMed.FechaConsulta <> Nothing Then
                                fechaTexto = consultaMed.FechaConsulta.ToString("dd/MM/yy HH:mm")
                            End If

                            ' Opción 2: Intentar obtener propiedad por reflexión
                        ElseIf consulta.GetType().GetProperty("FechaConsulta") IsNot Nothing Then
                            Dim fechaProp = consulta.GetType().GetProperty("FechaConsulta")
                            Dim fechaValor = fechaProp.GetValue(consulta)

                            If fechaValor IsNot Nothing Then
                                If TypeOf fechaValor Is DateTime Then
                                    fechaTexto = DirectCast(fechaValor, DateTime).ToString("dd/MM/yy HH:mm")
                                ElseIf TypeOf fechaValor Is Date Then
                                    fechaTexto = DirectCast(fechaValor, Date).ToString("dd/MM/yy HH:mm")
                                End If
                            End If
                        End If

                        ' =============================================
                        ' EXTRAER DIAGNÓSTICO
                        ' =============================================
                        Dim diagnosticoTexto As String = "Sin diagnóstico"

                        If TypeOf consulta Is ConsultaMedica Then
                            Dim consultaMed As ConsultaMedica = DirectCast(consulta, ConsultaMedica)
                            If Not String.IsNullOrEmpty(consultaMed.Diagnostico) Then
                                diagnosticoTexto = consultaMed.Diagnostico
                            End If
                        ElseIf consulta.GetType().GetProperty("Diagnostico") IsNot Nothing Then
                            Dim diagProp = consulta.GetType().GetProperty("Diagnostico")
                            Dim diagValor = diagProp.GetValue(consulta)
                            If diagValor IsNot Nothing AndAlso Not String.IsNullOrEmpty(diagValor.ToString()) Then
                                diagnosticoTexto = diagValor.ToString()
                            End If
                        End If

                        ' =============================================
                        ' EXTRAER TRATAMIENTO
                        ' =============================================
                        Dim tratamientoTexto As String = "Sin tratamiento"

                        If TypeOf consulta Is ConsultaMedica Then
                            Dim consultaMed As ConsultaMedica = DirectCast(consulta, ConsultaMedica)
                            If Not String.IsNullOrEmpty(consultaMed.Tratamiento) Then
                                tratamientoTexto = consultaMed.Tratamiento
                            End If
                        ElseIf consulta.GetType().GetProperty("Tratamiento") IsNot Nothing Then
                            Dim tratProp = consulta.GetType().GetProperty("Tratamiento")
                            Dim tratValor = tratProp.GetValue(consulta)
                            If tratValor IsNot Nothing AndAlso Not String.IsNullOrEmpty(tratValor.ToString()) Then
                                tratamientoTexto = tratValor.ToString()
                            End If
                        End If

                        ' =============================================
                        ' CREAR OBJETO PARA VISUALIZACIÓN
                        ' =============================================
                        Dim item As New ConsultaDelDia With {
                            .Hora = fechaTexto,
                            .Paciente = pacienteSeleccionado.NombreCompleto,
                            .Cedula = pacienteSeleccionado.Cedula,
                            .Edad = $"{pacienteSeleccionado.Edad} años",
                            .Diagnostico = diagnosticoTexto,
                            .Tratamiento = tratamientoTexto
                        }
                        historialFormateado.Add(item)

                    Catch ex As Exception
                        ' Si hay error en una consulta, continuar con las demás
                        Continue For
                    End Try
                Next
            End If

            ' =============================================
            ' MOSTRAR DATOS EN DATAGRIDVIEW
            ' =============================================
            ' Convertir lista a DataSet y enlazar al control
            Dim dsHistorial As DataSet = DataSetDesdeConsultasDelDia(historialFormateado)
            dgvHistorial.DataSource = dsHistorial.Tables(0)

            ' Actualizar título con contador de consultas
            If historialFormateado.Count = 0 Then
                GroupBox3.Text = $"📋 Historial Médico - {pacienteSeleccionado.NombreCompleto} (Sin consultas)"
            Else
                GroupBox3.Text = $"📋 Historial Médico - {pacienteSeleccionado.NombreCompleto} ({historialFormateado.Count})"
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al cargar historial: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' En caso de error, volver a mostrar consultas del día
            CargarConsultasDelDia()
        End Try
    End Sub

    ''' <summary>
    ''' Convierte una lista de ConsultaDelDia en un DataSet para enlazar a DataGridView
    ''' Esta conversión es necesaria para evitar problemas de binding con valores Nothing
    ''' </summary>
    ''' <param name="consultas">Lista de consultas a convertir</param>
    ''' <returns>DataSet con una tabla "Consultas" que contiene todas las filas</returns>
    Private Function DataSetDesdeConsultasDelDia(consultas As IEnumerable(Of ConsultaDelDia)) As DataSet
        ' Crear contenedor de datos
        Dim ds As New DataSet()
        Dim dt As New DataTable("Consultas")

        ' =============================================
        ' DEFINIR ESTRUCTURA DE LA TABLA
        ' =============================================
        dt.Columns.Add("Hora", GetType(String))
        dt.Columns.Add("Paciente", GetType(String))
        dt.Columns.Add("Cedula", GetType(String))
        dt.Columns.Add("Edad", GetType(String))
        dt.Columns.Add("Diagnostico", GetType(String))
        dt.Columns.Add("Tratamiento", GetType(String))

        ' =============================================
        ' LLENAR FILAS CON DATOS
        ' =============================================
        If consultas IsNot Nothing Then
            For Each c In consultas
                ' Usar operador If para valores por defecto (protección contra Nothing)
                Dim hora As String = If(c.Hora, String.Empty)
                Dim paciente As String = If(c.Paciente, String.Empty)
                Dim cedula As String = If(c.Cedula, String.Empty)
                Dim edad As String = If(c.Edad, String.Empty)
                Dim diagnostico As String = If(c.Diagnostico, String.Empty)
                Dim tratamiento As String = If(c.Tratamiento, String.Empty)

                ' Agregar fila a la tabla
                dt.Rows.Add(hora, paciente, cedula, edad, diagnostico, tratamiento)
            Next
        End If

        ' Agregar tabla al DataSet y devolver
        ds.Tables.Add(dt)
        Return ds
    End Function

    ''' <summary>
    ''' Carga y muestra las consultas realizadas el día actual
    ''' Se ejecuta cuando no hay paciente seleccionado o al iniciar la aplicación
    ''' </summary>
    Private Sub CargarConsultasDelDia()
        Try
            ' Actualizar título con contador
            GroupBox3.Text = $"📅 Consultas de Hoy ({consultasDelDia.Count})"

            ' Ordenar consultas por hora (más reciente primero)
            Dim listaOrdenada = consultasDelDia.OrderByDescending(Function(c) c.Hora).ToList()

            ' Convertir a DataSet y mostrar
            Dim ds As DataSet = DataSetDesdeConsultasDelDia(listaOrdenada)
            dgvHistorial.DataSource = ds.Tables(0)

        Catch ex As Exception
            MessageBox.Show($"Error al cargar consultas del día: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "TAB 1: Lista de Pacientes - Modificar y Eliminar"

    ''' <summary>
    ''' Evento del botón Modificar Paciente
    ''' Abre un formulario de edición con los datos del paciente seleccionado
    ''' </summary>
    Private Sub btnModificarPaciente_Click(sender As Object, e As EventArgs) Handles btnModificarPaciente.Click
        Try
            ' Validar que haya un paciente seleccionado
            If pacienteSeleccionado Is Nothing Then
                MessageBox.Show("Por favor, seleccione un paciente.",
                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Abrir formulario de edición
            Dim formEditar As New FormEditarPaciente(pacienteSeleccionado)

            ' Si el usuario confirma los cambios
            If formEditar.ShowDialog() = DialogResult.OK Then
                ' Recargar lista de pacientes y estadísticas
                CargarPacientes()
                CargarEstadisticas()
                MessageBox.Show("Paciente actualizado exitosamente.",
                              "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al modificar paciente: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Evento del botón Eliminar Paciente
    ''' Elimina el paciente seleccionado previa confirmación del usuario
    ''' </summary>
    Private Sub btnEliminarPaciente_Click(sender As Object, e As EventArgs) Handles btnEliminarPaciente.Click
        Try
            ' Validar que haya un paciente seleccionado
            If pacienteSeleccionado Is Nothing Then
                MessageBox.Show("Por favor, seleccione un paciente.",
                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Confirmar eliminación
            Dim resultado As DialogResult = MessageBox.Show(
                $"¿Está seguro de eliminar al paciente {pacienteSeleccionado.NombreCompleto}?{vbCrLf}Esta acción no se puede deshacer.",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            ' Si el usuario confirma
            If resultado = DialogResult.Yes Then
                ' Intentar eliminar desde la capa de negocio
                Dim respuesta = pacienteNegocio.EliminarPaciente(pacienteSeleccionado.PacienteID)

                If respuesta.Exito Then
                    ' Eliminación exitosa
                    MessageBox.Show(respuesta.Mensaje, "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Limpiar selección y actualizar vistas
                    pacienteSeleccionado = Nothing
                    CargarPacientes()
                    CargarEstadisticas()
                    LimpiarDetallesPaciente()
                Else
                    ' Error en la eliminación
                    MessageBox.Show(respuesta.Mensaje, "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al eliminar paciente: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Limpia los campos de detalles del paciente y vuelve a mostrar consultas del día
    ''' </summary>
    Private Sub LimpiarDetallesPaciente()
        ' Restablecer etiquetas a valores por defecto
        lblNombrePaciente.Text = "Seleccione un paciente"
        lblEdadPaciente.Text = "0 años"
        lblCedulaPaciente.Text = "Cédula: "
        lblGeneroPaciente.Text = "Género: "
        lblTelefonoPaciente.Text = "Teléfono: "
        lblEmailPaciente.Text = "Email: "
        lblDireccionPaciente.Text = "Dirección: "
        lblTipoSangrePaciente.Text = "Tipo de Sangre: "
        lblAlergiasPaciente.Text = "Alergias: "

        ' =============================================
        ' NUEVO: LIMPIAR IMC
        ' =============================================
        lblIMCPaciente.Text = "IMC: No disponible"
        lblIMCPaciente.ForeColor = Color.Gray
        lblIMCPaciente.Visible = False

        ' Volver a mostrar consultas del día
        CargarConsultasDelDia()

        ' Volver a mostrar consultas del día
        CargarConsultasDelDia()
    End Sub

#End Region

#Region "TAB 2: Registrar Paciente"

    ''' <summary>
    ''' Evento del botón Registrar Paciente
    ''' Valida los datos ingresados y registra un nuevo paciente en el sistema
    ''' </summary>
    Private Sub btnRegistrarPaciente_Click(sender As Object, e As EventArgs) Handles btnRegistrarPaciente.Click
        Try
            ' =============================================
            ' CREAR OBJETO PACIENTE CON DATOS DEL FORMULARIO
            ' =============================================
            Dim paciente As New Paciente With {
                .Cedula = txtCedula.Text.Trim(),
                .Nombres = txtNombres.Text.Trim(),
                .Apellidos = txtApellidos.Text.Trim(),
                .FechaNacimiento = dtpFechaNacimiento.Value.Date,
                .Genero = If(cboGenero.SelectedItem?.ToString(), ""),
                .Telefono = txtTelefono.Text.Trim(),
                .Email = txtEmail.Text.Trim(),
                .Direccion = txtDireccion.Text.Trim(),
                .TipoSangre = If(cboTipoSangre.SelectedItem?.ToString(), ""),
                .Alergias = txtAlergias.Text.Trim()
            }

            ' =============================================
            ' ENVIAR A CAPA DE NEGOCIO PARA VALIDACIÓN Y REGISTRO
            ' =============================================
            Dim resultado = pacienteNegocio.RegistrarPaciente(paciente)

            If resultado.Exito Then
                ' Registro exitoso
                MessageBox.Show(resultado.Mensaje, "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Limpiar formulario
                LimpiarFormularioRegistro()

                ' Actualizar lista y estadísticas
                CargarPacientes()
                CargarEstadisticas()

                ' Cambiar a la pestaña de lista para ver el paciente registrado
                TabControl1.SelectedIndex = 0
            Else
                ' Error de validación o registro
                MessageBox.Show(resultado.Mensaje, "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al registrar paciente: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Limpia todos los campos del formulario de registro de pacientes
    ''' Restablece controles a sus valores por defecto
    ''' </summary>
    Private Sub LimpiarFormularioRegistro()
        ' Limpiar campos de texto
        txtCedula.Clear()
        txtNombres.Clear()
        txtApellidos.Clear()
        txtTelefono.Clear()
        txtEmail.Clear()
        txtDireccion.Clear()
        txtAlergias.Clear()

        ' Resetear ComboBox
        cboGenero.SelectedIndex = -1
        cboTipoSangre.SelectedIndex = -1

        ' Restablecer fecha a hoy
        dtpFechaNacimiento.Value = DateTime.Today
    End Sub

#End Region

#Region "TAB 3: Nueva Consulta - Búsqueda de Paciente"

    ''' <summary>
    ''' Evento del botón Buscar Paciente en la pestaña de nueva consulta
    ''' Busca un paciente por cédula para registrar una consulta médica
    ''' </summary>
    Private Sub btnBuscarPacienteConsulta_Click(sender As Object, e As EventArgs) Handles btnBuscarPacienteConsulta.Click
        Try
            ' Obtener cédula ingresada
            Dim cedula As String = txtCedulaNuevaConsulta.Text.Trim()

            ' Validar que se haya ingresado una cédula
            If String.IsNullOrWhiteSpace(cedula) Then
                MessageBox.Show("Por favor, ingrese una cédula.",
                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Buscar paciente en la base de datos
            pacienteConsulta = pacienteNegocio.BuscarPorCedula(cedula)

            If pacienteConsulta IsNot Nothing Then
                ' Paciente encontrado - mostrar información
                lblNombrePacienteConsulta.Text = $"✓ Paciente: {pacienteConsulta.NombreCompleto} ({pacienteConsulta.Edad} años)"
                lblNombrePacienteConsulta.Visible = True
                MessageBox.Show("Paciente encontrado.", "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                ' Paciente no encontrado
                lblNombrePacienteConsulta.Visible = False
                MessageBox.Show("No se encontró ningún paciente con esa cédula.",
                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al buscar paciente: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#End Region

#Region "TAB 3: Nueva Consulta - Registro"

    ''' <summary>
    ''' Evento del CheckBox Próxima Cita
    ''' Habilita o deshabilita el DateTimePicker de próxima cita según el estado del checkbox
    ''' </summary>
    Private Sub chkProximaCita_CheckedChanged(sender As Object, e As EventArgs)
        ' Habilitar DateTimePicker solo si el checkbox está marcado
        dtpProximaCita.Enabled = chkProximaCita.Checked
    End Sub

    ''' <summary>
    ''' Evento del botón Registrar Consulta
    ''' Valida los datos y registra una nueva consulta médica en el sistema
    ''' </summary>
    Private Sub btnRegistrarConsulta_Click(sender As Object, e As EventArgs) Handles btnRegistrarConsulta.Click
        Try
            ' Validar que se haya buscado y seleccionado un paciente
            If pacienteConsulta Is Nothing Then
                MessageBox.Show("Primero debe buscar y seleccionar un paciente.",
                              "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' =============================================
            ' CREAR OBJETO CONSULTA CON DATOS DEL FORMULARIO
            ' =============================================
            Dim consulta As New ConsultaMedica With {
                .PacienteID = pacienteConsulta.PacienteID,
                .FechaConsulta = dtpFechaConsulta.Value,
                .Diagnostico = txtDiagnostico.Text.Trim(),
                .Sintomas = txtSintomas.Text.Trim(),
                .Tratamiento = txtTratamiento.Text.Trim(),
                .Medicamentos = txtMedicamentos.Text.Trim(),
                .Observaciones = txtObservaciones.Text.Trim(),
                .PresionArterial = txtPresionArterial.Text.Trim(),
                .Temperatura = txtTemperatura.Text.Trim()
            }

            ' =============================================
            ' CONVERTIR Y ASIGNAR VALORES NUMÉRICOS
            ' =============================================
            ' Peso (validar que sea un número decimal válido)
            Dim peso As Decimal
            If Decimal.TryParse(txtPeso.Text, peso) Then
                consulta.Peso = peso
            End If

            ' Altura (validar que sea un número decimal válido)
            Dim altura As Decimal
            If Decimal.TryParse(txtAltura.Text, altura) Then
                consulta.Altura = altura
            End If

            ' =============================================
            ' ASIGNAR PRÓXIMA CITA (SI ESTÁ MARCADA)
            ' =============================================
            If chkProximaCita.Checked Then
                consulta.ProximaCita = dtpProximaCita.Value
            End If

            ' =============================================
            ' REGISTRAR CONSULTA EN BASE DE DATOS
            ' =============================================
            Dim resultado = consultaNegocio.RegistrarConsulta(consulta)

            If resultado.Exito Then
                ' =============================================
                ' AGREGAR A LISTA DE CONSULTAS DEL DÍA (SI ES HOY)
                ' =============================================
                If consulta.FechaConsulta.Date = DateTime.Today Then
                    AgregarConsultaDelDia(pacienteConsulta, consulta)
                End If

                ' Mostrar mensaje de éxito
                MessageBox.Show(resultado.Mensaje, "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Limpiar formulario
                LimpiarFormularioConsulta()

                ' Cambiar a la pestaña de lista para ver la consulta registrada
                TabControl1.SelectedIndex = 0
            Else
                ' Error de validación o registro
                MessageBox.Show(resultado.Mensaje, "Advertencia",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error al registrar consulta: {ex.Message}",
                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Agrega una consulta a la lista en memoria de consultas del día
    ''' Solo se agregan consultas con fecha del día actual
    ''' </summary>
    ''' <param name="paciente">Paciente de la consulta</param>
    ''' <param name="consulta">Datos de la consulta registrada</param>
    Private Sub AgregarConsultaDelDia(paciente As Paciente, consulta As ConsultaMedica)
        ' Crear objeto ConsultaDelDia para visualización
        Dim nuevaConsulta As New ConsultaDelDia With {
            .Hora = consulta.FechaConsulta.ToString("HH:mm"),
            .Paciente = paciente.NombreCompleto,
            .Cedula = paciente.Cedula,
            .Edad = $"{paciente.Edad} años",
            .Diagnostico = If(String.IsNullOrEmpty(consulta.Diagnostico), "Sin diagnóstico", consulta.Diagnostico),
            .Tratamiento = If(String.IsNullOrEmpty(consulta.Tratamiento), "Sin tratamiento", consulta.Tratamiento)
        }

        ' Agregar a la lista en memoria
        consultasDelDia.Add(nuevaConsulta)

        ' Actualizar vista de consultas del día
        CargarConsultasDelDia()
    End Sub

    ''' <summary>
    ''' Limpia todos los campos del formulario de nueva consulta
    ''' Restablece controles a sus valores por defecto
    ''' </summary>
    Private Sub LimpiarFormularioConsulta()
        ' Limpiar búsqueda de paciente
        txtCedulaNuevaConsulta.Clear()
        lblNombrePacienteConsulta.Visible = False
        lblNombrePacienteConsulta.Text = ""
        pacienteConsulta = Nothing

        ' Restablecer fecha/hora actual
        dtpFechaConsulta.Value = DateTime.Now

        ' Limpiar campos de texto de la consulta
        txtDiagnostico.Clear()
        txtSintomas.Clear()
        txtTratamiento.Clear()
        txtMedicamentos.Clear()
        txtObservaciones.Clear()

        ' Limpiar signos vitales
        txtPresionArterial.Clear()
        txtTemperatura.Clear()
        txtPeso.Clear()
        txtAltura.Clear()

        ' Resetear próxima cita
        chkProximaCita.Checked = False
        dtpProximaCita.Value = DateTime.Today
    End Sub

#End Region

#Region "Estadísticas"

    ''' <summary>
    ''' Carga las estadísticas generales del sistema
    ''' Muestra contadores de: Total de pacientes, Hombres y Mujeres
    ''' </summary>
    Private Sub CargarEstadisticas()
        Try
            ' Obtener estadísticas desde la capa de negocio
            Dim stats = estadisticasNegocio.ObtenerEstadisticas()

            ' Actualizar etiquetas con los valores obtenidos
            lblTotalPacientes.Text = stats.TotalPacientes.ToString()
            lblTotalHombres.Text = stats.TotalHombres.ToString()
            lblTotalMujeres.Text = stats.TotalMujeres.ToString()

        Catch ex As Exception
            ' En caso de error, mostrar valores en 0
            lblTotalPacientes.Text = "0"
            lblTotalHombres.Text = "0"
            lblTotalMujeres.Text = "0"
        End Try
    End Sub

    Private Function GetDebuggerDisplay() As String
        Return ToString()
    End Function








#End Region

End Class