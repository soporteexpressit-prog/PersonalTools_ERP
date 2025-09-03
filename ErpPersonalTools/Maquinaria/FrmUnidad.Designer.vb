<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmUnidad
    Inherits DevComponents.DotNetBar.OfficeForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUnidad))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.GroupBox3 = New Infragistics.Win.Misc.UltraGroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.UltraGroupBox1 = New Infragistics.Win.Misc.UltraGroupBox()
        Me.cbxcategoria = New System.Windows.Forms.ComboBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.txtcostoexceso = New System.Windows.Forms.TextBox()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.cktracklink = New System.Windows.Forms.CheckBox()
        Me.txtmotor = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.cbxcultivo = New System.Windows.Forms.ComboBox()
        Me.cbxfundo = New System.Windows.Forms.ComboBox()
        Me.txtcostoxhora = New System.Windows.Forms.TextBox()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.txthorasminimas = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtplaca = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtserie = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_nombre_imagen = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.dtfechafincontrato = New System.Windows.Forms.DateTimePicker()
        Me.dtfechainiciocontrato = New System.Windows.Forms.DateTimePicker()
        Me.cbxestado = New System.Windows.Forms.ComboBox()
        Me.txtcaracteristicas = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.btnlimpiar_seleccion = New Infragistics.Win.Misc.UltraButton()
        Me.pic_imagen = New System.Windows.Forms.PictureBox()
        Me.btn_imagen = New Infragistics.Win.Misc.UltraButton()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtnum_compra = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtcodigo_barras = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtalias = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtchasis = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtmodelo = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtmarca = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txttipobien = New System.Windows.Forms.TextBox()
        Me.txtcodigo = New Infragistics.Win.UltraWinEditors.UltraTextEditor()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btnguardar = New System.Windows.Forms.ToolStripButton()
        Me.btncerrar = New System.Windows.Forms.ToolStripButton()
        Me.BackgroundWorker2 = New System.ComponentModel.BackgroundWorker()
        Me.MensajeAyuda = New DevComponents.DotNetBar.SuperTooltip()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        CType(Me.GroupBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UltraGroupBox1.SuspendLayout()
        CType(Me.txt_nombre_imagen, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtcaracteristicas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_imagen, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtcodigo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox3
        '
        Me.GroupBox3.CaptionAlignment = Infragistics.Win.Misc.GroupBoxCaptionAlignment.Center
        Me.GroupBox3.Controls.Add(Me.Label1)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupBox3.HeaderBorderStyle = Infragistics.Win.UIElementBorderStyle.Rounded4Thick
        Me.GroupBox3.HeaderPosition = Infragistics.Win.Misc.GroupBoxHeaderPosition.TopOnBorder
        Me.GroupBox3.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox3.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(507, 134)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.Text = "INFORMACIÓN"
        Me.GroupBox3.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2007
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label1.Location = New System.Drawing.Point(10, 44)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(52, 15)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Codigo :"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label2.Location = New System.Drawing.Point(10, 77)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 15)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Descripción :"
        '
        'UltraGroupBox1
        '
        Me.UltraGroupBox1.CaptionAlignment = Infragistics.Win.Misc.GroupBoxCaptionAlignment.Center
        Me.UltraGroupBox1.Controls.Add(Me.cbxcategoria)
        Me.UltraGroupBox1.Controls.Add(Me.Label24)
        Me.UltraGroupBox1.Controls.Add(Me.txtcostoexceso)
        Me.UltraGroupBox1.Controls.Add(Me.Label21)
        Me.UltraGroupBox1.Controls.Add(Me.cktracklink)
        Me.UltraGroupBox1.Controls.Add(Me.txtmotor)
        Me.UltraGroupBox1.Controls.Add(Me.Label18)
        Me.UltraGroupBox1.Controls.Add(Me.cbxcultivo)
        Me.UltraGroupBox1.Controls.Add(Me.cbxfundo)
        Me.UltraGroupBox1.Controls.Add(Me.txtcostoxhora)
        Me.UltraGroupBox1.Controls.Add(Me.Label22)
        Me.UltraGroupBox1.Controls.Add(Me.txthorasminimas)
        Me.UltraGroupBox1.Controls.Add(Me.Label16)
        Me.UltraGroupBox1.Controls.Add(Me.Label13)
        Me.UltraGroupBox1.Controls.Add(Me.Label11)
        Me.UltraGroupBox1.Controls.Add(Me.txtplaca)
        Me.UltraGroupBox1.Controls.Add(Me.Label10)
        Me.UltraGroupBox1.Controls.Add(Me.txtserie)
        Me.UltraGroupBox1.Controls.Add(Me.Label5)
        Me.UltraGroupBox1.Controls.Add(Me.txt_nombre_imagen)
        Me.UltraGroupBox1.Controls.Add(Me.PictureBox3)
        Me.UltraGroupBox1.Controls.Add(Me.PictureBox2)
        Me.UltraGroupBox1.Controls.Add(Me.PictureBox1)
        Me.UltraGroupBox1.Controls.Add(Me.dtfechafincontrato)
        Me.UltraGroupBox1.Controls.Add(Me.dtfechainiciocontrato)
        Me.UltraGroupBox1.Controls.Add(Me.cbxestado)
        Me.UltraGroupBox1.Controls.Add(Me.txtcaracteristicas)
        Me.UltraGroupBox1.Controls.Add(Me.btnlimpiar_seleccion)
        Me.UltraGroupBox1.Controls.Add(Me.pic_imagen)
        Me.UltraGroupBox1.Controls.Add(Me.btn_imagen)
        Me.UltraGroupBox1.Controls.Add(Me.Label17)
        Me.UltraGroupBox1.Controls.Add(Me.Label19)
        Me.UltraGroupBox1.Controls.Add(Me.txtnum_compra)
        Me.UltraGroupBox1.Controls.Add(Me.Label20)
        Me.UltraGroupBox1.Controls.Add(Me.Label14)
        Me.UltraGroupBox1.Controls.Add(Me.Label15)
        Me.UltraGroupBox1.Controls.Add(Me.txtcodigo_barras)
        Me.UltraGroupBox1.Controls.Add(Me.Label12)
        Me.UltraGroupBox1.Controls.Add(Me.txtalias)
        Me.UltraGroupBox1.Controls.Add(Me.Label8)
        Me.UltraGroupBox1.Controls.Add(Me.txtchasis)
        Me.UltraGroupBox1.Controls.Add(Me.Label9)
        Me.UltraGroupBox1.Controls.Add(Me.txtmodelo)
        Me.UltraGroupBox1.Controls.Add(Me.Label7)
        Me.UltraGroupBox1.Controls.Add(Me.txtmarca)
        Me.UltraGroupBox1.Controls.Add(Me.Label6)
        Me.UltraGroupBox1.Controls.Add(Me.txttipobien)
        Me.UltraGroupBox1.Controls.Add(Me.txtcodigo)
        Me.UltraGroupBox1.Controls.Add(Me.Label3)
        Me.UltraGroupBox1.Controls.Add(Me.Label4)
        Me.UltraGroupBox1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.UltraGroupBox1.HeaderBorderStyle = Infragistics.Win.UIElementBorderStyle.Rounded4Thick
        Me.UltraGroupBox1.HeaderPosition = Infragistics.Win.Misc.GroupBoxHeaderPosition.TopOnBorder
        Me.UltraGroupBox1.Location = New System.Drawing.Point(0, 27)
        Me.UltraGroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.UltraGroupBox1.Name = "UltraGroupBox1"
        Me.UltraGroupBox1.Size = New System.Drawing.Size(1167, 450)
        Me.UltraGroupBox1.TabIndex = 3
        Me.UltraGroupBox1.Text = "INFORMACIÓN"
        '
        'cbxcategoria
        '
        Me.cbxcategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxcategoria.FormattingEnabled = True
        Me.cbxcategoria.Items.AddRange(New Object() {"PROPIO", "ALQUILADO"})
        Me.cbxcategoria.Location = New System.Drawing.Point(153, 60)
        Me.cbxcategoria.Name = "cbxcategoria"
        Me.cbxcategoria.Size = New System.Drawing.Size(189, 21)
        Me.cbxcategoria.TabIndex = 170
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.BackColor = System.Drawing.Color.Transparent
        Me.Label24.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label24.Location = New System.Drawing.Point(13, 60)
        Me.Label24.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(68, 15)
        Me.Label24.TabIndex = 169
        Me.Label24.Text = "Categoría :"
        '
        'txtcostoexceso
        '
        Me.txtcostoexceso.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcostoexceso.Location = New System.Drawing.Point(152, 402)
        Me.txtcostoexceso.MaxLength = 30
        Me.txtcostoexceso.Name = "txtcostoexceso"
        Me.txtcostoexceso.Size = New System.Drawing.Size(190, 20)
        Me.txtcostoexceso.TabIndex = 164
        Me.txtcostoexceso.Text = "0"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.BackColor = System.Drawing.Color.Transparent
        Me.Label21.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label21.Location = New System.Drawing.Point(13, 402)
        Me.Label21.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(123, 15)
        Me.Label21.TabIndex = 165
        Me.Label21.Text = "Costo por Exceso $ :"
        '
        'cktracklink
        '
        Me.cktracklink.AutoSize = True
        Me.cktracklink.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.cktracklink.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.cktracklink.Location = New System.Drawing.Point(398, 351)
        Me.cktracklink.Name = "cktracklink"
        Me.cktracklink.Size = New System.Drawing.Size(186, 19)
        Me.cktracklink.TabIndex = 163
        Me.cktracklink.Text = "REGISTRADO EN TRACKLINK"
        Me.cktracklink.UseVisualStyleBackColor = True
        '
        'txtmotor
        '
        Me.txtmotor.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtmotor.Location = New System.Drawing.Point(154, 244)
        Me.txtmotor.MaxLength = 50
        Me.txtmotor.Name = "txtmotor"
        Me.txtmotor.Size = New System.Drawing.Size(190, 20)
        Me.txtmotor.TabIndex = 4
        Me.txtmotor.Text = "000000000"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(13, 244)
        Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(46, 15)
        Me.Label18.TabIndex = 162
        Me.Label18.Text = "Motor :"
        '
        'cbxcultivo
        '
        Me.cbxcultivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxcultivo.FormattingEnabled = True
        Me.cbxcultivo.Items.AddRange(New Object() {"UVA", "PALTA", "ARÁNDANO", "VIVERO", "OTROS"})
        Me.cbxcultivo.Location = New System.Drawing.Point(152, 323)
        Me.cbxcultivo.Name = "cbxcultivo"
        Me.cbxcultivo.Size = New System.Drawing.Size(192, 21)
        Me.cbxcultivo.TabIndex = 8
        '
        'cbxfundo
        '
        Me.cbxfundo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxfundo.FormattingEnabled = True
        Me.cbxfundo.Items.AddRange(New Object() {"MOTUPE", "OLMOS"})
        Me.cbxfundo.Location = New System.Drawing.Point(152, 296)
        Me.cbxfundo.Name = "cbxfundo"
        Me.cbxfundo.Size = New System.Drawing.Size(192, 21)
        Me.cbxfundo.TabIndex = 7
        '
        'txtcostoxhora
        '
        Me.txtcostoxhora.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcostoxhora.Location = New System.Drawing.Point(152, 376)
        Me.txtcostoxhora.MaxLength = 30
        Me.txtcostoxhora.Name = "txtcostoxhora"
        Me.txtcostoxhora.Size = New System.Drawing.Size(190, 20)
        Me.txtcostoxhora.TabIndex = 10
        Me.txtcostoxhora.Text = "0"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.BackColor = System.Drawing.Color.Transparent
        Me.Label22.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label22.Location = New System.Drawing.Point(13, 376)
        Me.Label22.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(108, 15)
        Me.Label22.TabIndex = 158
        Me.Label22.Text = "Costo por Hora $ :"
        '
        'txthorasminimas
        '
        Me.txthorasminimas.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txthorasminimas.Location = New System.Drawing.Point(153, 350)
        Me.txthorasminimas.MaxLength = 30
        Me.txthorasminimas.Name = "txthorasminimas"
        Me.txthorasminimas.Size = New System.Drawing.Size(190, 20)
        Me.txthorasminimas.TabIndex = 9
        Me.txthorasminimas.Text = "0"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(13, 350)
        Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(137, 15)
        Me.Label16.TabIndex = 154
        Me.Label16.Text = "H. Minim. Contratadas :"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(13, 323)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(45, 15)
        Me.Label13.TabIndex = 152
        Me.Label13.Text = "Cultivo"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(13, 297)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(47, 15)
        Me.Label11.TabIndex = 150
        Me.Label11.Text = "Fundo :"
        '
        'txtplaca
        '
        Me.txtplaca.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtplaca.Location = New System.Drawing.Point(154, 218)
        Me.txtplaca.MaxLength = 20
        Me.txtplaca.Name = "txtplaca"
        Me.txtplaca.Size = New System.Drawing.Size(190, 20)
        Me.txtplaca.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(13, 218)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(45, 15)
        Me.Label10.TabIndex = 148
        Me.Label10.Text = "Placa :"
        '
        'txtserie
        '
        Me.txtserie.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtserie.Location = New System.Drawing.Point(922, 291)
        Me.txtserie.MaxLength = 40
        Me.txtserie.Name = "txtserie"
        Me.txtserie.Size = New System.Drawing.Size(190, 20)
        Me.txtserie.TabIndex = 5
        Me.txtserie.Text = "000000000"
        Me.txtserie.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(781, 291)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(43, 15)
        Me.Label5.TabIndex = 146
        Me.Label5.Text = "Serie :"
        Me.Label5.Visible = False
        '
        'txt_nombre_imagen
        '
        Me.txt_nombre_imagen.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txt_nombre_imagen.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txt_nombre_imagen.Location = New System.Drawing.Point(780, 56)
        Me.txt_nombre_imagen.Name = "txt_nombre_imagen"
        Me.txt_nombre_imagen.Size = New System.Drawing.Size(263, 21)
        Me.txt_nombre_imagen.TabIndex = 144
        Me.txt_nombre_imagen.Visible = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox3.Image = CType(resources.GetObject("PictureBox3.Image"), System.Drawing.Image)
        Me.PictureBox3.Location = New System.Drawing.Point(350, 138)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(24, 23)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.MensajeAyuda.SetSuperTooltip(Me.PictureBox3, New DevComponents.DotNetBar.SuperTooltipInfo("Ayuda", "", "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Registrar Nueva Área", Global.PersonalTools.My.Resources.Resources.help_32px, Nothing, DevComponents.DotNetBar.eTooltipColor.[Default], False, False, New System.Drawing.Size(0, 0)))
        Me.PictureBox3.TabIndex = 143
        Me.PictureBox3.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(350, 112)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(24, 23)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.MensajeAyuda.SetSuperTooltip(Me.PictureBox2, New DevComponents.DotNetBar.SuperTooltipInfo("Ayuda", "", "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Registrar Nueva Área", Global.PersonalTools.My.Resources.Resources.help_32px, Nothing, DevComponents.DotNetBar.eTooltipColor.[Default], False, False, New System.Drawing.Size(0, 0)))
        Me.PictureBox2.TabIndex = 142
        Me.PictureBox2.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(350, 86)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(24, 23)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.MensajeAyuda.SetSuperTooltip(Me.PictureBox1, New DevComponents.DotNetBar.SuperTooltipInfo("Ayuda", "", "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Registrar Nueva Área", Global.PersonalTools.My.Resources.Resources.help_32px, Nothing, DevComponents.DotNetBar.eTooltipColor.[Default], False, False, New System.Drawing.Size(0, 0)))
        Me.PictureBox1.TabIndex = 141
        Me.PictureBox1.TabStop = False
        '
        'dtfechafincontrato
        '
        Me.dtfechafincontrato.Location = New System.Drawing.Point(524, 83)
        Me.dtfechafincontrato.Name = "dtfechafincontrato"
        Me.dtfechafincontrato.Size = New System.Drawing.Size(224, 20)
        Me.dtfechafincontrato.TabIndex = 6
        '
        'dtfechainiciocontrato
        '
        Me.dtfechainiciocontrato.Location = New System.Drawing.Point(524, 58)
        Me.dtfechainiciocontrato.Name = "dtfechainiciocontrato"
        Me.dtfechainiciocontrato.Size = New System.Drawing.Size(224, 20)
        Me.dtfechainiciocontrato.TabIndex = 5
        '
        'cbxestado
        '
        Me.cbxestado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxestado.FormattingEnabled = True
        Me.cbxestado.Items.AddRange(New Object() {"ACTIVO", "INACTIVO", "MANTENIMIENTO"})
        Me.cbxestado.Location = New System.Drawing.Point(525, 137)
        Me.cbxestado.Name = "cbxestado"
        Me.cbxestado.Size = New System.Drawing.Size(223, 21)
        Me.cbxestado.TabIndex = 136
        '
        'txtcaracteristicas
        '
        Appearance1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance1.FontData.Name = "Calibri"
        Appearance1.FontData.SizeInPoints = 10.0!
        Me.txtcaracteristicas.Appearance = Appearance1
        Me.txtcaracteristicas.AutoSize = False
        Me.txtcaracteristicas.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtcaracteristicas.Location = New System.Drawing.Point(398, 196)
        Me.txtcaracteristicas.MaxLength = 200
        Me.txtcaracteristicas.Multiline = True
        Me.txtcaracteristicas.Name = "txtcaracteristicas"
        Me.txtcaracteristicas.Size = New System.Drawing.Size(351, 148)
        Me.txtcaracteristicas.TabIndex = 10
        Me.txtcaracteristicas.Text = "NINGUNO"
        '
        'btnlimpiar_seleccion
        '
        Me.btnlimpiar_seleccion.ButtonStyle = Infragistics.Win.UIElementButtonStyle.WindowsVistaButton
        Me.btnlimpiar_seleccion.Location = New System.Drawing.Point(1049, 129)
        Me.btnlimpiar_seleccion.Name = "btnlimpiar_seleccion"
        Me.btnlimpiar_seleccion.Size = New System.Drawing.Size(84, 38)
        Me.btnlimpiar_seleccion.TabIndex = 122
        Me.btnlimpiar_seleccion.TabStop = False
        Me.btnlimpiar_seleccion.Text = "Limpiar Imagen"
        Me.btnlimpiar_seleccion.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'pic_imagen
        '
        Me.pic_imagen.BackColor = System.Drawing.Color.Gainsboro
        Me.pic_imagen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pic_imagen.Image = Global.PersonalTools.My.Resources.Resources.sin_imagen
        Me.pic_imagen.Location = New System.Drawing.Point(781, 83)
        Me.pic_imagen.Name = "pic_imagen"
        Me.pic_imagen.Size = New System.Drawing.Size(262, 183)
        Me.pic_imagen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pic_imagen.TabIndex = 121
        Me.pic_imagen.TabStop = False
        '
        'btn_imagen
        '
        Me.btn_imagen.ButtonStyle = Infragistics.Win.UIElementButtonStyle.WindowsVistaButton
        Me.btn_imagen.Location = New System.Drawing.Point(1049, 85)
        Me.btn_imagen.Name = "btn_imagen"
        Me.btn_imagen.Size = New System.Drawing.Size(84, 38)
        Me.btn_imagen.TabIndex = 120
        Me.btn_imagen.TabStop = False
        Me.btn_imagen.Text = "Seleccionar Imagen"
        Me.btn_imagen.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(395, 138)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(52, 15)
        Me.Label17.TabIndex = 35
        Me.Label17.Text = "Estado :"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.Label19.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label19.Location = New System.Drawing.Point(395, 178)
        Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(101, 15)
        Me.Label19.TabIndex = 31
        Me.Label19.Text = "Características :"
        '
        'txtnum_compra
        '
        Me.txtnum_compra.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtnum_compra.Location = New System.Drawing.Point(524, 109)
        Me.txtnum_compra.MaxLength = 20
        Me.txtnum_compra.Name = "txtnum_compra"
        Me.txtnum_compra.Size = New System.Drawing.Size(224, 20)
        Me.txtnum_compra.TabIndex = 8
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.BackColor = System.Drawing.Color.Transparent
        Me.Label20.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label20.Location = New System.Drawing.Point(394, 111)
        Me.Label20.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(129, 15)
        Me.Label20.TabIndex = 29
        Me.Label20.Text = "N° Orden de Compra :"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(394, 85)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(109, 15)
        Me.Label14.TabIndex = 25
        Me.Label14.Text = "F. Fin de Contrato :"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(394, 59)
        Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(123, 15)
        Me.Label15.TabIndex = 23
        Me.Label15.Text = "F. Inicio de Contrato :"
        '
        'txtcodigo_barras
        '
        Me.txtcodigo_barras.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcodigo_barras.Location = New System.Drawing.Point(153, 271)
        Me.txtcodigo_barras.MaxLength = 40
        Me.txtcodigo_barras.Name = "txtcodigo_barras"
        Me.txtcodigo_barras.Size = New System.Drawing.Size(190, 20)
        Me.txtcodigo_barras.TabIndex = 6
        Me.txtcodigo_barras.Text = "000000000"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(13, 271)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(111, 15)
        Me.Label12.TabIndex = 19
        Me.Label12.Text = "Código de Barras :"
        '
        'txtalias
        '
        Me.txtalias.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtalias.Location = New System.Drawing.Point(154, 164)
        Me.txtalias.MaxLength = 50
        Me.txtalias.Name = "txtalias"
        Me.txtalias.Size = New System.Drawing.Size(190, 20)
        Me.txtalias.TabIndex = 0
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(13, 166)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(41, 15)
        Me.Label8.TabIndex = 17
        Me.Label8.Text = "Alias :"
        '
        'txtchasis
        '
        Me.txtchasis.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtchasis.Location = New System.Drawing.Point(154, 192)
        Me.txtchasis.MaxLength = 20
        Me.txtchasis.Name = "txtchasis"
        Me.txtchasis.Size = New System.Drawing.Size(190, 20)
        Me.txtchasis.TabIndex = 1
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(13, 192)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(52, 15)
        Me.Label9.TabIndex = 15
        Me.Label9.Text = "Chasis :"
        '
        'txtmodelo
        '
        Me.txtmodelo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtmodelo.Location = New System.Drawing.Point(154, 138)
        Me.txtmodelo.MaxLength = 50
        Me.txtmodelo.Name = "txtmodelo"
        Me.txtmodelo.ReadOnly = True
        Me.txtmodelo.Size = New System.Drawing.Size(190, 20)
        Me.txtmodelo.TabIndex = 10
        Me.txtmodelo.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(13, 140)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(54, 15)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Modelo :"
        '
        'txtmarca
        '
        Me.txtmarca.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtmarca.Location = New System.Drawing.Point(154, 112)
        Me.txtmarca.MaxLength = 50
        Me.txtmarca.Name = "txtmarca"
        Me.txtmarca.ReadOnly = True
        Me.txtmarca.Size = New System.Drawing.Size(190, 20)
        Me.txtmarca.TabIndex = 8
        Me.txtmarca.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(13, 114)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(49, 15)
        Me.Label6.TabIndex = 7
        Me.Label6.Text = "Marca :"
        '
        'txttipobien
        '
        Me.txttipobien.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txttipobien.Location = New System.Drawing.Point(154, 86)
        Me.txttipobien.MaxLength = 50
        Me.txttipobien.Name = "txttipobien"
        Me.txttipobien.ReadOnly = True
        Me.txttipobien.Size = New System.Drawing.Size(190, 20)
        Me.txttipobien.TabIndex = 3
        Me.txttipobien.TabStop = False
        '
        'txtcodigo
        '
        Me.txtcodigo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtcodigo.DisplayStyle = Infragistics.Win.EmbeddableElementDisplayStyle.Office2007
        Me.txtcodigo.Enabled = False
        Me.txtcodigo.Location = New System.Drawing.Point(154, 32)
        Me.txtcodigo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtcodigo.Name = "txtcodigo"
        Me.txtcodigo.Size = New System.Drawing.Size(83, 21)
        Me.txtcodigo.TabIndex = 3
        Me.txtcodigo.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(13, 35)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 15)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Código :"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(13, 88)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(37, 15)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Tipo :"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnguardar, Me.btncerrar})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Margin = New System.Windows.Forms.Padding(2)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(1167, 27)
        Me.ToolStrip1.TabIndex = 0
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btnguardar
        '
        Me.btnguardar.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnguardar.ForeColor = System.Drawing.Color.White
        Me.btnguardar.Image = Global.PersonalTools.My.Resources.Resources.guardar1
        Me.btnguardar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnguardar.Name = "btnguardar"
        Me.btnguardar.Size = New System.Drawing.Size(90, 24)
        Me.btnguardar.Text = "GUARDAR "
        Me.btnguardar.ToolTipText = "GUARDAR"
        '
        'btncerrar
        '
        Me.btncerrar.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncerrar.ForeColor = System.Drawing.Color.White
        Me.btncerrar.Image = Global.PersonalTools.My.Resources.Resources.door_out
        Me.btncerrar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btncerrar.Name = "btncerrar"
        Me.btncerrar.Size = New System.Drawing.Size(78, 24)
        Me.btncerrar.Text = "CERRAR"
        Me.btncerrar.ToolTipText = "CERRAR"
        '
        'BackgroundWorker2
        '
        Me.BackgroundWorker2.WorkerSupportsCancellation = True
        '
        'MensajeAyuda
        '
        Me.MensajeAyuda.DefaultTooltipSettings = New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Nothing, Nothing, DevComponents.DotNetBar.eTooltipColor.Gray)
        Me.MensajeAyuda.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'FrmUnidad
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1167, 477)
        Me.Controls.Add(Me.UltraGroupBox1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        Me.MinimumSize = New System.Drawing.Size(356, 327)
        Me.Name = "FrmUnidad"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "UNIDADES"
        CType(Me.GroupBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.UltraGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UltraGroupBox1.ResumeLayout(False)
        Me.UltraGroupBox1.PerformLayout()
        CType(Me.txt_nombre_imagen, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtcaracteristicas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_imagen, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtcodigo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents GroupBox3 As Infragistics.Win.Misc.UltraGroupBox

    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents btncerrar As System.Windows.Forms.ToolStripButton
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker

    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents UltraGroupBox1 As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents Label3 As Windows.Forms.Label
    Friend WithEvents Label4 As Windows.Forms.Label
    Friend WithEvents btnguardar As Windows.Forms.ToolStripButton
    Friend WithEvents txtcodigo As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents MensajeAyuda As DevComponents.DotNetBar.SuperTooltip
    Friend WithEvents txttipobien As Windows.Forms.TextBox
    Friend WithEvents txtalias As Windows.Forms.TextBox
    Friend WithEvents Label8 As Windows.Forms.Label
    Friend WithEvents txtchasis As Windows.Forms.TextBox
    Friend WithEvents Label9 As Windows.Forms.Label
    Friend WithEvents txtmodelo As Windows.Forms.TextBox
    Friend WithEvents Label7 As Windows.Forms.Label
    Friend WithEvents txtmarca As Windows.Forms.TextBox
    Friend WithEvents Label6 As Windows.Forms.Label
    Friend WithEvents Label17 As Windows.Forms.Label
    Friend WithEvents Label19 As Windows.Forms.Label
    Friend WithEvents txtnum_compra As Windows.Forms.TextBox
    Friend WithEvents Label20 As Windows.Forms.Label
    Friend WithEvents Label14 As Windows.Forms.Label
    Friend WithEvents Label15 As Windows.Forms.Label
    Friend WithEvents txtcodigo_barras As Windows.Forms.TextBox
    Friend WithEvents Label12 As Windows.Forms.Label
    Friend WithEvents txtcaracteristicas As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents btnlimpiar_seleccion As Infragistics.Win.Misc.UltraButton
    Friend WithEvents pic_imagen As Windows.Forms.PictureBox
    Friend WithEvents btn_imagen As Infragistics.Win.Misc.UltraButton
    Friend WithEvents dtfechafincontrato As Windows.Forms.DateTimePicker
    Friend WithEvents dtfechainiciocontrato As Windows.Forms.DateTimePicker
    Friend WithEvents cbxestado As Windows.Forms.ComboBox
    Friend WithEvents PictureBox3 As Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As Windows.Forms.PictureBox
    Friend WithEvents OpenFileDialog1 As Windows.Forms.OpenFileDialog
    Friend WithEvents txt_nombre_imagen As Infragistics.Win.UltraWinEditors.UltraTextEditor
    Friend WithEvents cbxcultivo As Windows.Forms.ComboBox
    Friend WithEvents cbxfundo As Windows.Forms.ComboBox
    Friend WithEvents txtcostoxhora As Windows.Forms.TextBox
    Friend WithEvents Label22 As Windows.Forms.Label
    Friend WithEvents txthorasminimas As Windows.Forms.TextBox
    Friend WithEvents Label16 As Windows.Forms.Label
    Friend WithEvents Label13 As Windows.Forms.Label
    Friend WithEvents Label11 As Windows.Forms.Label
    Friend WithEvents txtplaca As Windows.Forms.TextBox
    Friend WithEvents Label10 As Windows.Forms.Label
    Friend WithEvents txtserie As Windows.Forms.TextBox
    Friend WithEvents Label5 As Windows.Forms.Label
    Friend WithEvents cktracklink As Windows.Forms.CheckBox
    Friend WithEvents txtmotor As Windows.Forms.TextBox
    Friend WithEvents Label18 As Windows.Forms.Label
    Friend WithEvents txtcostoexceso As Windows.Forms.TextBox
    Friend WithEvents Label21 As Windows.Forms.Label
    Friend WithEvents cbxcategoria As Windows.Forms.ComboBox
    Friend WithEvents Label24 As Windows.Forms.Label
End Class
