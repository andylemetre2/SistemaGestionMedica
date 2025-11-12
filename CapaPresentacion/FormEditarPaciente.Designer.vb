<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormEditarPaciente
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtAlergiasEditar = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.cboTipoSangreEditar = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtDireccionEditar = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtEmailEditar = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtTelefonoEditar = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cboGeneroEditar = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dtpFechaNacimientoEditar = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtApellidosEditar = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtNombresEditar = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtCedulaEditar = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnCancelarEdicion = New System.Windows.Forms.Button()
        Me.btnGuardarCambios = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(52, Byte), Integer), CType(CType(152, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(900, 80)
        Me.Panel1.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(80, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(225, 32)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "✏️ Editar Paciente"
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(20, 15)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(50, 50)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtAlergiasEditar)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.cboTipoSangreEditar)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.txtDireccionEditar)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.txtEmailEditar)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtTelefonoEditar)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.cboGeneroEditar)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.dtpFechaNacimientoEditar)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtApellidosEditar)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtNombresEditar)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtCedulaEditar)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.GroupBox1.Location = New System.Drawing.Point(0, 80)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(30, 20, 30, 20)
        Me.GroupBox1.Size = New System.Drawing.Size(900, 540)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Información del Paciente"
        '
        'txtAlergiasEditar
        '
        Me.txtAlergiasEditar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtAlergiasEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtAlergiasEditar.Location = New System.Drawing.Point(480, 420)
        Me.txtAlergiasEditar.Multiline = True
        Me.txtAlergiasEditar.Name = "txtAlergiasEditar"
        Me.txtAlergiasEditar.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtAlergiasEditar.Size = New System.Drawing.Size(380, 80)
        Me.txtAlergiasEditar.TabIndex = 19
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label11.Location = New System.Drawing.Point(480, 395)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(131, 15)
        Me.Label11.TabIndex = 18
        Me.Label11.Text = "Alergias o Condiciones:"
        '
        'cboTipoSangreEditar
        '
        Me.cboTipoSangreEditar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTipoSangreEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboTipoSangreEditar.FormattingEnabled = True
        Me.cboTipoSangreEditar.Location = New System.Drawing.Point(480, 350)
        Me.cboTipoSangreEditar.Name = "cboTipoSangreEditar"
        Me.cboTipoSangreEditar.Size = New System.Drawing.Size(200, 25)
        Me.cboTipoSangreEditar.TabIndex = 17
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label10.Location = New System.Drawing.Point(480, 325)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(88, 15)
        Me.Label10.TabIndex = 16
        Me.Label10.Text = "Tipo de Sangre:"
        '
        'txtDireccionEditar
        '
        Me.txtDireccionEditar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDireccionEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtDireccionEditar.Location = New System.Drawing.Point(480, 210)
        Me.txtDireccionEditar.Multiline = True
        Me.txtDireccionEditar.Name = "txtDireccionEditar"
        Me.txtDireccionEditar.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtDireccionEditar.Size = New System.Drawing.Size(380, 100)
        Me.txtDireccionEditar.TabIndex = 15
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label9.Location = New System.Drawing.Point(480, 185)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(115, 15)
        Me.Label9.TabIndex = 14
        Me.Label9.Text = "Dirección Completa:"
        '
        'txtEmailEditar
        '
        Me.txtEmailEditar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtEmailEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtEmailEditar.Location = New System.Drawing.Point(480, 140)
        Me.txtEmailEditar.Name = "txtEmailEditar"
        Me.txtEmailEditar.Size = New System.Drawing.Size(380, 25)
        Me.txtEmailEditar.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label8.Location = New System.Drawing.Point(480, 115)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(108, 15)
        Me.Label8.TabIndex = 12
        Me.Label8.Text = "Correo Electrónico:"
        '
        'txtTelefonoEditar
        '
        Me.txtTelefonoEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtTelefonoEditar.Location = New System.Drawing.Point(480, 70)
        Me.txtTelefonoEditar.Name = "txtTelefonoEditar"
        Me.txtTelefonoEditar.Size = New System.Drawing.Size(250, 25)
        Me.txtTelefonoEditar.TabIndex = 11
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label7.Location = New System.Drawing.Point(480, 45)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(55, 15)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "Teléfono:"
        '
        'cboGeneroEditar
        '
        Me.cboGeneroEditar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboGeneroEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cboGeneroEditar.FormattingEnabled = True
        Me.cboGeneroEditar.Location = New System.Drawing.Point(40, 420)
        Me.cboGeneroEditar.Name = "cboGeneroEditar"
        Me.cboGeneroEditar.Size = New System.Drawing.Size(250, 25)
        Me.cboGeneroEditar.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label6.Location = New System.Drawing.Point(40, 395)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 15)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Género:"
        '
        'dtpFechaNacimientoEditar
        '
        Me.dtpFechaNacimientoEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpFechaNacimientoEditar.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFechaNacimientoEditar.Location = New System.Drawing.Point(40, 350)
        Me.dtpFechaNacimientoEditar.Name = "dtpFechaNacimientoEditar"
        Me.dtpFechaNacimientoEditar.Size = New System.Drawing.Size(300, 25)
        Me.dtpFechaNacimientoEditar.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label5.Location = New System.Drawing.Point(40, 325)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(122, 15)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "Fecha de Nacimiento:"
        '
        'txtApellidosEditar
        '
        Me.txtApellidosEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtApellidosEditar.Location = New System.Drawing.Point(40, 280)
        Me.txtApellidosEditar.Name = "txtApellidosEditar"
        Me.txtApellidosEditar.Size = New System.Drawing.Size(400, 25)
        Me.txtApellidosEditar.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label4.Location = New System.Drawing.Point(40, 255)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(59, 15)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Apellidos:"
        '
        'txtNombresEditar
        '
        Me.txtNombresEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNombresEditar.Location = New System.Drawing.Point(40, 210)
        Me.txtNombresEditar.Name = "txtNombresEditar"
        Me.txtNombresEditar.Size = New System.Drawing.Size(400, 25)
        Me.txtNombresEditar.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label3.Location = New System.Drawing.Point(40, 185)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(59, 15)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Nombres:"
        '
        'txtCedulaEditar
        '
        Me.txtCedulaEditar.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCedulaEditar.Location = New System.Drawing.Point(40, 140)
        Me.txtCedulaEditar.Name = "txtCedulaEditar"
        Me.txtCedulaEditar.Size = New System.Drawing.Size(300, 25)
        Me.txtCedulaEditar.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Label2.Location = New System.Drawing.Point(40, 115)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 15)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Cédula:"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(241, Byte), Integer))
        Me.Panel2.Controls.Add(Me.btnCancelarEdicion)
        Me.Panel2.Controls.Add(Me.btnGuardarCambios)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(0, 620)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(20, 15, 20, 15)
        Me.Panel2.Size = New System.Drawing.Size(900, 80)
        Me.Panel2.TabIndex = 2
        '
        'btnCancelarEdicion
        '
        Me.btnCancelarEdicion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnCancelarEdicion.BackColor = System.Drawing.Color.FromArgb(CType(CType(149, Byte), Integer), CType(CType(165, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.btnCancelarEdicion.FlatAppearance.BorderSize = 0
        Me.btnCancelarEdicion.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCancelarEdicion.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnCancelarEdicion.ForeColor = System.Drawing.Color.White
        Me.btnCancelarEdicion.Location = New System.Drawing.Point(488, 17)
        Me.btnCancelarEdicion.Name = "btnCancelarEdicion"
        Me.btnCancelarEdicion.Size = New System.Drawing.Size(180, 45)
        Me.btnCancelarEdicion.TabIndex = 1
        Me.btnCancelarEdicion.Text = "❌ Cancelar"
        Me.btnCancelarEdicion.UseVisualStyleBackColor = False
        '
        'btnGuardarCambios
        '
        Me.btnGuardarCambios.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.btnGuardarCambios.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(204, Byte), Integer), CType(CType(113, Byte), Integer))
        Me.btnGuardarCambios.FlatAppearance.BorderSize = 0
        Me.btnGuardarCambios.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGuardarCambios.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnGuardarCambios.ForeColor = System.Drawing.Color.White
        Me.btnGuardarCambios.Location = New System.Drawing.Point(232, 17)
        Me.btnGuardarCambios.Name = "btnGuardarCambios"
        Me.btnGuardarCambios.Size = New System.Drawing.Size(240, 45)
        Me.btnGuardarCambios.TabIndex = 0
        Me.btnGuardarCambios.Text = "💾 Guardar Cambios"
        Me.btnGuardarCambios.UseVisualStyleBackColor = False
        '
        'FormEditarPaciente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(900, 700)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FormEditarPaciente"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Editar Información del Paciente"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCedulaEditar As TextBox
    Friend WithEvents txtNombresEditar As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtApellidosEditar As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpFechaNacimientoEditar As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents cboGeneroEditar As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtTelefonoEditar As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtEmailEditar As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtDireccionEditar As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents cboTipoSangreEditar As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtAlergiasEditar As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnGuardarCambios As Button
    Friend WithEvents btnCancelarEdicion As Button
End Class