<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmActualizarEncuesta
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
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtdetalle = New System.Windows.Forms.TextBox()
        Me.txtcant_buzon = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtcant_encuesta = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_cant_comite = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtproblema = New System.Windows.Forms.RichTextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtsolucion = New System.Windows.Forms.RichTextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnagregar_labores = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.fecha = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtresponsable = New System.Windows.Forms.TextBox()
        Me.txtcant_personas = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label3.Location = New System.Drawing.Point(13, 51)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 15)
        Me.Label3.TabIndex = 182
        Me.Label3.Text = "Detalle :"
        '
        'txtdetalle
        '
        Me.txtdetalle.BackColor = System.Drawing.Color.Khaki
        Me.txtdetalle.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtdetalle.Location = New System.Drawing.Point(72, 49)
        Me.txtdetalle.MaxLength = 25
        Me.txtdetalle.Name = "txtdetalle"
        Me.txtdetalle.ReadOnly = True
        Me.txtdetalle.Size = New System.Drawing.Size(408, 20)
        Me.txtdetalle.TabIndex = 201
        '
        'txtcant_buzon
        '
        Me.txtcant_buzon.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcant_buzon.Location = New System.Drawing.Point(236, 99)
        Me.txtcant_buzon.MaxLength = 25
        Me.txtcant_buzon.Name = "txtcant_buzon"
        Me.txtcant_buzon.Size = New System.Drawing.Size(62, 20)
        Me.txtcant_buzon.TabIndex = 209
        Me.txtcant_buzon.Text = "0"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label9.Location = New System.Drawing.Point(74, 81)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(67, 15)
        Me.Label9.TabIndex = 206
        Me.Label9.Text = "ENCUESTA"
        '
        'txtcant_encuesta
        '
        Me.txtcant_encuesta.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcant_encuesta.Location = New System.Drawing.Point(72, 99)
        Me.txtcant_encuesta.MaxLength = 25
        Me.txtcant_encuesta.Name = "txtcant_encuesta"
        Me.txtcant_encuesta.Size = New System.Drawing.Size(69, 20)
        Me.txtcant_encuesta.TabIndex = 205
        Me.txtcant_encuesta.Text = "0"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label4.Location = New System.Drawing.Point(158, 81)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(61, 15)
        Me.Label4.TabIndex = 208
        Me.Label4.Text = "COMITÉ T"
        '
        'txt_cant_comite
        '
        Me.txt_cant_comite.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_cant_comite.Location = New System.Drawing.Point(157, 99)
        Me.txt_cant_comite.MaxLength = 25
        Me.txt_cant_comite.Name = "txt_cant_comite"
        Me.txt_cant_comite.Size = New System.Drawing.Size(64, 20)
        Me.txt_cant_comite.TabIndex = 207
        Me.txt_cant_comite.Text = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label6.Location = New System.Drawing.Point(243, 81)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(47, 15)
        Me.Label6.TabIndex = 210
        Me.Label6.Text = "BUZON"
        '
        'txtproblema
        '
        Me.txtproblema.Location = New System.Drawing.Point(16, 152)
        Me.txtproblema.MaxLength = 500
        Me.txtproblema.Name = "txtproblema"
        Me.txtproblema.Size = New System.Drawing.Size(464, 74)
        Me.txtproblema.TabIndex = 213
        Me.txtproblema.Text = ""
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label13.Location = New System.Drawing.Point(13, 133)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(68, 15)
        Me.Label13.TabIndex = 212
        Me.Label13.Text = "Problema :"
        '
        'txtsolucion
        '
        Me.txtsolucion.Location = New System.Drawing.Point(16, 248)
        Me.txtsolucion.MaxLength = 500
        Me.txtsolucion.Name = "txtsolucion"
        Me.txtsolucion.Size = New System.Drawing.Size(464, 69)
        Me.txtsolucion.TabIndex = 215
        Me.txtsolucion.Text = ""
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label1.Location = New System.Drawing.Point(13, 229)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 15)
        Me.Label1.TabIndex = 214
        Me.Label1.Text = "Solución :"
        '
        'btnagregar_labores
        '
        Me.btnagregar_labores.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnagregar_labores.Location = New System.Drawing.Point(124, 437)
        Me.btnagregar_labores.Name = "btnagregar_labores"
        Me.btnagregar_labores.Size = New System.Drawing.Size(94, 32)
        Me.btnagregar_labores.TabIndex = 216
        Me.btnagregar_labores.Text = "GUARDAR"
        Me.btnagregar_labores.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.Location = New System.Drawing.Point(266, 437)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(94, 32)
        Me.Button1.TabIndex = 217
        Me.Button1.Text = "CANCELAR"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label2.Location = New System.Drawing.Point(13, 320)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 15)
        Me.Label2.TabIndex = 218
        Me.Label2.Text = "Fecha Solución :"
        '
        'fecha
        '
        Me.fecha.Location = New System.Drawing.Point(16, 339)
        Me.fecha.Name = "fecha"
        Me.fecha.Size = New System.Drawing.Size(200, 20)
        Me.fecha.TabIndex = 219
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label5.Location = New System.Drawing.Point(13, 371)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(139, 15)
        Me.Label5.TabIndex = 220
        Me.Label5.Text = "Responsable Solución :"
        '
        'txtresponsable
        '
        Me.txtresponsable.Location = New System.Drawing.Point(16, 390)
        Me.txtresponsable.MaxLength = 100
        Me.txtresponsable.Name = "txtresponsable"
        Me.txtresponsable.Size = New System.Drawing.Size(464, 20)
        Me.txtresponsable.TabIndex = 221
        '
        'txtcant_personas
        '
        Me.txtcant_personas.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcant_personas.Location = New System.Drawing.Point(161, 12)
        Me.txtcant_personas.MaxLength = 25
        Me.txtcant_personas.Name = "txtcant_personas"
        Me.txtcant_personas.Size = New System.Drawing.Size(78, 20)
        Me.txtcant_personas.TabIndex = 222
        Me.txtcant_personas.Text = "0"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label15.Location = New System.Drawing.Point(13, 13)
        Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(138, 15)
        Me.Label15.TabIndex = 223
        Me.Label15.Text = "Cantidad de Personas :"
        '
        'FrmActualizarEncuesta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(496, 473)
        Me.Controls.Add(Me.txtcant_personas)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtresponsable)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.fecha)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnagregar_labores)
        Me.Controls.Add(Me.txtsolucion)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtproblema)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtcant_buzon)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtcant_encuesta)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txt_cant_comite)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtdetalle)
        Me.Controls.Add(Me.Label3)
        Me.DoubleBuffered = True
        Me.Name = "FrmActualizarEncuesta"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Actualización Encuesta"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label3 As Windows.Forms.Label
    Friend WithEvents Label9 As Windows.Forms.Label
    Friend WithEvents Label4 As Windows.Forms.Label
    Friend WithEvents Label6 As Windows.Forms.Label
    Friend WithEvents Label13 As Windows.Forms.Label
    Friend WithEvents Label1 As Windows.Forms.Label
    Friend WithEvents btnagregar_labores As Windows.Forms.Button
    Friend WithEvents Button1 As Windows.Forms.Button
    Public WithEvents txtdetalle As Windows.Forms.TextBox
    Public WithEvents txtcant_buzon As Windows.Forms.TextBox
    Public WithEvents txtcant_encuesta As Windows.Forms.TextBox
    Public WithEvents txt_cant_comite As Windows.Forms.TextBox
    Public WithEvents txtproblema As Windows.Forms.RichTextBox
    Public WithEvents txtsolucion As Windows.Forms.RichTextBox
    Friend WithEvents Label2 As Windows.Forms.Label
    Friend WithEvents fecha As Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As Windows.Forms.Label
    Friend WithEvents txtresponsable As Windows.Forms.TextBox
    Friend WithEvents Label15 As Windows.Forms.Label
    Public WithEvents txtcant_personas As Windows.Forms.TextBox
End Class
