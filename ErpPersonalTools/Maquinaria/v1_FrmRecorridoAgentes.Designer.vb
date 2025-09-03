<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class v1_FrmRecorridoAgentes
    Inherits System.Windows.Forms.Form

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
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.GMapControl1 = New GMap.NET.WindowsForms.GMapControl()
        Me.dtfecha = New System.Windows.Forms.DateTimePicker()
        Me.cbxtipomapas = New System.Windows.Forms.ComboBox()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btn_cerrar = New System.Windows.Forms.ToolStripButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lbltitulo = New Infragistics.Win.Misc.UltraLabel()
        Me.GrupoMasOpcionesBusqueda = New Infragistics.Win.Misc.UltraGroupBox()
        Me.UltraLabel13 = New Infragistics.Win.Misc.UltraLabel()
        Me.cbxhorario = New System.Windows.Forms.ComboBox()
        Me.CheckedListBox1 = New System.Windows.Forms.CheckedListBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.UltraLabel1 = New Infragistics.Win.Misc.UltraLabel()
        Me.btn_buscar = New Infragistics.Win.Misc.UltraButton()
        Me.ckruta = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.ckmarcador = New DevComponents.DotNetBar.Controls.CheckBoxX()
        Me.UltraLabel3 = New Infragistics.Win.Misc.UltraLabel()
        Me.ToolStrip1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.GrupoMasOpcionesBusqueda, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrupoMasOpcionesBusqueda.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.GMapControl1.Size = New System.Drawing.Size(1449, 545)
        Me.GMapControl1.TabIndex = 2
        Me.GMapControl1.Zoom = 0R
        '
        'dtfecha
        '
        Me.dtfecha.Location = New System.Drawing.Point(111, 22)
        Me.dtfecha.Name = "dtfecha"
        Me.dtfecha.Size = New System.Drawing.Size(215, 20)
        Me.dtfecha.TabIndex = 7
        '
        'cbxtipomapas
        '
        Me.cbxtipomapas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxtipomapas.FormattingEnabled = True
        Me.cbxtipomapas.Items.AddRange(New Object() {"Google Maps", "Satelital"})
        Me.cbxtipomapas.Location = New System.Drawing.Point(112, 51)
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
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btn_cerrar})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 193)
        Me.ToolStrip1.Margin = New System.Windows.Forms.Padding(2)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System
        Me.ToolStrip1.Size = New System.Drawing.Size(1449, 27)
        Me.ToolStrip1.TabIndex = 21
        Me.ToolStrip1.Text = "ToolStrip1"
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
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel2.Controls.Add(Me.lbltitulo)
        Me.Panel2.Controls.Add(Me.GrupoMasOpcionesBusqueda)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1449, 193)
        Me.Panel2.TabIndex = 22
        '
        'lbltitulo
        '
        Appearance1.BackColor = System.Drawing.Color.Transparent
        Appearance1.FontData.SizeInPoints = 15.0!
        Appearance1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance1.TextVAlignAsString = "Middle"
        Me.lbltitulo.Appearance = Appearance1
        Me.lbltitulo.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitulo.Location = New System.Drawing.Point(13, 3)
        Me.lbltitulo.Name = "lbltitulo"
        Me.lbltitulo.Size = New System.Drawing.Size(712, 43)
        Me.lbltitulo.TabIndex = 160
        Me.lbltitulo.Text = "AGENTE :"
        '
        'GrupoMasOpcionesBusqueda
        '
        Appearance2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance2.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance2.BorderColor = System.Drawing.Color.Black
        Me.GrupoMasOpcionesBusqueda.Appearance = Appearance2
        Appearance3.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance3.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance3.BorderColor = System.Drawing.Color.Black
        Me.GrupoMasOpcionesBusqueda.ContentAreaAppearance = Appearance3
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.UltraLabel13)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.cbxhorario)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.CheckedListBox1)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.PictureBox1)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.UltraLabel1)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.dtfecha)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.btn_buscar)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.ckruta)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.ckmarcador)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.UltraLabel3)
        Me.GrupoMasOpcionesBusqueda.Controls.Add(Me.cbxtipomapas)
        Me.GrupoMasOpcionesBusqueda.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.GrupoMasOpcionesBusqueda.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Appearance8.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance8.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Appearance8.BorderColor = System.Drawing.Color.White
        Appearance8.BorderColor2 = System.Drawing.Color.White
        Appearance8.BorderColor3DBase = System.Drawing.Color.White
        Appearance8.FontData.BoldAsString = "False"
        Appearance8.FontData.Name = "Segoe UI"
        Appearance8.FontData.SizeInPoints = 10.0!
        Appearance8.ForeColor = System.Drawing.Color.White
        Me.GrupoMasOpcionesBusqueda.HeaderAppearance = Appearance8
        Me.GrupoMasOpcionesBusqueda.HeaderPosition = Infragistics.Win.Misc.GroupBoxHeaderPosition.TopOutsideBorder
        Me.GrupoMasOpcionesBusqueda.Location = New System.Drawing.Point(0, 52)
        Me.GrupoMasOpcionesBusqueda.Name = "GrupoMasOpcionesBusqueda"
        Me.GrupoMasOpcionesBusqueda.Size = New System.Drawing.Size(1449, 141)
        Me.GrupoMasOpcionesBusqueda.TabIndex = 22
        Me.GrupoMasOpcionesBusqueda.ViewStyle = Infragistics.Win.Misc.GroupBoxViewStyle.Office2003
        '
        'UltraLabel13
        '
        Appearance4.BackColor = System.Drawing.Color.Transparent
        Appearance4.FontData.SizeInPoints = 9.0!
        Appearance4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance4.TextVAlignAsString = "Middle"
        Me.UltraLabel13.Appearance = Appearance4
        Me.UltraLabel13.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel13.Location = New System.Drawing.Point(14, 77)
        Me.UltraLabel13.Name = "UltraLabel13"
        Me.UltraLabel13.Size = New System.Drawing.Size(96, 20)
        Me.UltraLabel13.TabIndex = 163
        Me.UltraLabel13.Text = "Horario :"
        Me.UltraLabel13.Visible = False
        '
        'cbxhorario
        '
        Me.cbxhorario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxhorario.FormattingEnabled = True
        Me.cbxhorario.Items.AddRange(New Object() {"TODOS", "AM", "PM"})
        Me.cbxhorario.Location = New System.Drawing.Point(112, 77)
        Me.cbxhorario.Margin = New System.Windows.Forms.Padding(2)
        Me.cbxhorario.Name = "cbxhorario"
        Me.cbxhorario.Size = New System.Drawing.Size(214, 22)
        Me.cbxhorario.TabIndex = 162
        Me.cbxhorario.Visible = False
        '
        'CheckedListBox1
        '
        Me.CheckedListBox1.FormattingEnabled = True
        Me.CheckedListBox1.Location = New System.Drawing.Point(1296, 6)
        Me.CheckedListBox1.Name = "CheckedListBox1"
        Me.CheckedListBox1.Size = New System.Drawing.Size(120, 19)
        Me.CheckedListBox1.TabIndex = 161
        Me.CheckedListBox1.Visible = False

        '
        'UltraLabel1
        '
        Appearance5.BackColor = System.Drawing.Color.Transparent
        Appearance5.FontData.SizeInPoints = 9.0!
        Appearance5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance5.TextVAlignAsString = "Middle"
        Me.UltraLabel1.Appearance = Appearance5
        Me.UltraLabel1.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel1.Location = New System.Drawing.Point(51, 22)
        Me.UltraLabel1.Name = "UltraLabel1"
        Me.UltraLabel1.Size = New System.Drawing.Size(48, 20)
        Me.UltraLabel1.TabIndex = 0
        Me.UltraLabel1.Text = "Fecha :"
        '
        'btn_buscar
        '
        Appearance6.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance6.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(192, Byte), Integer))
        Appearance6.BackGradientStyle = Infragistics.Win.GradientStyle.None
        Appearance6.FontData.BoldAsString = "False"
        Appearance6.FontData.Name = "Segoe UI Semibold"
        Appearance6.FontData.SizeInPoints = 11.0!
        Appearance6.ForeColor = System.Drawing.Color.White
        Me.btn_buscar.Appearance = Appearance6
        Me.btn_buscar.ButtonStyle = Infragistics.Win.UIElementButtonStyle.Office2003ToolbarButton
        Me.btn_buscar.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.btn_buscar.Location = New System.Drawing.Point(358, 32)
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
        Me.ckruta.Location = New System.Drawing.Point(112, 107)
        Me.ckruta.Name = "ckruta"
        Me.ckruta.Size = New System.Drawing.Size(79, 23)
        Me.ckruta.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ckruta.TabIndex = 157
        Me.ckruta.Text = "Ver Ruta"
        Me.ckruta.TextColor = System.Drawing.Color.MidnightBlue
        Me.ckruta.Visible = False
        '
        'ckmarcador
        '
        Me.ckmarcador.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.ckmarcador.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.ckmarcador.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Bold)
        Me.ckmarcador.Location = New System.Drawing.Point(264, 107)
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
        Appearance7.BackColor = System.Drawing.Color.Transparent
        Appearance7.FontData.SizeInPoints = 9.0!
        Appearance7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer))
        Appearance7.TextVAlignAsString = "Middle"
        Me.UltraLabel3.Appearance = Appearance7
        Me.UltraLabel3.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UltraLabel3.Location = New System.Drawing.Point(14, 51)
        Me.UltraLabel3.Name = "UltraLabel3"
        Me.UltraLabel3.Size = New System.Drawing.Size(96, 20)
        Me.UltraLabel3.TabIndex = 131
        Me.UltraLabel3.Text = "Tipo de Mapa :"
        '
        'v1_FrmRecorridoAgentes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1449, 765)
        Me.Controls.Add(Me.GMapControl1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.Panel2)
        Me.Name = "v1_FrmRecorridoAgentes"
        Me.Text = "RECORRIDO DE AGENTES"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        CType(Me.GrupoMasOpcionesBusqueda, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrupoMasOpcionesBusqueda.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GMapControl1 As GMap.NET.WindowsForms.GMapControl
    Friend WithEvents cbxtipomapas As Windows.Forms.ComboBox
    Friend WithEvents dtfecha As Windows.Forms.DateTimePicker
    Friend WithEvents ToolStrip1 As Windows.Forms.ToolStrip
    Friend WithEvents btn_cerrar As Windows.Forms.ToolStripButton
    Friend WithEvents Panel2 As Windows.Forms.Panel
    Friend WithEvents GrupoMasOpcionesBusqueda As Infragistics.Win.Misc.UltraGroupBox
    Friend WithEvents UltraLabel1 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents btn_buscar As Infragistics.Win.Misc.UltraButton
    Friend WithEvents ckruta As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents ckmarcador As DevComponents.DotNetBar.Controls.CheckBoxX
    Friend WithEvents UltraLabel3 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents PictureBox1 As Windows.Forms.PictureBox
    Friend WithEvents CheckedListBox1 As Windows.Forms.CheckedListBox
    Friend WithEvents UltraLabel13 As Infragistics.Win.Misc.UltraLabel
    Friend WithEvents cbxhorario As Windows.Forms.ComboBox
    Public WithEvents lbltitulo As Infragistics.Win.Misc.UltraLabel
End Class
