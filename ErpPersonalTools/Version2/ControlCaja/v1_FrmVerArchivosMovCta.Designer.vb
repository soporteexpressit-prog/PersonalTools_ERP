<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class v1_FrmVerArchivosMovCta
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(v1_FrmVerArchivosMovCta))
        Dim Appearance1 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance3 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance4 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance5 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance6 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance7 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance8 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance9 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance10 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance11 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance12 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance13 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance14 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Dim Appearance15 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.cbxtipodocunto_adjunto = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtnombrearchivo = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.btnadjuntar = New System.Windows.Forms.PictureBox()
        Me.txtarchivo = New System.Windows.Forms.TextBox()
        Me.btnagregar_archivo = New System.Windows.Forms.Button()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.dtgarchivos = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.btn_guardar = New System.Windows.Forms.ToolStripButton()
        Me.TsBtn_Cerrar = New System.Windows.Forms.ToolStripButton()
        Me.SuperTooltip1 = New DevComponents.DotNetBar.SuperTooltip()
        Me.TabPage4.SuspendLayout()
        CType(Me.btnadjuntar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgarchivos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.cbxtipodocunto_adjunto)
        Me.TabPage4.Controls.Add(Me.Label5)
        Me.TabPage4.Controls.Add(Me.txtnombrearchivo)
        Me.TabPage4.Controls.Add(Me.Label18)
        Me.TabPage4.Controls.Add(Me.btnadjuntar)
        Me.TabPage4.Controls.Add(Me.txtarchivo)
        Me.TabPage4.Controls.Add(Me.btnagregar_archivo)
        Me.TabPage4.Controls.Add(Me.Label17)
        Me.TabPage4.Controls.Add(Me.Button2)
        Me.TabPage4.Controls.Add(Me.Button3)
        Me.TabPage4.Controls.Add(Me.dtgarchivos)
        Me.TabPage4.Location = New System.Drawing.Point(4, 22)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(604, 600)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Archivos Adjuntos"
        Me.TabPage4.UseVisualStyleBackColor = True
        '
        'cbxtipodocunto_adjunto
        '
        Me.cbxtipodocunto_adjunto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cbxtipodocunto_adjunto.FormattingEnabled = True
        Me.cbxtipodocunto_adjunto.Items.AddRange(New Object() {"DOCUMENTO DE SERVICIO", "COTIZACIÓN", "ENTREGABLES"})
        Me.cbxtipodocunto_adjunto.Location = New System.Drawing.Point(71, 19)
        Me.cbxtipodocunto_adjunto.Name = "cbxtipodocunto_adjunto"
        Me.cbxtipodocunto_adjunto.Size = New System.Drawing.Size(193, 21)
        Me.cbxtipodocunto_adjunto.TabIndex = 290
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label5.Location = New System.Drawing.Point(7, 19)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(43, 16)
        Me.Label5.TabIndex = 289
        Me.Label5.Text = "Tipo :"
        '
        'txtnombrearchivo
        '
        Me.txtnombrearchivo.Location = New System.Drawing.Point(71, 47)
        Me.txtnombrearchivo.MaxLength = 100
        Me.txtnombrearchivo.Name = "txtnombrearchivo"
        Me.txtnombrearchivo.Size = New System.Drawing.Size(347, 20)
        Me.txtnombrearchivo.TabIndex = 288
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label18.Location = New System.Drawing.Point(7, 47)
        Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(65, 16)
        Me.Label18.TabIndex = 287
        Me.Label18.Text = "Nombre :"
        '
        'btnadjuntar
        '
        Me.btnadjuntar.BackColor = System.Drawing.Color.Transparent
        Me.btnadjuntar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnadjuntar.Image = CType(resources.GetObject("btnadjuntar.Image"), System.Drawing.Image)
        Me.btnadjuntar.Location = New System.Drawing.Point(422, 71)
        Me.btnadjuntar.Name = "btnadjuntar"
        Me.btnadjuntar.Size = New System.Drawing.Size(24, 23)
        Me.btnadjuntar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.btnadjuntar.TabIndex = 286
        Me.btnadjuntar.TabStop = False
        '
        'txtarchivo
        '
        Me.txtarchivo.Enabled = False
        Me.txtarchivo.Location = New System.Drawing.Point(71, 73)
        Me.txtarchivo.Name = "txtarchivo"
        Me.txtarchivo.Size = New System.Drawing.Size(347, 20)
        Me.txtarchivo.TabIndex = 285
        '
        'btnagregar_archivo
        '
        Me.btnagregar_archivo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnagregar_archivo.Font = New System.Drawing.Font("Arial Narrow", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnagregar_archivo.ForeColor = System.Drawing.Color.MidnightBlue
        Me.btnagregar_archivo.Location = New System.Drawing.Point(517, 69)
        Me.btnagregar_archivo.Name = "btnagregar_archivo"
        Me.btnagregar_archivo.Size = New System.Drawing.Size(75, 27)
        Me.btnagregar_archivo.TabIndex = 283
        Me.btnagregar_archivo.Text = "Agregar"
        Me.btnagregar_archivo.UseVisualStyleBackColor = True
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.Label17.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.MidnightBlue
        Me.Label17.Location = New System.Drawing.Point(9, 73)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(63, 16)
        Me.Label17.TabIndex = 284
        Me.Label17.Text = "Archivo :"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(391, 567)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(111, 23)
        Me.Button2.TabIndex = 281
        Me.Button2.Text = "Eliminar Selección"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(508, 567)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(84, 23)
        Me.Button3.TabIndex = 282
        Me.Button3.Text = "Eliminar Todos"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'dtgarchivos
        '
        Appearance1.BackColor = System.Drawing.Color.White
        Appearance1.BorderColor = System.Drawing.SystemColors.InactiveCaption
        Appearance1.FontData.Name = "Verdana"
        Me.dtgarchivos.DisplayLayout.Appearance = Appearance1
        Me.dtgarchivos.DisplayLayout.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.dtgarchivos.DisplayLayout.CaptionVisible = Infragistics.Win.DefaultableBoolean.[False]
        Appearance2.BackColor = System.Drawing.SystemColors.ActiveBorder
        Appearance2.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance2.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance2.BorderColor = System.Drawing.SystemColors.Window
        Me.dtgarchivos.DisplayLayout.GroupByBox.Appearance = Appearance2
        Appearance3.ForeColor = System.Drawing.SystemColors.GrayText
        Me.dtgarchivos.DisplayLayout.GroupByBox.BandLabelAppearance = Appearance3
        Me.dtgarchivos.DisplayLayout.GroupByBox.BorderStyle = Infragistics.Win.UIElementBorderStyle.Solid
        Me.dtgarchivos.DisplayLayout.GroupByBox.Hidden = True
        Appearance4.BackColor = System.Drawing.SystemColors.ControlLightLight
        Appearance4.BackColor2 = System.Drawing.SystemColors.Control
        Appearance4.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance4.ForeColor = System.Drawing.SystemColors.GrayText
        Me.dtgarchivos.DisplayLayout.GroupByBox.PromptAppearance = Appearance4
        Me.dtgarchivos.DisplayLayout.MaxColScrollRegions = 1
        Me.dtgarchivos.DisplayLayout.MaxRowScrollRegions = 1
        Appearance5.BackColor = System.Drawing.Color.White
        Appearance5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.dtgarchivos.DisplayLayout.Override.ActiveCellAppearance = Appearance5
        Appearance6.BackColor = System.Drawing.Color.Navy
        Appearance6.ForeColor = System.Drawing.Color.White
        Me.dtgarchivos.DisplayLayout.Override.ActiveRowAppearance = Appearance6
        Me.dtgarchivos.DisplayLayout.Override.BorderStyleCell = Infragistics.Win.UIElementBorderStyle.Dotted
        Me.dtgarchivos.DisplayLayout.Override.BorderStyleRow = Infragistics.Win.UIElementBorderStyle.Dotted
        Appearance7.BackColor = System.Drawing.SystemColors.Window
        Me.dtgarchivos.DisplayLayout.Override.CardAreaAppearance = Appearance7
        Appearance8.BorderColor = System.Drawing.Color.Silver
        Appearance8.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
        Me.dtgarchivos.DisplayLayout.Override.CellAppearance = Appearance8
        Me.dtgarchivos.DisplayLayout.Override.CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.EditAndSelectText
        Me.dtgarchivos.DisplayLayout.Override.CellPadding = 0
        Appearance9.BackColor = System.Drawing.SystemColors.Control
        Appearance9.BackColor2 = System.Drawing.SystemColors.ControlDark
        Appearance9.BackGradientAlignment = Infragistics.Win.GradientAlignment.Element
        Appearance9.BackGradientStyle = Infragistics.Win.GradientStyle.Horizontal
        Appearance9.BorderColor = System.Drawing.SystemColors.Window
        Me.dtgarchivos.DisplayLayout.Override.GroupByRowAppearance = Appearance9
        Appearance10.BackColor = System.Drawing.Color.AliceBlue
        Appearance10.BackColor2 = System.Drawing.Color.Silver
        Appearance10.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
        Appearance10.ForeColor = System.Drawing.Color.Black
        Appearance10.TextHAlignAsString = "Left"
        Me.dtgarchivos.DisplayLayout.Override.HeaderAppearance = Appearance10
        Me.dtgarchivos.DisplayLayout.Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortMulti
        Me.dtgarchivos.DisplayLayout.Override.HeaderStyle = Infragistics.Win.HeaderStyle.WindowsXPCommand
        Appearance11.BackColor = System.Drawing.SystemColors.Window
        Appearance11.BorderColor = System.Drawing.Color.Silver
        Me.dtgarchivos.DisplayLayout.Override.RowAppearance = Appearance11
        Appearance12.BackColor = System.Drawing.Color.White
        Me.dtgarchivos.DisplayLayout.Override.RowPreviewAppearance = Appearance12
        Appearance13.BackColor = System.Drawing.Color.White
        Me.dtgarchivos.DisplayLayout.Override.RowSelectorAppearance = Appearance13
        Appearance14.BackColor = System.Drawing.Color.Navy
        Me.dtgarchivos.DisplayLayout.Override.RowSelectorHeaderAppearance = Appearance14
        Me.dtgarchivos.DisplayLayout.Override.RowSelectors = Infragistics.Win.DefaultableBoolean.[False]
        Me.dtgarchivos.DisplayLayout.Override.SummaryDisplayArea = Infragistics.Win.UltraWinGrid.SummaryDisplayAreas.BottomFixed
        Appearance15.BackColor = System.Drawing.SystemColors.ControlLight
        Me.dtgarchivos.DisplayLayout.Override.TemplateAddRowAppearance = Appearance15
        Me.dtgarchivos.DisplayLayout.ScrollBounds = Infragistics.Win.UltraWinGrid.ScrollBounds.ScrollToFill
        Me.dtgarchivos.DisplayLayout.ScrollStyle = Infragistics.Win.UltraWinGrid.ScrollStyle.Immediate
        Me.dtgarchivos.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
        Me.dtgarchivos.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtgarchivos.Location = New System.Drawing.Point(10, 110)
        Me.dtgarchivos.Name = "dtgarchivos"
        Me.dtgarchivos.Size = New System.Drawing.Size(588, 451)
        Me.dtgarchivos.TabIndex = 280
        Me.dtgarchivos.Text = "UltraGrid1"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Right
        Me.TabControl1.Location = New System.Drawing.Point(1, 27)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(612, 626)
        Me.TabControl1.TabIndex = 357
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.Khaki
        Me.ToolStrip1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold)
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btn_guardar, Me.TsBtn_Cerrar})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Margin = New System.Windows.Forms.Padding(2)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.ToolStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional
        Me.ToolStrip1.Size = New System.Drawing.Size(613, 27)
        Me.ToolStrip1.TabIndex = 341
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'btn_guardar
        '
        Me.btn_guardar.ForeColor = System.Drawing.Color.Black
        Me.btn_guardar.Image = CType(resources.GetObject("btn_guardar.Image"), System.Drawing.Image)
        Me.btn_guardar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btn_guardar.Name = "btn_guardar"
        Me.btn_guardar.Size = New System.Drawing.Size(93, 24)
        Me.btn_guardar.Text = "GUARDAR"
        Me.btn_guardar.ToolTipText = "Guardar"
        '
        'TsBtn_Cerrar
        '
        Me.TsBtn_Cerrar.BackColor = System.Drawing.Color.Transparent
        Me.TsBtn_Cerrar.ForeColor = System.Drawing.Color.Black
        Me.TsBtn_Cerrar.Image = CType(resources.GetObject("TsBtn_Cerrar.Image"), System.Drawing.Image)
        Me.TsBtn_Cerrar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.TsBtn_Cerrar.Name = "TsBtn_Cerrar"
        Me.TsBtn_Cerrar.Size = New System.Drawing.Size(84, 24)
        Me.TsBtn_Cerrar.Text = " CERRAR"
        Me.TsBtn_Cerrar.ToolTipText = "Cerrar"
        '
        'SuperTooltip1
        '
        Me.SuperTooltip1.DefaultTooltipSettings = New DevComponents.DotNetBar.SuperTooltipInfo("", "", "", Nothing, Nothing, DevComponents.DotNetBar.eTooltipColor.Gray)
        Me.SuperTooltip1.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F"
        '
        'v1_FrmVerArchivosMovCta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(613, 653)
        Me.ControlBox = False
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.ToolStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximumSize = New System.Drawing.Size(629, 692)
        Me.Name = "v1_FrmVerArchivosMovCta"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "VER ARCHIVOS"
        Me.TabPage4.ResumeLayout(False)
        Me.TabPage4.PerformLayout()
        CType(Me.btnadjuntar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgarchivos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TabPage4 As Windows.Forms.TabPage
    Friend WithEvents cbxtipodocunto_adjunto As Windows.Forms.ComboBox
    Friend WithEvents Label5 As Windows.Forms.Label
    Friend WithEvents txtnombrearchivo As Windows.Forms.TextBox
    Friend WithEvents Label18 As Windows.Forms.Label
    Friend WithEvents btnadjuntar As Windows.Forms.PictureBox
    Friend WithEvents txtarchivo As Windows.Forms.TextBox
    Friend WithEvents btnagregar_archivo As Windows.Forms.Button
    Friend WithEvents Label17 As Windows.Forms.Label
    Friend WithEvents Button2 As Windows.Forms.Button
    Friend WithEvents Button3 As Windows.Forms.Button
    Friend WithEvents dtgarchivos As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents TabControl1 As Windows.Forms.TabControl
    Friend WithEvents ToolStrip1 As Windows.Forms.ToolStrip
    Friend WithEvents TsBtn_Cerrar As Windows.Forms.ToolStripButton
    Friend WithEvents SuperTooltip1 As DevComponents.DotNetBar.SuperTooltip
    Friend WithEvents btn_guardar As Windows.Forms.ToolStripButton
End Class
