<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class InterfazForm
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtBuscar = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.dgvPacientes = New System.Windows.Forms.DataGridView()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.btnEliminarPaciente = New System.Windows.Forms.Button()
        Me.btnModificarPaciente = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.lblAlergiasPaciente = New System.Windows.Forms.Label()
        Me.lblTipoSangrePaciente = New System.Windows.Forms.Label()
        Me.lblDireccionPaciente = New System.Windows.Forms.Label()
        Me.lblEmailPaciente = New System.Windows.Forms.Label()
        Me.lblTelefonoPaciente = New System.Windows.Forms.Label()
        Me.lblGeneroPaciente = New System.Windows.Forms.Label()
        Me.lblCedulaPaciente = New System.Windows.Forms.Label()
        Me.lblEdadPaciente = New System.Windows.Forms.Label()
        Me.lblNombrePaciente = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.dgvHistorial = New System.Windows.Forms.DataGridView()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.btnRegistrarPaciente = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.txtAlergias = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.cboTipoSangre = New System.Windows.Forms.ComboBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtDireccion = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.txtTelefono = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.cboGenero = New System.Windows.Forms.ComboBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.dtpFechaNacimiento = New System.Windows.Forms.DateTimePicker()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtApellidos = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtNombres = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtCedula = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.btnRegistrarConsulta = New System.Windows.Forms.Button()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.dtpProximaCita = New System.Windows.Forms.DateTimePicker()
        Me.chkProximaCita = New System.Windows.Forms.CheckBox()
        Me.txtAltura = New System.Windows.Forms.TextBox()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.txtPeso = New System.Windows.Forms.TextBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.txtTemperatura = New System.Windows.Forms.TextBox()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.txtPresionArterial = New System.Windows.Forms.TextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.txtObservaciones = New System.Windows.Forms.TextBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.txtMedicamentos = New System.Windows.Forms.TextBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtTratamiento = New System.Windows.Forms.TextBox()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.txtSintomas = New System.Windows.Forms.TextBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtDiagnostico = New System.Windows.Forms.TextBox()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.dtpFechaConsulta = New System.Windows.Forms.DateTimePicker()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.lblNombrePacienteConsulta = New System.Windows.Forms.Label()
        Me.btnBuscarPacienteConsulta = New System.Windows.Forms.Button()
        Me.txtCedulaNuevaConsulta = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cboGeneroNuevaConsulta = New System.Windows.Forms.ComboBox()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblTotalPacientes = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblTotalHombres = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblTotalMujeres = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblIMCPaciente = New System.Windows.Forms.Label()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvPacientes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvHistorial, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.GroupBox6.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        Me.Panel7.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.TabControl1.Location = New System.Drawing.Point(0, 120)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1384, 680)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.TabPage1.Controls.Add(Me.SplitContainer1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 26)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(10)
        Me.TabPage1.Size = New System.Drawing.Size(1376, 650)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "  📋 Lista de Pacientes  "
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(10, 10)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.GroupBox1)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.GroupBox2)
        Me.SplitContainer1.Panel2.Controls.Add(Me.GroupBox3)
        Me.SplitContainer1.Size = New System.Drawing.Size(1356, 630)
        Me.SplitContainer1.SplitterDistance = 672
        Me.SplitContainer1.TabIndex = 0
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtBuscar)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.dgvPacientes)
        Me.GroupBox1.Controls.Add(Me.Panel4)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(15)
        Me.GroupBox1.Size = New System.Drawing.Size(672, 630)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Pacientes Registrados"
        '
        'txtBuscar
        '
        Me.txtBuscar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtBuscar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtBuscar.Location = New System.Drawing.Point(18, 60)
        Me.txtBuscar.Name = "txtBuscar"
        Me.txtBuscar.Size = New System.Drawing.Size(636, 25)
        Me.txtBuscar.TabIndex = 3
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label13.Location = New System.Drawing.Point(18, 35)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(174, 15)
        Me.Label13.TabIndex = 2
        Me.Label13.Text = "🔍 Buscar por cédula o nombre:"
        '
        'dgvPacientes
        '
        Me.dgvPacientes.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvPacientes.BackgroundColor = System.Drawing.Color.White
        Me.dgvPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPacientes.Location = New System.Drawing.Point(18, 100)
        Me.dgvPacientes.Name = "dgvPacientes"
        Me.dgvPacientes.RowHeadersWidth = 51
        Me.dgvPacientes.Size = New System.Drawing.Size(636, 451)
        Me.dgvPacientes.TabIndex = 1
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.btnEliminarPaciente)
        Me.Panel4.Controls.Add(Me.btnModificarPaciente)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel4.Location = New System.Drawing.Point(15, 557)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Padding = New System.Windows.Forms.Padding(3, 8, 3, 3)
        Me.Panel4.Size = New System.Drawing.Size(642, 58)
        Me.Panel4.TabIndex = 0
        '
        'btnEliminarPaciente
        '
        Me.btnEliminarPaciente.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnEliminarPaciente.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEliminarPaciente.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnEliminarPaciente.ForeColor = System.Drawing.Color.White
        Me.btnEliminarPaciente.Location = New System.Drawing.Point(331, 8)
        Me.btnEliminarPaciente.Name = "btnEliminarPaciente"
        Me.btnEliminarPaciente.Size = New System.Drawing.Size(180, 42)
        Me.btnEliminarPaciente.TabIndex = 1
        Me.btnEliminarPaciente.Text = "🗑️ Eliminar"
        Me.btnEliminarPaciente.UseVisualStyleBackColor = False
        '
        'btnModificarPaciente
        '
        Me.btnModificarPaciente.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnModificarPaciente.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnModificarPaciente.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnModificarPaciente.ForeColor = System.Drawing.Color.White
        Me.btnModificarPaciente.Location = New System.Drawing.Point(139, 8)
        Me.btnModificarPaciente.Name = "btnModificarPaciente"
        Me.btnModificarPaciente.Size = New System.Drawing.Size(180, 42)
        Me.btnModificarPaciente.TabIndex = 0
        Me.btnModificarPaciente.Text = "✏️ Modificar"
        Me.btnModificarPaciente.UseVisualStyleBackColor = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblIMCPaciente)
        Me.GroupBox2.Controls.Add(Me.lblAlergiasPaciente)
        Me.GroupBox2.Controls.Add(Me.lblTipoSangrePaciente)
        Me.GroupBox2.Controls.Add(Me.lblDireccionPaciente)
        Me.GroupBox2.Controls.Add(Me.lblEmailPaciente)
        Me.GroupBox2.Controls.Add(Me.lblTelefonoPaciente)
        Me.GroupBox2.Controls.Add(Me.lblGeneroPaciente)
        Me.GroupBox2.Controls.Add(Me.lblCedulaPaciente)
        Me.GroupBox2.Controls.Add(Me.lblEdadPaciente)
        Me.GroupBox2.Controls.Add(Me.lblNombrePaciente)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox2.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(15)
        Me.GroupBox2.Size = New System.Drawing.Size(680, 295)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Detalles del Paciente"
        '
        'lblAlergiasPaciente
        '
        Me.lblAlergiasPaciente.AutoSize = True
        Me.lblAlergiasPaciente.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblAlergiasPaciente.Location = New System.Drawing.Point(11, 250)
        Me.lblAlergiasPaciente.Name = "lblAlergiasPaciente"
        Me.lblAlergiasPaciente.Size = New System.Drawing.Size(55, 15)
        Me.lblAlergiasPaciente.TabIndex = 9
        Me.lblAlergiasPaciente.Text = "Alergias: "
        '
        'lblTipoSangrePaciente
        '
        Me.lblTipoSangrePaciente.AutoSize = True
        Me.lblTipoSangrePaciente.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTipoSangrePaciente.Location = New System.Drawing.Point(11, 225)
        Me.lblTipoSangrePaciente.Name = "lblTipoSangrePaciente"
        Me.lblTipoSangrePaciente.Size = New System.Drawing.Size(91, 15)
        Me.lblTipoSangrePaciente.TabIndex = 8
        Me.lblTipoSangrePaciente.Text = "Tipo de Sangre: "
        '
        'lblDireccionPaciente
        '
        Me.lblDireccionPaciente.AutoSize = True
        Me.lblDireccionPaciente.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDireccionPaciente.Location = New System.Drawing.Point(11, 200)
        Me.lblDireccionPaciente.Name = "lblDireccionPaciente"
        Me.lblDireccionPaciente.Size = New System.Drawing.Size(63, 15)
        Me.lblDireccionPaciente.TabIndex = 7
        Me.lblDireccionPaciente.Text = "Dirección: "
        '
        'lblEmailPaciente
        '
        Me.lblEmailPaciente.AutoSize = True
        Me.lblEmailPaciente.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblEmailPaciente.Location = New System.Drawing.Point(11, 175)
        Me.lblEmailPaciente.Name = "lblEmailPaciente"
        Me.lblEmailPaciente.Size = New System.Drawing.Size(42, 15)
        Me.lblEmailPaciente.TabIndex = 6
        Me.lblEmailPaciente.Text = "Email: "
        '
        'lblTelefonoPaciente
        '
        Me.lblTelefonoPaciente.AutoSize = True
        Me.lblTelefonoPaciente.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTelefonoPaciente.Location = New System.Drawing.Point(11, 150)
        Me.lblTelefonoPaciente.Name = "lblTelefonoPaciente"
        Me.lblTelefonoPaciente.Size = New System.Drawing.Size(58, 15)
        Me.lblTelefonoPaciente.TabIndex = 5
        Me.lblTelefonoPaciente.Text = "Teléfono: "
        '
        'lblGeneroPaciente
        '
        Me.lblGeneroPaciente.AutoSize = True
        Me.lblGeneroPaciente.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblGeneroPaciente.Location = New System.Drawing.Point(11, 125)
        Me.lblGeneroPaciente.Name = "lblGeneroPaciente"
        Me.lblGeneroPaciente.Size = New System.Drawing.Size(51, 15)
        Me.lblGeneroPaciente.TabIndex = 4
        Me.lblGeneroPaciente.Text = "Género: "
        '
        'lblCedulaPaciente
        '
        Me.lblCedulaPaciente.AutoSize = True
        Me.lblCedulaPaciente.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblCedulaPaciente.Location = New System.Drawing.Point(11, 100)
        Me.lblCedulaPaciente.Name = "lblCedulaPaciente"
        Me.lblCedulaPaciente.Size = New System.Drawing.Size(50, 15)
        Me.lblCedulaPaciente.TabIndex = 3
        Me.lblCedulaPaciente.Text = "Cédula: "
        '
        'lblEdadPaciente
        '
        Me.lblEdadPaciente.AutoSize = True
        Me.lblEdadPaciente.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblEdadPaciente.ForeColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.lblEdadPaciente.Location = New System.Drawing.Point(11, 65)
        Me.lblEdadPaciente.Name = "lblEdadPaciente"
        Me.lblEdadPaciente.Size = New System.Drawing.Size(55, 20)
        Me.lblEdadPaciente.TabIndex = 2
        Me.lblEdadPaciente.Text = "0 años"
        '
        'lblNombrePaciente
        '
        Me.lblNombrePaciente.AutoSize = True
        Me.lblNombrePaciente.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombrePaciente.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lblNombrePaciente.Location = New System.Drawing.Point(11, 30)
        Me.lblNombrePaciente.Name = "lblNombrePaciente"
        Me.lblNombrePaciente.Size = New System.Drawing.Size(207, 25)
        Me.lblNombrePaciente.TabIndex = 1
        Me.lblNombrePaciente.Text = "Seleccione un paciente"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(222, 159)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(0, 19)
        Me.Label14.TabIndex = 0
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.dgvHistorial)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox3.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Padding = New System.Windows.Forms.Padding(15, 15, 15, 10)
        Me.GroupBox3.Size = New System.Drawing.Size(680, 630)
        Me.GroupBox3.TabIndex = 1
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Historial Médico"
        '
        'dgvHistorial
        '
        Me.dgvHistorial.BackgroundColor = System.Drawing.Color.White
        Me.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHistorial.Location = New System.Drawing.Point(0, 301)
        Me.dgvHistorial.Name = "dgvHistorial"
        Me.dgvHistorial.RowHeadersWidth = 51
        Me.dgvHistorial.Size = New System.Drawing.Size(680, 326)
        Me.dgvHistorial.TabIndex = 0
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.TabPage2.Controls.Add(Me.Panel5)
        Me.TabPage2.Controls.Add(Me.GroupBox4)
        Me.TabPage2.Location = New System.Drawing.Point(4, 26)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(10)
        Me.TabPage2.Size = New System.Drawing.Size(1376, 650)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "  ➕ Registrar Paciente  "
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.btnRegistrarPaciente)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel5.Location = New System.Drawing.Point(10, 580)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.Panel5.Size = New System.Drawing.Size(1356, 60)
        Me.Panel5.TabIndex = 1
        '
        'btnRegistrarPaciente
        '
        Me.btnRegistrarPaciente.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnRegistrarPaciente.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnRegistrarPaciente.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegistrarPaciente.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnRegistrarPaciente.ForeColor = System.Drawing.Color.White
        Me.btnRegistrarPaciente.Location = New System.Drawing.Point(540, 10)
        Me.btnRegistrarPaciente.Name = "btnRegistrarPaciente"
        Me.btnRegistrarPaciente.Size = New System.Drawing.Size(280, 45)
        Me.btnRegistrarPaciente.TabIndex = 0
        Me.btnRegistrarPaciente.Text = "💾 Registrar Paciente"
        Me.btnRegistrarPaciente.UseVisualStyleBackColor = False
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.txtAlergias)
        Me.GroupBox4.Controls.Add(Me.Label21)
        Me.GroupBox4.Controls.Add(Me.cboTipoSangre)
        Me.GroupBox4.Controls.Add(Me.Label20)
        Me.GroupBox4.Controls.Add(Me.txtDireccion)
        Me.GroupBox4.Controls.Add(Me.Label19)
        Me.GroupBox4.Controls.Add(Me.txtEmail)
        Me.GroupBox4.Controls.Add(Me.Label18)
        Me.GroupBox4.Controls.Add(Me.txtTelefono)
        Me.GroupBox4.Controls.Add(Me.Label17)
        Me.GroupBox4.Controls.Add(Me.cboGenero)
        Me.GroupBox4.Controls.Add(Me.Label16)
        Me.GroupBox4.Controls.Add(Me.dtpFechaNacimiento)
        Me.GroupBox4.Controls.Add(Me.Label15)
        Me.GroupBox4.Controls.Add(Me.txtApellidos)
        Me.GroupBox4.Controls.Add(Me.Label12)
        Me.GroupBox4.Controls.Add(Me.txtNombres)
        Me.GroupBox4.Controls.Add(Me.Label11)
        Me.GroupBox4.Controls.Add(Me.txtCedula)
        Me.GroupBox4.Controls.Add(Me.Label10)
        Me.GroupBox4.Controls.Add(Me.Label9)
        Me.GroupBox4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox4.Location = New System.Drawing.Point(10, 10)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Padding = New System.Windows.Forms.Padding(30, 20, 30, 20)
        Me.GroupBox4.Size = New System.Drawing.Size(1356, 630)
        Me.GroupBox4.TabIndex = 0
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Información del Paciente"
        '
        'txtAlergias
        '
        Me.txtAlergias.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtAlergias.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtAlergias.Location = New System.Drawing.Point(720, 430)
        Me.txtAlergias.Multiline = True
        Me.txtAlergias.Name = "txtAlergias"
        Me.txtAlergias.Size = New System.Drawing.Size(584, 80)
        Me.txtAlergias.TabIndex = 20
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label21.Location = New System.Drawing.Point(720, 405)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(52, 15)
        Me.Label21.TabIndex = 19
        Me.Label21.Text = "Alergias:"
        '
        'cboTipoSangre
        '
        Me.cboTipoSangre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTipoSangre.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboTipoSangre.FormattingEnabled = True
        Me.cboTipoSangre.Location = New System.Drawing.Point(720, 360)
        Me.cboTipoSangre.Name = "cboTipoSangre"
        Me.cboTipoSangre.Size = New System.Drawing.Size(250, 25)
        Me.cboTipoSangre.TabIndex = 18
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label20.Location = New System.Drawing.Point(720, 335)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(88, 15)
        Me.Label20.TabIndex = 17
        Me.Label20.Text = "Tipo de Sangre:"
        '
        'txtDireccion
        '
        Me.txtDireccion.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDireccion.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtDireccion.Location = New System.Drawing.Point(720, 220)
        Me.txtDireccion.Multiline = True
        Me.txtDireccion.Name = "txtDireccion"
        Me.txtDireccion.Size = New System.Drawing.Size(584, 100)
        Me.txtDireccion.TabIndex = 16
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label19.Location = New System.Drawing.Point(720, 195)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(60, 15)
        Me.Label19.TabIndex = 15
        Me.Label19.Text = "Dirección:"
        '
        'txtEmail
        '
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtEmail.Location = New System.Drawing.Point(720, 150)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(400, 25)
        Me.txtEmail.TabIndex = 14
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label18.Location = New System.Drawing.Point(720, 125)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(108, 15)
        Me.Label18.TabIndex = 13
        Me.Label18.Text = "Correo Electrónico:"
        '
        'txtTelefono
        '
        Me.txtTelefono.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtTelefono.Location = New System.Drawing.Point(720, 80)
        Me.txtTelefono.Name = "txtTelefono"
        Me.txtTelefono.Size = New System.Drawing.Size(300, 25)
        Me.txtTelefono.TabIndex = 12
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label17.Location = New System.Drawing.Point(720, 55)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(55, 15)
        Me.Label17.TabIndex = 11
        Me.Label17.Text = "Teléfono:"
        '
        'cboGenero
        '
        Me.cboGenero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGenero.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboGenero.FormattingEnabled = True
        Me.cboGenero.Location = New System.Drawing.Point(50, 360)
        Me.cboGenero.Name = "cboGenero"
        Me.cboGenero.Size = New System.Drawing.Size(250, 25)
        Me.cboGenero.TabIndex = 10
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label16.Location = New System.Drawing.Point(50, 335)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(48, 15)
        Me.Label16.TabIndex = 9
        Me.Label16.Text = "Género:"
        '
        'dtpFechaNacimiento
        '
        Me.dtpFechaNacimiento.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaNacimiento.Location = New System.Drawing.Point(50, 290)
        Me.dtpFechaNacimiento.Name = "dtpFechaNacimiento"
        Me.dtpFechaNacimiento.Size = New System.Drawing.Size(300, 25)
        Me.dtpFechaNacimiento.TabIndex = 8
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label15.Location = New System.Drawing.Point(50, 265)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(122, 15)
        Me.Label15.TabIndex = 7
        Me.Label15.Text = "Fecha de Nacimiento:"
        '
        'txtApellidos
        '
        Me.txtApellidos.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtApellidos.Location = New System.Drawing.Point(50, 220)
        Me.txtApellidos.Name = "txtApellidos"
        Me.txtApellidos.Size = New System.Drawing.Size(550, 25)
        Me.txtApellidos.TabIndex = 6
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label12.Location = New System.Drawing.Point(50, 195)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(59, 15)
        Me.Label12.TabIndex = 5
        Me.Label12.Text = "Apellidos:"
        '
        'txtNombres
        '
        Me.txtNombres.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNombres.Location = New System.Drawing.Point(50, 150)
        Me.txtNombres.Name = "txtNombres"
        Me.txtNombres.Size = New System.Drawing.Size(550, 25)
        Me.txtNombres.TabIndex = 4
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label11.Location = New System.Drawing.Point(50, 125)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(59, 15)
        Me.Label11.TabIndex = 3
        Me.Label11.Text = "Nombres:"
        '
        'txtCedula
        '
        Me.txtCedula.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCedula.Location = New System.Drawing.Point(50, 80)
        Me.txtCedula.Name = "txtCedula"
        Me.txtCedula.Size = New System.Drawing.Size(300, 25)
        Me.txtCedula.TabIndex = 2
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label10.Location = New System.Drawing.Point(50, 55)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(47, 15)
        Me.Label10.TabIndex = 1
        Me.Label10.Text = "Cédula:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Italic)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(127, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(46, 24)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(396, 20)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Complete todos los campos para registrar un nuevo paciente"
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.TabPage3.Controls.Add(Me.Panel6)
        Me.TabPage3.Controls.Add(Me.GroupBox6)
        Me.TabPage3.Controls.Add(Me.GroupBox5)
        Me.TabPage3.Location = New System.Drawing.Point(4, 26)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(10)
        Me.TabPage3.Size = New System.Drawing.Size(1376, 650)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "  📝 Nueva Consulta  "
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.btnRegistrarConsulta)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel6.Location = New System.Drawing.Point(10, 580)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Padding = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.Panel6.Size = New System.Drawing.Size(1356, 60)
        Me.Panel6.TabIndex = 2
        '
        'btnRegistrarConsulta
        '
        Me.btnRegistrarConsulta.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.btnRegistrarConsulta.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnRegistrarConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegistrarConsulta.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnRegistrarConsulta.ForeColor = System.Drawing.Color.White
        Me.btnRegistrarConsulta.Location = New System.Drawing.Point(540, 10)
        Me.btnRegistrarConsulta.Name = "btnRegistrarConsulta"
        Me.btnRegistrarConsulta.Size = New System.Drawing.Size(280, 45)
        Me.btnRegistrarConsulta.TabIndex = 0
        Me.btnRegistrarConsulta.Text = "💾 Registrar Consulta"
        Me.btnRegistrarConsulta.UseVisualStyleBackColor = False
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.dtpProximaCita)
        Me.GroupBox6.Controls.Add(Me.chkProximaCita)
        Me.GroupBox6.Controls.Add(Me.txtAltura)
        Me.GroupBox6.Controls.Add(Me.Label31)
        Me.GroupBox6.Controls.Add(Me.txtPeso)
        Me.GroupBox6.Controls.Add(Me.Label30)
        Me.GroupBox6.Controls.Add(Me.txtTemperatura)
        Me.GroupBox6.Controls.Add(Me.Label29)
        Me.GroupBox6.Controls.Add(Me.txtPresionArterial)
        Me.GroupBox6.Controls.Add(Me.Label28)
        Me.GroupBox6.Controls.Add(Me.txtObservaciones)
        Me.GroupBox6.Controls.Add(Me.Label27)
        Me.GroupBox6.Controls.Add(Me.txtMedicamentos)
        Me.GroupBox6.Controls.Add(Me.Label26)
        Me.GroupBox6.Controls.Add(Me.txtTratamiento)
        Me.GroupBox6.Controls.Add(Me.Label25)
        Me.GroupBox6.Controls.Add(Me.txtSintomas)
        Me.GroupBox6.Controls.Add(Me.Label24)
        Me.GroupBox6.Controls.Add(Me.txtDiagnostico)
        Me.GroupBox6.Controls.Add(Me.Label23)
        Me.GroupBox6.Controls.Add(Me.dtpFechaConsulta)
        Me.GroupBox6.Controls.Add(Me.Label22)
        Me.GroupBox6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox6.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox6.Location = New System.Drawing.Point(10, 140)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Padding = New System.Windows.Forms.Padding(30, 15, 30, 15)
        Me.GroupBox6.Size = New System.Drawing.Size(1356, 500)
        Me.GroupBox6.TabIndex = 1
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Datos de la Consulta"
        '
        'dtpProximaCita
        '
        Me.dtpProximaCita.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpProximaCita.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpProximaCita.Location = New System.Drawing.Point(780, 425)
        Me.dtpProximaCita.Name = "dtpProximaCita"
        Me.dtpProximaCita.Size = New System.Drawing.Size(250, 25)
        Me.dtpProximaCita.TabIndex = 21
        '
        'chkProximaCita
        '
        Me.chkProximaCita.AutoSize = True
        Me.chkProximaCita.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.chkProximaCita.Location = New System.Drawing.Point(780, 395)
        Me.chkProximaCita.Name = "chkProximaCita"
        Me.chkProximaCita.Size = New System.Drawing.Size(168, 19)
        Me.chkProximaCita.TabIndex = 20
        Me.chkProximaCita.Text = "📅 Programar Próxima Cita"
        Me.chkProximaCita.UseVisualStyleBackColor = True
        '
        'txtAltura
        '
        Me.txtAltura.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtAltura.Location = New System.Drawing.Point(560, 425)
        Me.txtAltura.Name = "txtAltura"
        Me.txtAltura.Size = New System.Drawing.Size(150, 25)
        Me.txtAltura.TabIndex = 19
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label31.Location = New System.Drawing.Point(560, 400)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(70, 15)
        Me.Label31.TabIndex = 18
        Me.Label31.Text = "Altura (cm):"
        '
        'txtPeso
        '
        Me.txtPeso.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPeso.Location = New System.Drawing.Point(380, 425)
        Me.txtPeso.Name = "txtPeso"
        Me.txtPeso.Size = New System.Drawing.Size(150, 25)
        Me.txtPeso.TabIndex = 17
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label30.Location = New System.Drawing.Point(380, 400)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(59, 15)
        Me.Label30.TabIndex = 16
        Me.Label30.Text = "Peso (kg):"
        '
        'txtTemperatura
        '
        Me.txtTemperatura.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtTemperatura.Location = New System.Drawing.Point(200, 425)
        Me.txtTemperatura.Name = "txtTemperatura"
        Me.txtTemperatura.Size = New System.Drawing.Size(150, 25)
        Me.txtTemperatura.TabIndex = 15
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label29.Location = New System.Drawing.Point(200, 400)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(76, 15)
        Me.Label29.TabIndex = 14
        Me.Label29.Text = "Temperatura:"
        '
        'txtPresionArterial
        '
        Me.txtPresionArterial.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPresionArterial.Location = New System.Drawing.Point(35, 425)
        Me.txtPresionArterial.Name = "txtPresionArterial"
        Me.txtPresionArterial.Size = New System.Drawing.Size(150, 25)
        Me.txtPresionArterial.TabIndex = 13
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label28.Location = New System.Drawing.Point(35, 400)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(90, 15)
        Me.Label28.TabIndex = 12
        Me.Label28.Text = "Presión Arterial:"
        '
        'txtObservaciones
        '
        Me.txtObservaciones.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtObservaciones.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtObservaciones.Location = New System.Drawing.Point(720, 280)
        Me.txtObservaciones.Multiline = True
        Me.txtObservaciones.Name = "txtObservaciones"
        Me.txtObservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtObservaciones.Size = New System.Drawing.Size(604, 100)
        Me.txtObservaciones.TabIndex = 11
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label27.Location = New System.Drawing.Point(720, 255)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(87, 15)
        Me.Label27.TabIndex = 10
        Me.Label27.Text = "Observaciones:"
        '
        'txtMedicamentos
        '
        Me.txtMedicamentos.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtMedicamentos.Location = New System.Drawing.Point(720, 180)
        Me.txtMedicamentos.Multiline = True
        Me.txtMedicamentos.Name = "txtMedicamentos"
        Me.txtMedicamentos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtMedicamentos.Size = New System.Drawing.Size(620, 60)
        Me.txtMedicamentos.TabIndex = 9
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label26.Location = New System.Drawing.Point(720, 155)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(89, 15)
        Me.Label26.TabIndex = 8
        Me.Label26.Text = "Medicamentos:"
        '
        'txtTratamiento
        '
        Me.txtTratamiento.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtTratamiento.Location = New System.Drawing.Point(720, 80)
        Me.txtTratamiento.Multiline = True
        Me.txtTratamiento.Name = "txtTratamiento"
        Me.txtTratamiento.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtTratamiento.Size = New System.Drawing.Size(620, 60)
        Me.txtTratamiento.TabIndex = 7
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label25.Location = New System.Drawing.Point(720, 55)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(73, 15)
        Me.Label25.TabIndex = 6
        Me.Label25.Text = "Tratamiento:"
        '
        'txtSintomas
        '
        Me.txtSintomas.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSintomas.Location = New System.Drawing.Point(35, 280)
        Me.txtSintomas.Multiline = True
        Me.txtSintomas.Name = "txtSintomas"
        Me.txtSintomas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtSintomas.Size = New System.Drawing.Size(650, 100)
        Me.txtSintomas.TabIndex = 5
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label24.Location = New System.Drawing.Point(35, 255)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(59, 15)
        Me.Label24.TabIndex = 4
        Me.Label24.Text = "Síntomas:"
        '
        'txtDiagnostico
        '
        Me.txtDiagnostico.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtDiagnostico.Location = New System.Drawing.Point(35, 180)
        Me.txtDiagnostico.Multiline = True
        Me.txtDiagnostico.Name = "txtDiagnostico"
        Me.txtDiagnostico.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDiagnostico.Size = New System.Drawing.Size(650, 60)
        Me.txtDiagnostico.TabIndex = 3
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label23.Location = New System.Drawing.Point(35, 155)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(73, 15)
        Me.Label23.TabIndex = 2
        Me.Label23.Text = "Diagnóstico:"
        '
        'dtpFechaConsulta
        '
        Me.dtpFechaConsulta.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpFechaConsulta.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpFechaConsulta.Location = New System.Drawing.Point(35, 80)
        Me.dtpFechaConsulta.Name = "dtpFechaConsulta"
        Me.dtpFechaConsulta.Size = New System.Drawing.Size(400, 25)
        Me.dtpFechaConsulta.TabIndex = 1
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label22.Location = New System.Drawing.Point(35, 55)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(107, 15)
        Me.Label22.TabIndex = 0
        Me.Label22.Text = "Fecha de Consulta:"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.lblNombrePacienteConsulta)
        Me.GroupBox5.Controls.Add(Me.btnBuscarPacienteConsulta)
        Me.GroupBox5.Controls.Add(Me.txtCedulaNuevaConsulta)
        Me.GroupBox5.Controls.Add(Me.Label4)
        Me.GroupBox5.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox5.Location = New System.Drawing.Point(10, 10)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Padding = New System.Windows.Forms.Padding(30, 15, 30, 15)
        Me.GroupBox5.Size = New System.Drawing.Size(1356, 130)
        Me.GroupBox5.TabIndex = 0
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Identificación del Paciente"
        '
        'lblNombrePacienteConsulta
        '
        Me.lblNombrePacienteConsulta.AutoSize = True
        Me.lblNombrePacienteConsulta.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblNombrePacienteConsulta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(39, Byte), Integer), CType(CType(174, Byte), Integer), CType(CType(96, Byte), Integer))
        Me.lblNombrePacienteConsulta.Location = New System.Drawing.Point(35, 90)
        Me.lblNombrePacienteConsulta.Name = "lblNombrePacienteConsulta"
        Me.lblNombrePacienteConsulta.Size = New System.Drawing.Size(0, 20)
        Me.lblNombrePacienteConsulta.TabIndex = 3
        Me.lblNombrePacienteConsulta.Visible = False
        '
        'btnBuscarPacienteConsulta
        '
        Me.btnBuscarPacienteConsulta.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.btnBuscarPacienteConsulta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBuscarPacienteConsulta.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBuscarPacienteConsulta.ForeColor = System.Drawing.Color.White
        Me.btnBuscarPacienteConsulta.Location = New System.Drawing.Point(375, 45)
        Me.btnBuscarPacienteConsulta.Name = "btnBuscarPacienteConsulta"
        Me.btnBuscarPacienteConsulta.Size = New System.Drawing.Size(150, 35)
        Me.btnBuscarPacienteConsulta.TabIndex = 2
        Me.btnBuscarPacienteConsulta.Text = "🔍 Buscar"
        Me.btnBuscarPacienteConsulta.UseVisualStyleBackColor = False
        '
        'txtCedulaNuevaConsulta
        '
        Me.txtCedulaNuevaConsulta.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCedulaNuevaConsulta.Location = New System.Drawing.Point(145, 47)
        Me.txtCedulaNuevaConsulta.Name = "txtCedulaNuevaConsulta"
        Me.txtCedulaNuevaConsulta.Size = New System.Drawing.Size(220, 25)
        Me.txtCedulaNuevaConsulta.TabIndex = 1
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label4.Location = New System.Drawing.Point(35, 50)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(77, 19)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "🆔 Cédula:"
        '
        'cboGeneroNuevaConsulta
        '
        Me.cboGeneroNuevaConsulta.FormattingEnabled = True
        Me.cboGeneroNuevaConsulta.Location = New System.Drawing.Point(0, 0)
        Me.cboGeneroNuevaConsulta.Name = "cboGeneroNuevaConsulta"
        Me.cboGeneroNuevaConsulta.Size = New System.Drawing.Size(121, 21)
        Me.cboGeneroNuevaConsulta.TabIndex = 0
        Me.cboGeneroNuevaConsulta.Visible = False
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.White
        Me.Panel7.Controls.Add(Me.Label8)
        Me.Panel7.Controls.Add(Me.Panel1)
        Me.Panel7.Controls.Add(Me.Panel2)
        Me.Panel7.Controls.Add(Me.Panel3)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(0, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Padding = New System.Windows.Forms.Padding(20, 15, 20, 15)
        Me.Panel7.Size = New System.Drawing.Size(1384, 120)
        Me.Panel7.TabIndex = 1
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(25, 20)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(326, 32)
        Me.Label8.TabIndex = 3
        Me.Label8.Text = "🏥 Sistema Gestión Médica"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(41, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Panel1.Controls.Add(Me.lblTotalPacientes)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(768, 20)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(15, 10, 15, 10)
        Me.Panel1.Size = New System.Drawing.Size(180, 80)
        Me.Panel1.TabIndex = 0
        '
        'lblTotalPacientes
        '
        Me.lblTotalPacientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalPacientes.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalPacientes.ForeColor = System.Drawing.Color.White
        Me.lblTotalPacientes.Location = New System.Drawing.Point(15, 10)
        Me.lblTotalPacientes.Name = "lblTotalPacientes"
        Me.lblTotalPacientes.Size = New System.Drawing.Size(150, 42)
        Me.lblTotalPacientes.TabIndex = 1
        Me.lblTotalPacientes.Text = "0"
        Me.lblTotalPacientes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(15, 52)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(150, 18)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total Pacientes"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.Panel2.Controls.Add(Me.lblTotalHombres)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(968, 20)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(15, 10, 15, 10)
        Me.Panel2.Size = New System.Drawing.Size(180, 80)
        Me.Panel2.TabIndex = 1
        '
        'lblTotalHombres
        '
        Me.lblTotalHombres.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalHombres.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalHombres.ForeColor = System.Drawing.Color.White
        Me.lblTotalHombres.Location = New System.Drawing.Point(15, 10)
        Me.lblTotalHombres.Name = "lblTotalHombres"
        Me.lblTotalHombres.Size = New System.Drawing.Size(150, 42)
        Me.lblTotalHombres.TabIndex = 1
        Me.lblTotalHombres.Text = "0"
        Me.lblTotalHombres.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(15, 52)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(150, 18)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Hombres"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Panel3.Controls.Add(Me.lblTotalMujeres)
        Me.Panel3.Controls.Add(Me.Label3)
        Me.Panel3.Location = New System.Drawing.Point(1168, 20)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(15, 10, 15, 10)
        Me.Panel3.Size = New System.Drawing.Size(180, 80)
        Me.Panel3.TabIndex = 2
        '
        'lblTotalMujeres
        '
        Me.lblTotalMujeres.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalMujeres.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalMujeres.ForeColor = System.Drawing.Color.White
        Me.lblTotalMujeres.Location = New System.Drawing.Point(15, 10)
        Me.lblTotalMujeres.Name = "lblTotalMujeres"
        Me.lblTotalMujeres.Size = New System.Drawing.Size(150, 42)
        Me.lblTotalMujeres.TabIndex = 1
        Me.lblTotalMujeres.Text = "0"
        Me.lblTotalMujeres.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(15, 52)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(150, 18)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Mujeres"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblIMCPaciente
        '
        Me.lblIMCPaciente.AutoSize = True
        Me.lblIMCPaciente.Location = New System.Drawing.Point(12, 276)
        Me.lblIMCPaciente.Name = "lblIMCPaciente"
        Me.lblIMCPaciente.Size = New System.Drawing.Size(133, 19)
        Me.lblIMCPaciente.TabIndex = 10
        Me.lblIMCPaciente.Text = "IMC: Nodisponible"
        '
        'InterfazForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1384, 800)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.Panel7)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.MinimumSize = New System.Drawing.Size(1200, 700)
        Me.Name = "InterfazForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sistema de Gestión Médica - Hospital"
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvPacientes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvHistorial, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.TabPage3.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTotalPacientes As Label
    Friend WithEvents lblTotalHombres As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblTotalMujeres As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents dgvPacientes As DataGridView
    Friend WithEvents Panel4 As Panel
    Friend WithEvents btnEliminarPaciente As Button
    Friend WithEvents btnModificarPaciente As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lblNombrePaciente As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents dgvHistorial As DataGridView
    Friend WithEvents Label13 As Label
    Friend WithEvents txtBuscar As TextBox
    Friend WithEvents lblEdadPaciente As Label
    Friend WithEvents lblAlergiasPaciente As Label
    Friend WithEvents lblTipoSangrePaciente As Label
    Friend WithEvents lblDireccionPaciente As Label
    Friend WithEvents lblEmailPaciente As Label
    Friend WithEvents lblTelefonoPaciente As Label
    Friend WithEvents lblGeneroPaciente As Label
    Friend WithEvents lblCedulaPaciente As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents btnRegistrarPaciente As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtCedula As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtNombres As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtApellidos As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents dtpFechaNacimiento As DateTimePicker
    Friend WithEvents Label15 As Label
    Friend WithEvents cboGenero As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents cboTipoSangre As ComboBox
    Friend WithEvents Label20 As Label
    Friend WithEvents txtAlergias As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents Panel6 As Panel
    Friend WithEvents btnRegistrarConsulta As Button
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents txtCedulaNuevaConsulta As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnBuscarPacienteConsulta As Button
    Friend WithEvents lblNombrePacienteConsulta As Label
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents dtpFechaConsulta As DateTimePicker
    Friend WithEvents Label22 As Label
    Friend WithEvents txtDiagnostico As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents txtSintomas As TextBox
    Friend WithEvents Label24 As Label
    Friend WithEvents txtTratamiento As TextBox
    Friend WithEvents Label25 As Label
    Friend WithEvents txtMedicamentos As TextBox
    Friend WithEvents Label26 As Label
    Friend WithEvents txtObservaciones As TextBox
    Friend WithEvents Label27 As Label
    Friend WithEvents txtPresionArterial As TextBox
    Friend WithEvents Label28 As Label
    Friend WithEvents txtTemperatura As TextBox
    Friend WithEvents Label29 As Label
    Friend WithEvents txtPeso As TextBox
    Friend WithEvents Label30 As Label
    Friend WithEvents txtAltura As TextBox
    Friend WithEvents Label31 As Label
    Friend WithEvents chkProximaCita As CheckBox
    Friend WithEvents dtpProximaCita As DateTimePicker
    Friend WithEvents cboGeneroNuevaConsulta As ComboBox
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents lblIMCPaciente As Label
End Class