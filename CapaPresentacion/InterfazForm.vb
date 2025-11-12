' =============================================
' CAPA DE PRESENTACIÓN
' Archivo: InterfazForm.vb
' Formulario Principal del Sistema
' =============================================

Imports CapaEntidades.Entidades
Imports CapaNegocio.Negocio
Imports System.Windows.Forms

Public Class InterfazForm
    Private pacienteNegocio As New PacienteNegocio()
    Private consultaNegocio As New ConsultaNegocio()
    Private estadisticasNegocio As New EstadisticasNegocio()
    Private pacienteSeleccionado As Paciente = Nothing
    Private pacienteConsulta As Paciente = Nothing
    Private cboGeneroEditar As ComboBox
    Private cboTipoSangreEditar As ComboBox

    ' Dataset temporal para consultas del día (solo en memoria)
    Private consultasDelDia As New List(Of ConsultaDelDia)()

    ''' <summary>
    ''' Clase para representar las consultas del día
    ''' </summary>
    Private Class ConsultaDelDia
        Public Property Hora As String
        Public Property Paciente As String
        Public Property Cedula As String
        Public Property Edad As String
        Public Property Diagnostico As String
        Public Property Tratamiento As String
    End Class

    ''' <summary>
    ''' Evento Load del formulario
    ''' </summary>
    Private Sub InterfazForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            InicializarControles()
            CargarPacientes()
            CargarEstadisticas()
            CargarConsultasDelDia()
        Catch ex As Exception
            MessageBox.Show($"Error al cargar el formulario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Inicializa los controles del formulario
    ''' </summary>
    Private Sub InicializarControles()
        If cboGeneroEditar Is Nothing Then
            cboGeneroEditar = New ComboBox()
        End If
        If cboTipoSangreEditar Is Nothing Then
            cboTipoSangreEditar = New ComboBox()
        End If

        ' Configurar ComboBox de Género
        cboGenero.Items.Clear()
        cboGenero.Items.AddRange(New String() {"Masculino", "Femenino", "Otro"})

        cboGeneroEditar.Items.Clear()
        cboGeneroEditar.Items.AddRange(New String() {"Masculino", "Femenino", "Otro"})

        ' Configurar ComboBox de Tipo de Sangre
        Dim tiposSangre As String() = {"A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"}
        cboTipoSangre.Items.Clear()
        cboTipoSangre.Items.AddRange(tiposSangre)

        cboTipoSangreEditar.Items.Clear()
        cboTipoSangreEditar.Items.AddRange(tiposSangre)

        ' Configurar DataGridView de Pacientes
        ConfigurarDataGridViewPacientes()

        ' Configurar DataGridView de Consultas del Día (antes era historial)
        ConfigurarDataGridViewConsultasDelDia()

        ' Configurar DateTimePickers
        dtpFechaNacimiento.MaxDate = DateTime.Today
        dtpFechaConsulta.Value = DateTime.Now
        dtpProximaCita.MinDate = DateTime.Today
        dtpProximaCita.Enabled = False

        ' Configurar CheckBox
        AddHandler chkProximaCita.CheckedChanged, AddressOf chkProximaCita_CheckedChanged
    End Sub

    ''' <summary>
    ''' Configura el DataGridView de Pacientes
    ''' </summary>
    Private Sub ConfigurarDataGridViewPacientes()
        dgvPacientes.AutoGenerateColumns = False
        dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPacientes.MultiSelect = False
        dgvPacientes.ReadOnly = True
        dgvPacientes.AllowUserToAddRows = False
        dgvPacientes.AllowUserToDeleteRows = False

        dgvPacientes.Columns.Clear()
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "PacienteID", .HeaderText = "ID", .DataPropertyName = "PacienteID", .Visible = False})
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Cedula", .HeaderText = "Cédula", .DataPropertyName = "Cedula", .Width = 100})
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "NombreCompleto", .HeaderText = "Nombre Completo", .DataPropertyName = "NombreCompleto", .Width = 200})
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Edad", .HeaderText = "Edad", .DataPropertyName = "Edad", .Width = 60})
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Genero", .HeaderText = "Género", .DataPropertyName = "Genero", .Width = 80})
        dgvPacientes.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Telefono", .HeaderText = "Teléfono", .DataPropertyName = "Telefono", .Width = 100})

        ' Evento de selección
        AddHandler dgvPacientes.SelectionChanged, AddressOf dgvPacientes_SelectionChanged
    End Sub

    ''' <summary>
    ''' Configura el DataGridView para mostrar las Consultas del Día o Historial del Paciente
    ''' </summary>
    Private Sub ConfigurarDataGridViewConsultasDelDia()
        ' Mantener el título dinámico
        GroupBox3.Text = "📅 Consultas de Hoy"

        dgvHistorial.AutoGenerateColumns = False
        dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvHistorial.MultiSelect = False
        dgvHistorial.ReadOnly = True
        dgvHistorial.AllowUserToAddRows = False
        dgvHistorial.AllowUserToDeleteRows = False
        dgvHistorial.RowHeadersVisible = False

        dgvHistorial.Columns.Clear()
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Hora",
            .HeaderText = "Hora",
            .DataPropertyName = "Hora",
            .Width = 70
        })
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Paciente",
            .HeaderText = "Paciente",
            .DataPropertyName = "Paciente",
            .Width = 180
        })
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Cedula",
            .HeaderText = "Cédula",
            .DataPropertyName = "Cedula",
            .Width = 90
        })
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Edad",
            .HeaderText = "Edad",
            .DataPropertyName = "Edad",
            .Width = 50
        })
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "Diagnostico",
            .HeaderText = "Diagnóstico",
            .DataPropertyName = "Diagnostico",
            .Width = 200,
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        })
        dgvHistorial.Columns.Add(New DataGridViewTextBoxColumn With {
          .Name = "Tratamiento",
          .HeaderText = "Tratamiento",
          .DataPropertyName = "Tratamiento",
          .Width = 200,
          .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
      })
    End Sub

    ' =============================================
    ' TAB 1: LISTA DE PACIENTES
    ' =============================================

    ''' <summary>
    ''' Carga todos los pacientes en el DataGridView
    ''' </summary>
    Private Sub CargarPacientes()
        Try
            Dim pacientes = pacienteNegocio.ObtenerTodosPacientes()
            dgvPacientes.DataSource = Nothing
            dgvPacientes.DataSource = pacientes
        Catch ex As Exception
            MessageBox.Show($"Error al cargar pacientes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Evento de cambio de texto en el campo de búsqueda
    ''' </summary>
    Private Sub txtBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtBuscar.TextChanged
        Try
            Dim busqueda As String = txtBuscar.Text.Trim()
            If String.IsNullOrWhiteSpace(busqueda) Then
                CargarPacientes()
            Else
                Dim pacientes = pacienteNegocio.BuscarPacientes(busqueda)
                dgvPacientes.DataSource = Nothing
                dgvPacientes.DataSource = pacientes
            End If
        Catch ex As Exception
            MessageBox.Show($"Error en la búsqueda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Evento de cambio de selección en el DataGridView de pacientes
    ''' </summary>
    Private Sub dgvPacientes_SelectionChanged(sender As Object, e As EventArgs)
        Try
            If dgvPacientes.SelectedRows.Count > 0 Then
                pacienteSeleccionado = TryCast(dgvPacientes.SelectedRows(0).DataBoundItem, Paciente)
                If pacienteSeleccionado IsNot Nothing Then
                    MostrarDetallesPaciente(pacienteSeleccionado)
                    ' Cargar historial del paciente seleccionado
                    CargarHistorialPaciente(pacienteSeleccionado.PacienteID)
                End If
            Else
                ' Si no hay selección, mostrar consultas del día
                CargarConsultasDelDia()
            End If
        Catch ex As Exception
            ' Mostrar error solo si es relevante (no mostrar en caso de limpieza de selección)
            If ex.Message.Contains("PacienteID") = False Then
                MessageBox.Show($"Error al seleccionar paciente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Try
    End Sub

    ''' <summary>
    ''' Muestra los detalles del paciente seleccionado
    ''' </summary>
    Private Sub MostrarDetallesPaciente(paciente As Paciente)
        lblNombrePaciente.Text = paciente.NombreCompleto
        lblEdadPaciente.Text = $"{paciente.Edad} años"
        lblCedulaPaciente.Text = $"Cédula: {paciente.Cedula}"
        lblGeneroPaciente.Text = $"Género: {paciente.Genero}"
        lblTelefonoPaciente.Text = $"Teléfono: {If(String.IsNullOrEmpty(paciente.Telefono), "No registrado", paciente.Telefono)}"
        lblEmailPaciente.Text = $"Email: {If(String.IsNullOrEmpty(paciente.Email), "No registrado", paciente.Email)}"
        lblDireccionPaciente.Text = $"Dirección: {If(String.IsNullOrEmpty(paciente.Direccion), "No registrada", paciente.Direccion)}"
        lblTipoSangrePaciente.Text = $"Tipo de Sangre: {If(String.IsNullOrEmpty(paciente.TipoSangre), "No registrado", paciente.TipoSangre)}"
        lblAlergiasPaciente.Text = $"Alergias: {If(String.IsNullOrEmpty(paciente.Alergias), "Ninguna", paciente.Alergias)}"
    End Sub

    ''' <summary>
    ''' Carga el historial médico de un paciente dado por su ID y lo muestra en el DataGridView.
    ''' Este método:
    '''  - Actualiza el título del GroupBox según el paciente seleccionado.
    '''  - Recupera el historial desde la capa de negocio.
    '''  - Recorre cada registro del historial, intenta obtener la fecha y diagnóstico (por tipo o reflexión).
    '''  - (Actualmente la construcción de la lista formateada está comentada porque se usa DataSet para llenar el DataGridView).
    '''  - Convierte la lista formateada a DataSet y enlaza al DataGridView.
    '''  - Actualiza el título con el número de consultas encontradas.
    ''' </summary>
    Private Sub CargarHistorialPaciente(pacienteID As Integer)
        Try
            ' Si hay un paciente seleccionado, actualizar el título del GroupBox con su nombre.
            If pacienteSeleccionado IsNot Nothing Then
                GroupBox3.Text = $"📋 Historial Médico - {pacienteSeleccionado.NombreCompleto}"
            End If

            ' Obtener historial de la base de datos a través de la capa de negocio.
            Dim historial = consultaNegocio.ObtenerHistorialPaciente(pacienteID)

            ' Crear una lista temporal donde se almacenarán las consultas formateadas para mostrar.
            Dim historialFormateado As New List(Of ConsultaDelDia)

            ' Si la consulta a la BD devolvió resultados, recorrerlos para formatearlos.
            If historial IsNot Nothing Then
                For Each consulta In historial
                    Try
                        ' Valor por defecto si no se puede determinar la fecha.
                        Dim fechaTexto As String = "Sin fecha"

                        ' Intentar obtener la fecha de la consulta comprobando primero si el tipo es ConsultaMedica.
                        If TypeOf consulta Is ConsultaMedica Then ' then significa que es de ese tipo de clase que hereda
                            Dim consultaMed As ConsultaMedica = DirectCast(consulta, ConsultaMedica)
                            ' Si la fecha no es Nothing, formatearla como "dd/MM/yy HH:mm".
                            If consultaMed.FechaConsulta <> Nothing Then
                                fechaTexto = consultaMed.FechaConsulta.ToString("dd/MM/yy HH:mm")
                            End If
                        ElseIf consulta.GetType().GetProperty("FechaConsulta") IsNot Nothing Then
                            ' Si no es ConsultaMedica, intentar obtener la propiedad FechaConsulta vía reflexión.
                            Dim fechaProp = consulta.GetType().GetProperty("FechaConsulta")
                            Dim fechaValor = fechaProp.GetValue(consulta)
                            If fechaValor IsNot Nothing Then
                                ' Comprobar tipos comunes DateTime/Date y formatear.
                                If TypeOf fechaValor Is DateTime Then
                                    fechaTexto = DirectCast(fechaValor, DateTime).ToString("dd/MM/yy HH:mm")
                                ElseIf TypeOf fechaValor Is Date Then
                                    fechaTexto = DirectCast(fechaValor, Date).ToString("dd/MM/yy HH:mm")
                                End If
                            End If
                        End If

                        ' Obtener el texto del diagnóstico con valor por defecto si está vacío.
                        Dim diagnosticoTexto As String = "Sin diagnóstico"
                        If TypeOf consulta Is ConsultaMedica Then
                            Dim consultaMed As ConsultaMedica = DirectCast(consulta, ConsultaMedica)
                            If Not String.IsNullOrEmpty(consultaMed.Diagnostico) Then
                                diagnosticoTexto = consultaMed.Diagnostico
                            End If
                        ElseIf consulta.GetType().GetProperty("Diagnostico") IsNot Nothing Then
                            ' Si el objeto no es ConsultaMedica, intentar leer la propiedad Diagnostico por reflexión.
                            Dim diagProp = consulta.GetType().GetProperty("Diagnostico")
                            Dim diagValor = diagProp.GetValue(consulta)
                            If diagValor IsNot Nothing AndAlso Not String.IsNullOrEmpty(diagValor.ToString()) Then
                                diagnosticoTexto = diagValor.ToString()
                            End If
                        End If

                        Dim tratamientoTexto As String = "sin tratamiento"
                        If TypeOf consulta Is ConsultaMedica Then
                            Dim consultaMed As ConsultaMedica = DirectCast(consulta, ConsultaMedica)
                            If Not String.IsNullOrEmpty(consultaMed.Tratamiento) Then
                                tratamientoTexto = consultaMed.Tratamiento
                            End If
                        ElseIf consulta.GetType().GetProperty("Tratamiento") IsNot Nothing Then
                            ' Si el objeto no es ConsultaMedica, intentar leer la propiedad Diagnostico por reflexión.
                            Dim diagProp = consulta.GetType().GetProperty("Tratamiento")
                            Dim diagValor = diagProp.GetValue(consulta)
                            If diagValor IsNot Nothing AndAlso Not String.IsNullOrEmpty(diagValor.ToString()) Then
                                tratamientoTexto = diagValor.ToString()
                            End If
                        End If

                        ' Nota: la siguiente sección originalmente construía objetos ConsultaDelDia
                        ' y los añadía a 'historialFormateado'. Está comentada porque en esta
                        ' versión se usa un DataSet para llenar el DataGridView (según comentario del autor).
                        ' Se deja la lógica de construcción explicada aquí por si se desea reactivar:
                        '
                        Dim item As New ConsultaDelDia With {
                             .Hora = fechaTexto,
                            .Paciente = pacienteSeleccionado.NombreCompleto,
                             .Cedula = pacienteSeleccionado.Cedula,
                            .Edad = $"{pacienteSeleccionado.Edad} años",
                            .Diagnostico = diagnosticoTexto,
                            .Tratamiento = tratamientoTexto
                         }
                        historialFormateado.Add(item)
                        '
                        ' Si se re-activa, cada objeto representará una fila que luego se convertirá a DataSet.

                    Catch ex As Exception
                        ' Si hay un error procesando una consulta individual, continuar con la siguiente.
                        ' Esto evita que una entrada malformada impida mostrar el resto del historial.
                        Continue For
                    End Try
                Next
            End If

            ' Convertir la lista formateada (aunque pueda estar vacía) a un DataSet y enlazarlo al DataGridView.
            ' DataSetDesdeConsultasDelDia crea una tabla con columnas: Hora, Paciente, Cedula, Edad, Diagnostico, Tratamiento.
            Dim dsHistorial As DataSet = DataSetDesdeConsultasDelDia(historialFormateado)
            dgvHistorial.DataSource = dsHistorial.Tables(0)

            ' Actualizar el título del GroupBox con el contador de consultas encontradas.
            If historialFormateado.Count = 0 Then
                ' Si no hay entradas formateadas, indicar que no hay consultas.
                GroupBox3.Text = $"📋 Historial Médico - {pacienteSeleccionado.NombreCompleto} (Sin consultas)"
            Else
                ' Mostrar el número de consultas en el título.
                GroupBox3.Text = $"📋 Historial Médico - {pacienteSeleccionado.NombreCompleto} ({historialFormateado.Count})"
            End If

        Catch ex As Exception
            ' Mostrar un mensaje de error si la carga del historial falla por completo.
            MessageBox.Show($"Error al cargar historial: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ' En caso de error al cargar historial, volver a mostrar las consultas del día como fallback.
            CargarConsultasDelDia()
        End Try
    End Sub

    ''' <summary>
    ''' Convierte una lista de ConsultaDelDia en un DataSet con una tabla llamada "Consultas".
    ''' </summary>
     ' PSEUDOCÓDIGO (plan detallado antes de la implementación):
    ' 1. Crear un nuevo DataSet llamado ds y una DataTable llamada "Consultas".
    ' 2. Definir columnas en la DataTable: Hora, Paciente, Cedula, Edad, Diagnostico, Tratamiento.
    ' 3. Si la colección de consultas no es Nothing:
    '    3.1. Iterar cada objeto ConsultaDelDia en la colección.
    '    3.2. Para cada campo del objeto, proteger contra valores Nothing utilizando un valor por defecto (String.Empty).
    '    3.3. Añadir una fila a la DataTable con los valores seguros.
    ' 4. Añadir la DataTable al DataSet.
    ' 5. Devolver el DataSet resultante.
    '
    ' NOTA: Todo el pseudocódigo anterior está representado como comentarios; a continuación se implementa la función.
    Private Function DataSetDesdeConsultasDelDia(consultas As IEnumerable(Of ConsultaDelDia)) As DataSet
        ' Crear el contenedor principal que representará el conjunto de datos en memoria.
        Dim ds As New DataSet()

        ' Crear una tabla en memoria que contendrá las filas de consultas.
        Dim dt As New DataTable("Consultas")

        ' -------------------------------------------------------------
        ' Definir las columnas de la tabla "Consultas".
        ' Cada columna se define con un nombre y un tipo CLR (aquí todos String).
        ' - "Hora": hora de la consulta (formateada como texto "HH:mm" o cadena vacía).
        ' - "Paciente": nombre completo del paciente.
        ' - "Cedula": cédula del paciente.
        ' - "Edad": edad del paciente (p. ej. "30 años").
        ' - "Diagnostico": texto del diagnóstico o indicador por defecto.
        ' - "Tratamiento": texto del tratamiento o cadena vacía si no existe.
        ' -------------------------------------------------------------
        dt.Columns.Add("Hora", GetType(String))
        dt.Columns.Add("Paciente", GetType(String))
        dt.Columns.Add("Cedula", GetType(String))
        dt.Columns.Add("Edad", GetType(String))
        dt.Columns.Add("Diagnostico", GetType(String))
        dt.Columns.Add("Tratamiento", GetType(String))

        ' -------------------------------------------------------------
        ' Llenar filas: recorrer la colección de consultas y añadir cada una
        ' como una fila nueva en la DataTable. Se usan valores seguros para
        ' evitar excepciones si alguna propiedad es Nothing.
        ' -------------------------------------------------------------
        If consultas IsNot Nothing Then
            For Each c In consultas
                ' Para cada campo, asignar un valor por defecto si es Nothing.
                ' Uso de If(valor, valorPorDefecto) para proteger contra Nothing.
                ' Esto evita NullReferenceException al añadir filas al DataTable.
                Dim hora As String = If(c.Hora, String.Empty)                ' Hora de la consulta (ej. "09:30")
                Dim paciente As String = If(c.Paciente, String.Empty)        ' Nombre completo del paciente
                Dim cedula As String = If(c.Cedula, String.Empty)            ' Cédula del paciente
                Dim edad As String = If(c.Edad, String.Empty)                ' Edad en texto (ej. "45 años")
                Dim diagnostico As String = If(c.Diagnostico, String.Empty)  ' Diagnóstico o "Sin diagnóstico"
                Dim tratamiento As String = If(c.Tratamiento, String.Empty)  ' Tratamiento o cadena vacía

                ' Añadir la fila a la tabla con el orden de columnas definido arriba.
                dt.Rows.Add(hora, paciente, cedula, edad, diagnostico, tratamiento)
            Next
        End If

        ' Añadir la tabla al DataSet y devolver el DataSet completo.
        ' El DataSet puede ser asignado como DataSource de un DataGridView.
        ds.Tables.Add(dt)

        Return ds
    End Function
    ''' <summary>
    ''' Carga las consultas del día desde la lista en memoria (ahora usando DataSet)
    ''' </summary>
    Private Sub CargarConsultasDelDia()
        Try
            ' Cambiar el título del GroupBox
            GroupBox3.Text = $"📅 Consultas de Hoy ({consultasDelDia.Count})"

            Dim listaOrdenada = consultasDelDia.OrderByDescending(Function(c) c.Hora).ToList()
            Dim ds As DataSet = DataSetDesdeConsultasDelDia(listaOrdenada)

            dgvHistorial.DataSource = ds.Tables(0)

        Catch ex As Exception
            MessageBox.Show($"Error al cargar consultas del día: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botón Modificar Paciente
    ''' </summary>
    Private Sub btnModificarPaciente_Click(sender As Object, e As EventArgs) Handles btnModificarPaciente.Click
        Try
            If pacienteSeleccionado Is Nothing Then
                MessageBox.Show("Por favor, seleccione un paciente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim formEditar As New FormEditarPaciente(pacienteSeleccionado)
            If formEditar.ShowDialog() = DialogResult.OK Then
                CargarPacientes()
                CargarEstadisticas()
                MessageBox.Show("Paciente actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al modificar paciente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botón Eliminar Paciente
    ''' </summary>
    Private Sub btnEliminarPaciente_Click(sender As Object, e As EventArgs) Handles btnEliminarPaciente.Click
        Try
            If pacienteSeleccionado Is Nothing Then
                MessageBox.Show("Por favor, seleccione un paciente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim resultado As DialogResult = MessageBox.Show(
                $"¿Está seguro de eliminar al paciente {pacienteSeleccionado.NombreCompleto}?{vbCrLf}Esta acción no se puede deshacer.",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If resultado = DialogResult.Yes Then
                Dim respuesta = pacienteNegocio.EliminarPaciente(pacienteSeleccionado.PacienteID)
                If respuesta.Exito Then
                    MessageBox.Show(respuesta.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    pacienteSeleccionado = Nothing
                    CargarPacientes()
                    CargarEstadisticas()
                    LimpiarDetallesPaciente()
                Else
                    MessageBox.Show(respuesta.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al eliminar paciente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Limpia los detalles del paciente
    ''' </summary>
    Private Sub LimpiarDetallesPaciente()
        lblNombrePaciente.Text = "Seleccione un paciente"
        lblEdadPaciente.Text = "0 años"
        lblCedulaPaciente.Text = "Cédula: "
        lblGeneroPaciente.Text = "Género: "
        lblTelefonoPaciente.Text = "Teléfono: "
        lblEmailPaciente.Text = "Email: "
        lblDireccionPaciente.Text = "Dirección: "
        lblTipoSangrePaciente.Text = "Tipo de Sangre: "
        lblAlergiasPaciente.Text = "Alergias: "

        ' Volver a mostrar consultas del día
        CargarConsultasDelDia()
    End Sub

    ' =============================================
    ' TAB 2: REGISTRAR PACIENTE
    ' =============================================

    ''' <summary>
    ''' Botón Registrar Paciente
    ''' </summary>
    Private Sub btnRegistrarPaciente_Click(sender As Object, e As EventArgs) Handles btnRegistrarPaciente.Click
        Try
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

            Dim resultado = pacienteNegocio.RegistrarPaciente(paciente)
            If resultado.Exito Then
                MessageBox.Show(resultado.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarFormularioRegistro()
                CargarPacientes()
                CargarEstadisticas()
                TabControl1.SelectedIndex = 0
            Else
                MessageBox.Show(resultado.Mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al registrar paciente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Limpia el formulario de registro
    ''' </summary>
    Private Sub LimpiarFormularioRegistro()
        txtCedula.Clear()
        txtNombres.Clear()
        txtApellidos.Clear()
        txtTelefono.Clear()
        txtEmail.Clear()
        txtDireccion.Clear()
        txtAlergias.Clear()
        cboGenero.SelectedIndex = -1
        cboTipoSangre.SelectedIndex = -1
        dtpFechaNacimiento.Value = DateTime.Today
    End Sub

    ' =============================================
    ' TAB 3: NUEVA CONSULTA
    ' =============================================

    ''' <summary>
    ''' Botón Buscar Paciente para Consulta
    ''' </summary>
    Private Sub btnBuscarPacienteConsulta_Click(sender As Object, e As EventArgs) Handles btnBuscarPacienteConsulta.Click
        Try
            Dim cedula As String = txtCedulaNuevaConsulta.Text.Trim()
            If String.IsNullOrWhiteSpace(cedula) Then
                MessageBox.Show("Por favor, ingrese una cédula.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            pacienteConsulta = pacienteNegocio.BuscarPorCedula(cedula)
            If pacienteConsulta IsNot Nothing Then
                lblNombrePacienteConsulta.Text = $"✓ Paciente: {pacienteConsulta.NombreCompleto} ({pacienteConsulta.Edad} años)"
                lblNombrePacienteConsulta.Visible = True
                MessageBox.Show("Paciente encontrado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                lblNombrePacienteConsulta.Visible = False
                MessageBox.Show("No se encontró ningún paciente con esa cédula.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al buscar paciente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Evento CheckedChanged del CheckBox Próxima Cita
    ''' </summary>
    Private Sub chkProximaCita_CheckedChanged(sender As Object, e As EventArgs)
        dtpProximaCita.Enabled = chkProximaCita.Checked
    End Sub

    ''' <summary>
    ''' Botón Registrar Consulta
    ''' </summary>
    Private Sub btnRegistrarConsulta_Click(sender As Object, e As EventArgs) Handles btnRegistrarConsulta.Click
        Try
            If pacienteConsulta Is Nothing Then
                MessageBox.Show("Primero debe buscar y seleccionar un paciente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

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

            ' Convertir valores numéricos
            Dim peso As Decimal
            If Decimal.TryParse(txtPeso.Text, peso) Then
                consulta.Peso = peso
            End If

            Dim altura As Decimal
            If Decimal.TryParse(txtAltura.Text, altura) Then
                consulta.Altura = altura
            End If

            ' Próxima cita
            If chkProximaCita.Checked Then
                consulta.ProximaCita = dtpProximaCita.Value
            End If

            Dim resultado = consultaNegocio.RegistrarConsulta(consulta)
            If resultado.Exito Then
                ' Agregar a la lista en memoria solo si es del día de hoy
                If consulta.FechaConsulta.Date = DateTime.Today Then
                    AgregarConsultaDelDia(pacienteConsulta, consulta)
                End If

                MessageBox.Show(resultado.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimpiarFormularioConsulta()

                ' Cambiar a la pestaña de lista para ver la consulta registrada
                TabControl1.SelectedIndex = 0
            Else
                MessageBox.Show(resultado.Mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al registrar consulta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Agrega una consulta a la lista del día
    ''' </summary>
    Private Sub AgregarConsultaDelDia(paciente As Paciente, consulta As ConsultaMedica)
        Dim nuevaConsulta As New ConsultaDelDia With {
            .Hora = consulta.FechaConsulta.ToString("HH:mm"),
            .Paciente = paciente.NombreCompleto,
            .Cedula = paciente.Cedula,
            .Edad = $"{paciente.Edad} años",
            .Diagnostico = If(String.IsNullOrEmpty(consulta.Diagnostico), "Sin diagnóstico", consulta.Diagnostico)
        }

        consultasDelDia.Add(nuevaConsulta)
        CargarConsultasDelDia()
    End Sub

    ''' <summary>
    ''' Limpia el formulario de consulta
    ''' </summary>
    Private Sub LimpiarFormularioConsulta()
        txtCedulaNuevaConsulta.Clear()
        lblNombrePacienteConsulta.Visible = False
        lblNombrePacienteConsulta.Text = ""
        pacienteConsulta = Nothing

        dtpFechaConsulta.Value = DateTime.Now
        txtDiagnostico.Clear()
        txtSintomas.Clear()
        txtTratamiento.Clear()
        txtMedicamentos.Clear()
        txtObservaciones.Clear()
        txtPresionArterial.Clear()
        txtTemperatura.Clear()
        txtPeso.Clear()
        txtAltura.Clear()
        chkProximaCita.Checked = False
        dtpProximaCita.Value = DateTime.Today
    End Sub

    ' =============================================
    ' ESTADÍSTICAS
    ' =============================================

    ''' <summary>
    ''' Carga las estadísticas del sistema
    ''' </summary>
    Private Sub CargarEstadisticas()
        Try
            Dim stats = estadisticasNegocio.ObtenerEstadisticas()
            lblTotalPacientes.Text = stats.TotalPacientes.ToString()
            lblTotalHombres.Text = stats.TotalHombres.ToString()
            lblTotalMujeres.Text = stats.TotalMujeres.ToString()
        Catch ex As Exception
            lblTotalPacientes.Text = "0"
            lblTotalHombres.Text = "0"
            lblTotalMujeres.Text = "0"
        End Try
    End Sub


End Class