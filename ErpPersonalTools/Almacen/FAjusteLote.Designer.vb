<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FAjusteLote
    Inherits DevComponents.DotNetBar.OfficeForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose( disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.rbtpositivo = New System.Windows.Forms.RadioButton()
        Me.rbtnegativo = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.rbtmotupe = New System.Windows.Forms.RadioButton()
        Me.rbtolmos = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtcantidad = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtproducto = New System.Windows.Forms.TextBox()
        Me.txtlote = New System.Windows.Forms.TextBox()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.btnsalir = New DevComponents.DotNetBar.ButtonX()
        Me.btnguardar = New DevComponents.DotNetBar.ButtonX()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.ButtonX1 = New DevComponents.DotNetBar.ButtonX()
        Me.ButtonX2 = New DevComponents.DotNetBar.ButtonX()
        Me.dtfecha_vencimiento = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(6, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(110, 19)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Tipo de Ajuste :"
        '
        'rbtpositivo
        '
        Me.rbtpositivo.AutoSize = True
        Me.rbtpositivo.Checked = True
        Me.rbtpositivo.Location = New System.Drawing.Point(16, 19)
        Me.rbtpositivo.Name = "rbtpositivo"
        Me.rbtpositivo.Size = New System.Drawing.Size(75, 17)
        Me.rbtpositivo.TabIndex = 1
        Me.rbtpositivo.TabStop = True
        Me.rbtpositivo.Text = "POSITIVO"
        Me.rbtpositivo.UseVisualStyleBackColor = True
        '
        'rbtnegativo
        '
        Me.rbtnegativo.AutoSize = True
        Me.rbtnegativo.Location = New System.Drawing.Point(108, 19)
        Me.rbtnegativo.Name = "rbtnegativo"
        Me.rbtnegativo.Size = New System.Drawing.Size(80, 17)
        Me.rbtnegativo.TabIndex = 2
        Me.rbtnegativo.Text = "NEGATIVO"
        Me.rbtnegativo.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbtpositivo)
        Me.GroupBox1.Controls.Add(Me.rbtnegativo)
        Me.GroupBox1.Location = New System.Drawing.Point(128, 53)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 50)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rbtmotupe)
        Me.GroupBox2.Controls.Add(Me.rbtolmos)
        Me.GroupBox2.Location = New System.Drawing.Point(128, 109)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(200, 50)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        '
        'rbtmotupe
        '
        Me.rbtmotupe.AutoSize = True
        Me.rbtmotupe.Checked = True
        Me.rbtmotupe.Location = New System.Drawing.Point(16, 19)
        Me.rbtmotupe.Name = "rbtmotupe"
        Me.rbtmotupe.Size = New System.Drawing.Size(71, 17)
        Me.rbtmotupe.TabIndex = 1
        Me.rbtmotupe.TabStop = True
        Me.rbtmotupe.Text = "TRUJILLO"
        Me.rbtmotupe.UseVisualStyleBackColor = True
        '
        'rbtolmos
        '
        Me.rbtolmos.AutoSize = True
        Me.rbtolmos.Location = New System.Drawing.Point(108, 19)
        Me.rbtolmos.Name = "rbtolmos"
        Me.rbtolmos.Size = New System.Drawing.Size(63, 17)
        Me.rbtolmos.TabIndex = 2
        Me.rbtolmos.Text = "OLMOS"
        Me.rbtolmos.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(6, 117)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(52, 19)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Sede  :"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(6, 168)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 19)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Cantidad :"
        '
        'txtcantidad
        '
        Me.txtcantidad.Location = New System.Drawing.Point(128, 168)
        Me.txtcantidad.Name = "txtcantidad"
        Me.txtcantidad.Size = New System.Drawing.Size(111, 20)
        Me.txtcantidad.TabIndex = 7
        Me.txtcantidad.Text = "0.0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(6, 3)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(74, 19)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Producto :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(6, 35)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 19)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Lote :"
        '
        'txtproducto
        '
        Me.txtproducto.BackColor = System.Drawing.Color.Khaki
        Me.txtproducto.Location = New System.Drawing.Point(128, 6)
        Me.txtproducto.Name = "txtproducto"
        Me.txtproducto.Size = New System.Drawing.Size(281, 20)
        Me.txtproducto.TabIndex = 10
        '
        'txtlote
        '
        Me.txtlote.BackColor = System.Drawing.Color.Khaki
        Me.txtlote.Location = New System.Drawing.Point(128, 32)
        Me.txtlote.Name = "txtlote"
        Me.txtlote.Size = New System.Drawing.Size(281, 20)
        Me.txtlote.TabIndex = 11
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabControl1.Location = New System.Drawing.Point(0, 0)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(428, 309)
        Me.TabControl1.TabIndex = 226
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TabPage1.Controls.Add(Me.btnsalir)
        Me.TabPage1.Controls.Add(Me.btnguardar)
        Me.TabPage1.Controls.Add(Me.Label4)
        Me.TabPage1.Controls.Add(Me.Label1)
        Me.TabPage1.Controls.Add(Me.txtlote)
        Me.TabPage1.Controls.Add(Me.GroupBox1)
        Me.TabPage1.Controls.Add(Me.txtproducto)
        Me.TabPage1.Controls.Add(Me.Label2)
        Me.TabPage1.Controls.Add(Me.Label5)
        Me.TabPage1.Controls.Add(Me.GroupBox2)
        Me.TabPage1.Controls.Add(Me.Label3)
        Me.TabPage1.Controls.Add(Me.txtcantidad)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(420, 283)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "AJUSTE DE STOCK"
        '
        'btnsalir
        '
        Me.btnsalir.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnsalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnsalir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnsalir.Image = Global.PersonalTools.My.Resources.Resources.cerrar2
        Me.btnsalir.ImageTextSpacing = 5
        Me.btnsalir.Location = New System.Drawing.Point(236, 221)
        Me.btnsalir.Name = "btnsalir"
        Me.btnsalir.Size = New System.Drawing.Size(111, 39)
        Me.btnsalir.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnsalir.TabIndex = 204
        Me.btnsalir.Text = "SALIR"
        '
        'btnguardar
        '
        Me.btnguardar.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.btnguardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnguardar.Image = Global.PersonalTools.My.Resources.Resources.icon_guardar
        Me.btnguardar.ImageTextSpacing = 5
        Me.btnguardar.Location = New System.Drawing.Point(85, 221)
        Me.btnguardar.Name = "btnguardar"
        Me.btnguardar.Size = New System.Drawing.Size(111, 39)
        Me.btnguardar.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.btnguardar.TabIndex = 203
        Me.btnguardar.Text = "GUARDAR"
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TabPage2.Controls.Add(Me.ButtonX1)
        Me.TabPage2.Controls.Add(Me.ButtonX2)
        Me.TabPage2.Controls.Add(Me.dtfecha_vencimiento)
        Me.TabPage2.Controls.Add(Me.Label6)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(420, 283)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "FECHA DE VENCIMIENTO"
        '
        'ButtonX1
        '
        Me.ButtonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.ButtonX1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ButtonX1.Image = Global.PersonalTools.My.Resources.Resources.cerrar2
        Me.ButtonX1.ImageTextSpacing = 5
        Me.ButtonX1.Location = New System.Drawing.Point(230, 122)
        Me.ButtonX1.Name = "ButtonX1"
        Me.ButtonX1.Size = New System.Drawing.Size(111, 39)
        Me.ButtonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ButtonX1.TabIndex = 206
        Me.ButtonX1.Text = "SALIR"
        '
        'ButtonX2
        '
        Me.ButtonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.ButtonX2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ButtonX2.Image = Global.PersonalTools.My.Resources.Resources.icon_guardar
        Me.ButtonX2.ImageTextSpacing = 5
        Me.ButtonX2.Location = New System.Drawing.Point(79, 122)
        Me.ButtonX2.Name = "ButtonX2"
        Me.ButtonX2.Size = New System.Drawing.Size(111, 39)
        Me.ButtonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ButtonX2.TabIndex = 205
        Me.ButtonX2.Text = "GUARDAR"
        '
        'dtfecha_vencimiento
        '
        Me.dtfecha_vencimiento.Location = New System.Drawing.Point(12, 42)
        Me.dtfecha_vencimiento.Name = "dtfecha_vencimiento"
        Me.dtfecha_vencimiento.Size = New System.Drawing.Size(329, 20)
        Me.dtfecha_vencimiento.TabIndex = 200
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(8, 20)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(204, 19)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "Nueva Fecha de Vencimiento :"
        '
        'FAjusteLote
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(428, 309)
        Me.ControlBox = False
        Me.Controls.Add(Me.TabControl1)
        Me.DoubleBuffered = True
        Me.Name = "FAjusteLote"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ACTUALIZACIÓN DE INFORMACIÓN"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage1.PerformLayout()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Windows.Forms.Label
    Friend WithEvents rbtpositivo As Windows.Forms.RadioButton
    Friend WithEvents rbtnegativo As Windows.Forms.RadioButton
    Friend WithEvents GroupBox1 As Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As Windows.Forms.GroupBox
    Friend WithEvents rbtmotupe As Windows.Forms.RadioButton
    Friend WithEvents rbtolmos As Windows.Forms.RadioButton
    Friend WithEvents Label2 As Windows.Forms.Label
    Friend WithEvents Label3 As Windows.Forms.Label
    Friend WithEvents txtcantidad As Windows.Forms.TextBox
    Friend WithEvents Label4 As Windows.Forms.Label
    Friend WithEvents Label5 As Windows.Forms.Label
    Public WithEvents txtproducto As Windows.Forms.TextBox
    Public WithEvents txtlote As Windows.Forms.TextBox
    Friend WithEvents TabControl1 As Windows.Forms.TabControl
    Friend WithEvents TabPage1 As Windows.Forms.TabPage
    Friend WithEvents TabPage2 As Windows.Forms.TabPage
    Friend WithEvents Label6 As Windows.Forms.Label
    Public WithEvents dtfecha_vencimiento As Windows.Forms.DateTimePicker
    Friend WithEvents btnsalir As DevComponents.DotNetBar.ButtonX
    Friend WithEvents btnguardar As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ButtonX1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents ButtonX2 As DevComponents.DotNetBar.ButtonX
End Class
