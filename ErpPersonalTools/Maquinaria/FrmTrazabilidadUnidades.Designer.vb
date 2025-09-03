<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTrazabilidadUnidades
    Inherits System.Windows.Forms.Form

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
        Dim Appearance17 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance18 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance19 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance20 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance28 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance21 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance22 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance23 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance24 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance25 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance26 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance27 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance29 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance30 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance31 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance32 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.GMapControl1 = New GMap.NET.WindowsForms.GMapControl()
        Me.dtfecha = New System.Windows.Forms.DateTimePicker()
        Me.cbxtipomapas = New System.Windows.Forms.ComboBox()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btnexportar_excel = New System.Windows.Forms.ToolStripButton()
        Me.btn_cerrar = New System.Windows.Forms.ToolStripButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.UltraLabel4 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblplaca = New System.Windows.Forms.Label()
        Me.UltraLabel2 = New Infragistics.Win.Misc.UltraLabel()
        Me.lblalias = New System.Windows.Forms.Label()
        Me.GrupoMasOpcionesBusqueda = New Infragistics.Win.Misc.UltraGroupBox()
        Me.lblhorasparadas = New Infragistics.Win.Misc.UltraLabel()
        Me.lblnumexcesos = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxhorario = New System.Windows.Forms.ComboBox()
        Me.CheckedListBox1 = New System.Windows.Forms.CheckedListBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.UltraButton1 = New Infragistics.Win.Misc.UltraButton()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btn_buscar = New Infragistics.Win.Misc.UltraButton()
        Me.ckruta = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.ckmarcador = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ck5 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.ck4 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.ck1 = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.UltraLabel5 = New Infragistics.Win.Misc.UltraLabel()
        Me.PictureBox9 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.UltraLabel11 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel12 = New Infragistics.Win.Misc.UltraLabel()
        Me.UltraLabel6 = New Infragistics.Win.Misc.UltraLabel()
        Me.ToolStrip1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.GrupoMasOpcionesBusqueda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrupoMasOpcionesBusqueda.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GMapControl1
        '
        Me.GMapControl1.BackColor = System.Drawing.Color.White
        Me.GMapControl1.Bearing = 0!
        Me.GMapControl1.CanDragMap = True
        Me.GMapControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GMapControl1.EmptyTileColor = System.Drawing.Color.Navy
        Me.GMapControl1.GrayScaleMode = False
        Me.GMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow
        Me.GMapControl1.LevelsKeepInMemory = 5
        Me.GMapControl1.Location = New System.Drawing.Point(0, 220)
        Me.GMapControl1.Margin = New System.Windows.Forms.Padding(2)
        Me.GMapControl1.MarkersEnabled = True
        Me.GMapControl1.MaxZoom = 2
        Me.GMapControl1.MinZoom = 2
        Me.GMapControl1.MouseWheelZoomEnabled = True
        Me.GMapControl1.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.ViewCenter
        Me.GMapControl1.Name = "GMapControl1"
        Me.GMapControl1.NegativeMode = False
        Me.GMapControl1.PolygonsEnabled = True
        Me.GMapControl1.RetryLoadTile = 0
        Me.GMapControl1.RoutesEnabled = True
        Me.GMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.[Integer]
        Me.GMapControl1.SelectedAreaFillColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(105, Byte), Integer), CType(CType(225, Byte), Integer))
        Me.GMapControl1.ShowTileGridLines = False
        Me.GMapControl1.Size = New System.Drawing.Size(1187, 545)
        Me.GMapControl1.TabIndex = 2
        Me.GMapControl1.Zoom = 0R
        '
        'dtfecha
        '
        Me.dtfecha.Location = New System.Drawing.Point(110, 9)
        Me.dtfecha.Name = "dtfecha"
        Me.dtfecha.Size = New System.Drawing.Size(215, 20)
        Me.dtfecha.TabIndex = 7
        '
        'cbxtipomapas
        '
        Me.cbxtipomapas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxtipomapas.FormattingEnabled = True
        Me.cbxtipomapas.Items.AddRange(New Object() {"Google Maps", "Satelital"})
        Me.cbxtipomapas.Location = New System.Drawing.Point(111, 38)
        Me.cbxtipomapas.Margin = New System.Windows.Forms.Padding(2)
        Me.cbxtipomapas.Name = "cbxtipomapas"
        Me.cbxtipomapas.Size = New System.Drawing.Size(214, 22)
        Me.cbxtipomapas.TabIndex = 2
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ToolStrip1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnexportar_excel, Me.btn_cerrar})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 193)
        Me.ToolStrip1.Margin = New System.Windows.Forms.Padding(2)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStrip1.Size = New System.Drawing.Size(1449, 27)
        Me.ToolStrip1.TabIndex = 21
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btnexportar_excel
        '
        Me.btnexportar_excel.AutoToolTip = False
        Me.btnexportar_excel.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btnexportar_excel.ForeColor = System.Drawing.Color.White
        Me.btnexportar_excel.Image = Global.PersonalTools.My.Resources.Resources.excel_distrinor
        Me.btnexportar_excel.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnexportar_excel.Name = "btnexportar_excel"
        Me.btnexportar_excel.Size = New System.Drawing.Size(116, 24)
        Me.btnexportar_excel.Text = " EXPORTAR    "
        '
        'btn_cerrar
        '
        Me.btn_cerrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btn_cerrar.ForeColor = System.Drawing.Color.White
        Me.btn_cerrar.Image = Global.PersonalTools.My.Resources.Resources.door_out
        Me.btn_cerrar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btn_cerrar.Name = "btn_cerrar"
        Me.btn_cerrar.Size = New System.Drawing.Size(100, 24)
        Me.btn_cerrar.Text = " CERRAR    "
        Me.btn_cerrar.ToolTipText = "Cerrar"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.UltraLabel4)
        Me.Panel2.Controls.Add(Me.lblplaca)
        Me.Panel2.Controls.Add(Me.UltraLabel2)
        Me.Panel2.Controls.Add(Me.lblalias)
        Me.Panel2.Controls.Add(Me.GrupoMasOpcionesBusqueda)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1449, 193)
        Me.Panel2.TabIndex = 22
        '
        'UltraLabel4
        '
        Appearance17.BackColor = System.Drawing.Color.Transparent
        Appearance17.FontData.SizeInPoints = 15.0!
        Appearance17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance17.TextVAlignAsString = "Middle"
        Me.UltraLabel4.Appearance = Appearance17
        Me.UltraLabel4.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel4.Location = New System.Drawing.Point(357, 6)
        Me.UltraLabel4.Name = "UltraLabel4"
        Me.UltraLabel4.Size = New System.Drawing.Size(71, 43)
        Me.UltraLabel4.TabIndex = 162
        Me.UltraLabel4.Text = "Placa :"
        '
        'lblplaca
        '
        Me.lblplaca.AutoSize = True
        Me.lblplaca.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblplaca.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblplaca.Location = New System.Drawing.Point(427, 16)
        Me.lblplaca.Name = "lblplaca"
        Me.lblplaca.Size = New System.Drawing.Size(240, 22)
        Me.lblplaca.TabIndex = 161
        Me.lblplaca.Text = "CONTROL DE UNIDADES"
        '
        'UltraLabel2
        '
        Appearance18.BackColor = System.Drawing.Color.Transparent
        Appearance18.FontData.SizeInPoints = 15.0!
        Appearance18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance18.TextVAlignAsString = "Middle"
        Me.UltraLabel2.Appearance = Appearance18
        Me.UltraLabel2.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel2.Location = New System.Drawing.Point(13, 7)
        Me.UltraLabel2.Name = "UltraLabel2"
        Me.UltraLabel2.Size = New System.Drawing.Size(71, 43)
        Me.UltraLabel2.TabIndex = 160
        Me.UltraLabel2.Text = "Alias :"
        '
        'lblalias
        '
        Me.lblalias.AutoSize = True
        Me.lblalias.Font = New System.Drawing.Font("Arial", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblalias.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblalias.Location = New System.Drawing.Point(83, 17)
        Me.lblalias.Name = "lblalias"
        Me.lblalias.Size = New System.Drawing.Size(240, 22)
        Me.lblalias.TabIndex = 128
        Me.lblalias.Text = "CONTROL DE UNIDADES"
        '
        'GrupoMasOpcionesBusqueda
        '
        Appearance19.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance19.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance19.BorderColor = System.Drawing.Color.Black
        Me.GrupoMasOpcionesBusqueda.Appearance = Appearance19
        Appearance20.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance20.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance20.BorderColor = System.Drawing.Color.Black
        Me.GrupoMasOpcionesBusqueda.ContentAreaAppearance = Appearance20
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.lblhorasparadas)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.lblnumexcesos)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.UltraLabel13)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.cbxhorario)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.CheckedListBox1)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.PictureBox1)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.UltraButton1)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.UltraLabel1)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.dtfecha)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.btn_buscar)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.ckruta)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.ckmarcador)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.UltraLabel3)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.cbxtipomapas)
        Me.GrupoMasOpcionesBusqueda.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.GrupoMasOpcionesBusqueda.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Appearance28.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance28.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance28.BorderColor = System.Drawing.Color.White
        Appearance28.BorderColor2 = System.Drawing.Color.White
        Appearance28.BorderColor3DBase = System.Drawing.Color.White
        Appearance28.FontData.BoldAsString = "False"
        Appearance28.FontData.Name = "Segoe UI"
        Appearance28.FontData.SizeInPoints = 10.0!
        Appearance28.ForeColor = System.Drawing.Color.White
        Me.GrupoMasOpcionesBusqueda.HeaderAppearance = Appearance28
        Me.GrupoMasOpcionesBusqueda.HeaderPosition = Infragistics.Win.Misc.GroupBoxHeaderPosition.TopOutsideBorder
        Me.GrupoMasOpcionesBusqueda.Location = New System.Drawing.Point(0, 55)
        Me.GrupoMasOpcionesBusqueda.Name = "GrupoMasOpcionesBusqueda"
        Me.GrupoMasOpcionesBusqueda.Size = New System.Drawing.Size(1449, 138)
        Me.GrupoMasOpcionesBusqueda.TabIndex = 22
        Me.GrupoMasOpcionesBusqueda.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2003
        '
        'lblhorasparadas
        '
        Appearance21.BackColor = System.Drawing.Color.Transparent
        Appearance21.FontData.BoldAsString = "True"
        Appearance21.FontData.SizeInPoints = 12.0!
        Appearance21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Appearance21.TextVAlignAsString = "Middle"
        Me.lblhorasparadas.Appearance = Appearance21
        Me.lblhorasparadas.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblhorasparadas.Location = New System.Drawing.Point(1013, 15)
        Me.lblhorasparadas.Name = "lblhorasparadas"
        Me.lblhorasparadas.Size = New System.Drawing.Size(252, 43)
        Me.lblhorasparadas.TabIndex = 165
        Me.lblhorasparadas.Text = "Total Horas de Paradas :"
        '
        'lblnumexcesos
        '
        Appearance22.BackColor = System.Drawing.Color.Transparent
        Appearance22.FontData.BoldAsString = "True"
        Appearance22.FontData.SizeInPoints = 12.0!
        Appearance22.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Appearance22.TextVAlignAsString = "Middle"
        Me.lblnumexcesos.Appearance = Appearance22
        Me.lblnumexcesos.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblnumexcesos.Location = New System.Drawing.Point(718, 15)
        Me.lblnumexcesos.Name = "lblnumexcesos"
        Me.lblnumexcesos.Size = New System.Drawing.Size(252, 43)
        Me.lblnumexcesos.TabIndex = 164
        Me.lblnumexcesos.Text = "N° Excesos Velocidad :"
        '
        'UltraLabel13
        '
        Appearance23.BackColor = System.Drawing.Color.Transparent
        Appearance23.FontData.SizeInPoints = 9.0!
        Appearance23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance23.TextVAlignAsString = "Middle"
        Me.UltraLabel13.Appearance = Appearance23
        Me.UltraLabel13.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel13.Location = New System.Drawing.Point(13, 64)
        Me.UltraLabel13.Name = "UltraLabel13"
        Me.UltraLabel13.Size = New System.Drawing.Size(96, 20)
        Me.UltraLabel13.TabIndex = 163
        Me.UltraLabel13.Text = "Horario :"
        '
        'cbxhorario
        '
        Me.cbxhorario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxhorario.FormattingEnabled = True
        Me.cbxhorario.Items.AddRange(New Object() {"TODOS", "AM", "PM"})
        Me.cbxhorario.Location = New System.Drawing.Point(111, 64)
        Me.cbxhorario.Margin = New System.Windows.Forms.Padding(2)
        Me.cbxhorario.Name = "cbxhorario"
        Me.cbxhorario.Size = New System.Drawing.Size(214, 22)
        Me.cbxhorario.TabIndex = 162
        '
        'CheckedListBox1
        '
        Me.CheckedListBox1.FormattingEnabled = True
        Me.CheckedListBox1.Location = New System.Drawing.Point(1296, -21)
        Me.CheckedListBox1.Name = "CheckedListBox1"
        Me.CheckedListBox1.Size = New System.Drawing.Size(120, 19)
        Me.CheckedListBox1.TabIndex = 161
        Me.CheckedListBox1.Visible = False

        '
        'UltraButton1
        '
        Appearance24.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance24.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance24.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance24.FontData.BoldAsString = "False"
        Appearance24.FontData.Name = "Segoe UI Semibold"
        Appearance24.FontData.SizeInPoints = 11.0!
        Appearance24.ForeColor = System.Drawing.Color.White
        Me.UltraButton1.Appearance = Appearance24
        Me.UltraButton1.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Office2003ToolbarButton
        Me.UltraButton1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.UltraButton1.Location = New System.Drawing.Point(481, 19)
        Me.UltraButton1.Name = "UltraButton1"
        Me.UltraButton1.Size = New System.Drawing.Size(173, 39)
        Me.UltraButton1.TabIndex = 158
        Me.UltraButton1.TabStop = False
        Me.UltraButton1.Text = "EJEMPLO DE ZONA"
        Me.UltraButton1.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        Me.UltraButton1.Visible = False
        '
        'UltraLabel1
        '
        Appearance25.BackColor = System.Drawing.Color.Transparent
        Appearance25.FontData.SizeInPoints = 9.0!
        Appearance25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance25.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance25
        Me.UltraLabel1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(50, 9)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(48, 20)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "Fecha :"
        '
        'btn_buscar
        '
        Appearance26.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance26.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance26.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance26.FontData.BoldAsString = "False"
        Appearance26.FontData.Name = "Segoe UI Semibold"
        Appearance26.FontData.SizeInPoints = 11.0!
        Appearance26.ForeColor = System.Drawing.Color.White
        Me.btn_buscar.Appearance = Appearance26
        Me.btn_buscar.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Office2003ToolbarButton
        Me.btn_buscar.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btn_buscar.Location = New System.Drawing.Point(357, 19)
        Me.btn_buscar.Name = "btn_buscar"
        Me.btn_buscar.Size = New System.Drawing.Size(101, 39)
        Me.btn_buscar.TabIndex = 2
        Me.btn_buscar.TabStop = False
        Me.btn_buscar.Text = "BUSCAR"
        Me.btn_buscar.UseOsThemes = Infragistics.Win.DefaultableBoolean.[False]
        '
        'ckruta
        '
        Me.ckruta.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.ckruta.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ckruta.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ckruta.Location = New System.Drawing.Point(111, 94)
        Me.ckruta.Name = "ckruta"
        Me.ckruta.Size = New System.Drawing.Size(79, 23)
        Me.ckruta.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ckruta.TabIndex = 157
        Me.ckruta.Text = "Ver Ruta"
        Me.ckruta.TextColor = System.Drawing.Color.MidnightBlue
        '
        'ckmarcador
        '
        Me.ckmarcador.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.ckmarcador.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ckmarcador.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ckmarcador.Location = New System.Drawing.Point(263, 94)
        Me.ckmarcador.Name = "ckmarcador"
        Me.ckmarcador.Size = New System.Drawing.Size(110, 23)
        Me.ckmarcador.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ckmarcador.TabIndex = 156
        Me.ckmarcador.Text = "Ver Marcadores"
        Me.ckmarcador.TextColor = System.Drawing.Color.MidnightBlue
        Me.ckmarcador.Visible = False
        '
        'UltraLabel3
        '
        Appearance27.BackColor = System.Drawing.Color.Transparent
        Appearance27.FontData.SizeInPoints = 9.0!
        Appearance27.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance27.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance27
        Me.UltraLabel3.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(13, 38)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(96, 20)
        Me.UltraLabel3.TabIndex = 131
        Me.UltraLabel3.Text = "Tipo de Mapa :"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ck5)
        Me.Panel1.Controls.Add(Me.ck4)
        Me.Panel1.Controls.Add(Me.ck1)
        Me.Panel1.Controls.Add(Me.UltraLabel5)
        Me.Panel1.Controls.Add(Me.PictureBox9)
        Me.Panel1.Controls.Add(Me.PictureBox4)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Controls.Add(Me.UltraLabel11)
        Me.Panel1.Controls.Add(Me.UltraLabel12)
        Me.Panel1.Controls.Add(Me.UltraLabel6)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.Panel1.Location = New System.Drawing.Point(1187, 220)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(262, 545)
        Me.Panel1.TabIndex = 23
        '
        'ck5
        '
        Me.ck5.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.ck5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ck5.Checked = True
        Me.ck5.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ck5.CheckValue = "Y"
        Me.ck5.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ck5.Location = New System.Drawing.Point(20, 128)
        Me.ck5.Name = "ck5"
        Me.ck5.Size = New System.Drawing.Size(17, 23)
        Me.ck5.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ck5.TabIndex = 186
        Me.ck5.TextColor = System.Drawing.Color.MidnightBlue
        '
        'ck4
        '
        Me.ck4.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.ck4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ck4.Checked = True
        Me.ck4.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ck4.CheckValue = "Y"
        Me.ck4.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ck4.Location = New System.Drawing.Point(20, 92)
        Me.ck4.Name = "ck4"
        Me.ck4.Size = New System.Drawing.Size(17, 23)
        Me.ck4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ck4.TabIndex = 185
        Me.ck4.TextColor = System.Drawing.Color.MidnightBlue
        '
        'ck1
        '
        Me.ck1.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.ck1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ck1.Checked = True
        Me.ck1.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ck1.CheckValue = "Y"
        Me.ck1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ck1.Location = New System.Drawing.Point(20, 51)
        Me.ck1.Name = "ck1"
        Me.ck1.Size = New System.Drawing.Size(17, 23)
        Me.ck1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ck1.TabIndex = 160
        Me.ck1.TextColor = System.Drawing.Color.MidnightBlue
        '
        'UltraLabel5
        '
        Appearance29.BackColor = System.Drawing.Color.Transparent
        Appearance29.FontData.SizeInPoints = 15.0!
        Appearance29.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance29.TextVAlignAsString = "Middle"
        Me.UltraLabel5.Appearance = Appearance29
        Me.UltraLabel5.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel5.Location = New System.Drawing.Point(84, 3)
        Me.UltraLabel5.Name = "UltraLabel5"
        Me.UltraLabel5.Size = New System.Drawing.Size(91, 43)
        Me.UltraLabel5.TabIndex = 163
        Me.UltraLabel5.Text = "Leyenda"
        '
        'PictureBox9
        '
        Me.PictureBox9.Anchor = CType((System.Windows.Forms.AnchorStyles.Top OrElse System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox9.Image = Global.PersonalTools.My.Resources.Resources.red_dot
        Me.PictureBox9.Location = New System.Drawing.Point(43, 124)
        Me.PictureBox9.Name = "PictureBox9"
        Me.PictureBox9.Size = New System.Drawing.Size(35, 33)
        Me.PictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox9.TabIndex = 176
        Me.PictureBox9.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top OrElse System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox4.Image = Global.PersonalTools.My.Resources.Resources.orange_dot
        Me.PictureBox4.Location = New System.Drawing.Point(43, 88)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(35, 33)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 175
        Me.PictureBox4.TabStop = False
        '
        'PictureBox2
        '
        Me.PictureBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top OrElse System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox2.Image = Global.PersonalTools.My.Resources.Resources.blue_dot
        Me.PictureBox2.Location = New System.Drawing.Point(43, 47)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(35, 33)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 161
        Me.PictureBox2.TabStop = False
        '
        'UltraLabel11
        '
        Appearance30.BackColor = System.Drawing.Color.Transparent
        Appearance30.FontData.SizeInPoints = 9.0!
        Appearance30.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance30.TextVAlignAsString = "Middle"
        Me.UltraLabel11.Appearance = Appearance30
        Me.UltraLabel11.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel11.Location = New System.Drawing.Point(84, 131)
        Me.UltraLabel11.Name = "UltraLabel11"
        Me.UltraLabel11.Size = New System.Drawing.Size(145, 20)
        Me.UltraLabel11.TabIndex = 166
        Me.UltraLabel11.Text = "Exceso Velocidad"
        '
        'UltraLabel12
        '
        Appearance31.BackColor = System.Drawing.Color.Transparent
        Appearance31.FontData.SizeInPoints = 9.0!
        Appearance31.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance31.TextVAlignAsString = "Middle"
        Me.UltraLabel12.Appearance = Appearance31
        Me.UltraLabel12.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel12.Location = New System.Drawing.Point(84, 92)
        Me.UltraLabel12.Name = "UltraLabel12"
        Me.UltraLabel12.Size = New System.Drawing.Size(145, 20)
        Me.UltraLabel12.TabIndex = 165
        Me.UltraLabel12.Text = "En Movimiento"
        '
        'UltraLabel6
        '
        Appearance32.BackColor = System.Drawing.Color.Transparent
        Appearance32.FontData.SizeInPoints = 9.0!
        Appearance32.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance32.TextVAlignAsString = "Middle"
        Me.UltraLabel6.Appearance = Appearance32
        Me.UltraLabel6.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel6.Location = New System.Drawing.Point(84, 54)
        Me.UltraLabel6.Name = "UltraLabel6"
        Me.UltraLabel6.Size = New System.Drawing.Size(145, 20)
        Me.UltraLabel6.TabIndex = 162
        Me.UltraLabel6.Text = "Paradas"
        '
        'FrmTrazabilidadUnidades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1449, 765)
        Me.Controls.Add(Me.GMapControl1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.Panel2)
        Me.Name = "FrmTrazabilidadUnidades"
        Me.Text = "TRAZABILIDAD DE UNIDAD"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.GrupoMasOpcionesBusqueda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrupoMasOpcionesBusqueda.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.PictureBox9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GMapControl1 As GMap.NET.WindowsForms.GMapControl
    Friend WithEvents cbxtipomapas As Windows.Forms.ComboBox
    Friend WithEvents dtfecha As Windows.Forms.DateTimePicker
    Friend WithEvents ToolStrip1 As Windows.Forms.ToolStrip
    Friend WithEvents btnexportar_excel As Windows.Forms.ToolStripButton
    Friend WithEvents btn_cerrar As Windows.Forms.ToolStripButton
    Friend WithEvents Panel2 As Windows.Forms.Panel
    Friend WithEvents GrupoMasOpcionesBusqueda As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btn_buscar As Infragistics.Win.Misc.UltraButton
    Friend WithEvents ckruta As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents ckmarcador As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraButton1 As Infragistics.Win.Misc.UltraButton
    Friend WithEvents PictureBox1 As Windows.Forms.PictureBox
    Friend WithEvents UltraLabel2 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel4 As Infragistics.Win.Misc.UltraLabel
    Public WithEvents lblplaca As Windows.Forms.Label
    Public WithEvents lblalias As Windows.Forms.Label
    Friend WithEvents Panel1 As Windows.Forms.Panel
    Friend WithEvents PictureBox2 As Windows.Forms.PictureBox
    Friend WithEvents UltraLabel11 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel12 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents UltraLabel6 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents PictureBox4 As Windows.Forms.PictureBox
    Friend WithEvents PictureBox9 As Windows.Forms.PictureBox
    Friend WithEvents UltraLabel5 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents ck5 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents ck4 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents ck1 As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents CheckedListBox1 As Windows.Forms.CheckedListBox
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxhorario As Windows.Forms.ComboBox
    Friend WithEvents lblnumexcesos As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents lblhorasparadas As Infragistics.Win.Misc.UltraLabel
End Class
