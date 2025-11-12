' =============================================
' FORMULARIO EDITAR PACIENTE
' Archivo: FormEditarPaciente.vb
' =============================================

Imports CapaEntidades.Entidades
Imports CapaNegocio.Negocio

Public Class FormEditarPaciente
    Private paciente As Paciente
    Private pacienteNegocio As New PacienteNegocio()

    ''' <summary>
    ''' Constructor con parámetro de paciente
    ''' </summary>
    Public Sub New(pacienteAEditar As Paciente)
        InitializeComponent()
        Me.paciente = pacienteAEditar
    End Sub

    ''' <summary>
    ''' Evento Load del formulario
    ''' </summary>
    Private Sub FormEditarPaciente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            InicializarControles()
            CargarDatosPaciente()
        Catch ex As Exception
            MessageBox.Show($"Error al cargar el formulario: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Inicializa los controles del formulario
    ''' </summary>
    Private Sub InicializarControles()
        ' Configurar ComboBox de Género
        cboGeneroEditar.Items.Clear()
        cboGeneroEditar.Items.AddRange(New String() {"Masculino", "Femenino", "Otro"})

        ' Configurar ComboBox de Tipo de Sangre
        Dim tiposSangre As String() = {"A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"}
        cboTipoSangreEditar.Items.Clear()
        cboTipoSangreEditar.Items.AddRange(tiposSangre)

        ' Configurar DateTimePicker
        dtpFechaNacimientoEditar.MaxDate = DateTime.Today
    End Sub

    ''' <summary>
    ''' Carga los datos del paciente en los controles
    ''' </summary>
    Private Sub CargarDatosPaciente()
        If paciente Is Nothing Then
            MessageBox.Show("No se proporcionó información del paciente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
            Return
        End If

        txtCedulaEditar.Text = paciente.Cedula
        txtNombresEditar.Text = paciente.Nombres
        txtApellidosEditar.Text = paciente.Apellidos
        dtpFechaNacimientoEditar.Value = paciente.FechaNacimiento

        ' Seleccionar género
        If Not String.IsNullOrEmpty(paciente.Genero) Then
            Dim index As Integer = cboGeneroEditar.Items.IndexOf(paciente.Genero)
            If index >= 0 Then
                cboGeneroEditar.SelectedIndex = index
            End If
        End If

        txtTelefonoEditar.Text = paciente.Telefono
        txtEmailEditar.Text = paciente.Email
        txtDireccionEditar.Text = paciente.Direccion

        ' Seleccionar tipo de sangre
        If Not String.IsNullOrEmpty(paciente.TipoSangre) Then
            Dim index As Integer = cboTipoSangreEditar.Items.IndexOf(paciente.TipoSangre)
            If index >= 0 Then
                cboTipoSangreEditar.SelectedIndex = index
            End If
        End If

        txtAlergiasEditar.Text = paciente.Alergias
    End Sub

    ''' <summary>
    ''' Botón Guardar Cambios
    ''' </summary>
    Private Sub btnGuardarCambios_Click(sender As Object, e As EventArgs) Handles btnGuardarCambios.Click
        Try
            ' Actualizar los datos del paciente
            paciente.Cedula = txtCedulaEditar.Text.Trim()
            paciente.Nombres = txtNombresEditar.Text.Trim()
            paciente.Apellidos = txtApellidosEditar.Text.Trim()
            paciente.FechaNacimiento = dtpFechaNacimientoEditar.Value.Date
            paciente.Genero = If(cboGeneroEditar.SelectedItem?.ToString(), "")
            paciente.Telefono = txtTelefonoEditar.Text.Trim()
            paciente.Email = txtEmailEditar.Text.Trim()
            paciente.Direccion = txtDireccionEditar.Text.Trim()
            paciente.TipoSangre = If(cboTipoSangreEditar.SelectedItem?.ToString(), "")
            paciente.Alergias = txtAlergiasEditar.Text.Trim()

            ' Guardar cambios
            Dim resultado = pacienteNegocio.ActualizarPaciente(paciente)
            If resultado.Exito Then
                MessageBox.Show(resultado.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Else
                MessageBox.Show(resultado.Mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show($"Error al guardar cambios: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' <summary>
    ''' Botón Cancelar
    ''' </summary>
    Private Sub btnCancelarEdicion_Click(sender As Object, e As EventArgs) Handles btnCancelarEdicion.Click
        Dim resultado As DialogResult = MessageBox.Show(
            "¿Está seguro de cancelar? Se perderán los cambios no guardados.",
            "Confirmar Cancelación",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If resultado = DialogResult.Yes Then
            Me.DialogResult = DialogResult.Cancel
            Me.Close()
        End If
    End Sub
End Class