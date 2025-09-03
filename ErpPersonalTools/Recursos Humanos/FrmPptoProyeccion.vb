Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmPptoProyeccion
    Public codigo As Integer = 0

    Private Sub FrmSSGG_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub

    Sub ConsultarDatos(codigo As Integer)
        Dim cn As New CnValvulas
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarControlSg_por_codigo(codigo).Copy
        tb.TableName = "tmp"
        'txtcodigo.Text = codigo
        'txtfundo.Text = tb.Rows(0)("fundo").ToString()
        'txtmodulo.Text = tb.Rows(0)("modulo").ToString()
        'txtturno.Text = tb.Rows(0)("turno").ToString()
        If (tb.Rows(0)("tipo") = "LOTE") Then
            VP_Idvalvula = 0
            VP_IdLote = tb.Rows(0)("CodLote").ToString()
            'txtvalvula.Text = "N° Lote : " + tb.Rows(0)("lote").ToString()
            rbtLote.Checked = True
        Else
            VP_IdLote = 0
            VP_Idvalvula = tb.Rows(0)("CodValv").ToString()
            'txtvalvula.Text = "N° Válvula : " + tb.Rows(0)("num_valvula").ToString() + "  --   Ha : " + tb.Rows(0)("ha").ToString()
        End If
        _dni_rp = tb.Rows(0)("Dni").ToString()
        dtfecha1.Value = tb.Rows(0)("Fecha").ToString()
    End Sub
    Private array_labores As String
    Private array_fechas As String


    Sub Guardar()
        Dim la As New CnValvulas
        Dim obj As New CoControlLabores
        obj.Cod = codigo
        obj.Operacion = IIf(codigo = 0, 0, 1)

        If (rbtfundo.Checked) Then
            obj.Tipo = "FUNDO"
            obj.Codfundo = dtglistado_fundos.ActiveRow.Cells(0).Value
            obj.Codmodulo = 0
            obj.Codturno = 0
            obj.Codval = 0
        ElseIf (rbtmodulo.Checked) Then
            obj.Tipo = "MODULO"
            obj.Codfundo = dtglistado_fundos.ActiveRow.Cells(0).Value
            obj.Codmodulo = dtglistado_modulos.ActiveRow.Cells(0).Value
            obj.Codturno = 0
            obj.Codval = 0
        ElseIf (rbtturno.Checked) Then
            obj.Tipo = "TURNO"
            obj.Codfundo = dtglistado_fundos.ActiveRow.Cells(0).Value
            obj.Codmodulo = dtglistado_modulos.ActiveRow.Cells(0).Value
            obj.Codturno = dtglistado_turnos.ActiveRow.Cells(0).Value
            obj.Codval = 0
        ElseIf (rbtLote.Checked) Then
            obj.Tipo = "LOTE Y VALVULA"
            obj.Codfundo = 0
            obj.Codmodulo = 0
            obj.Codturno = 0
            obj.Codval = 1
        End If
        obj.Descripcion = ""
        obj.Fecha = dtfecha1.Value.Date.ToShortDateString
        creacion_de_arrary_labores()
        obj.Array = array_labores
        Dim MensajeBgWk As String = ""

        MensajeBgWk = la.Cn_ControlProgramacionLabores_Mejorado(obj, IIf(rbt_directos.Checked, "P", "Y"), cbxcultivo.Value, IIf(rbtmotupe.Checked, "MOTUPE", "OLMOS"))
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            If (codigo <> 0) Then
                Close()
            Else
                If MsgBox("¿Desea Continuar Registrando ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    VP_Idvalvula = 0
                    VP_IdLote = 0
                Else
                    VP_Idvalvula = 0
                    VP_IdLote = 0
                    Close()
                End If
            End If
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Private _dni_rp As String = ""


    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            'dtgtipolabores.Refresh()
            If (dtgtipolabores.Rows.Count > 0) Then
                dtgtipolabores.Rows(0).Selected = True
            Else
                msj_advert("No ha ingresado ninguna Labor")
                Exit Sub
            End If
            If (rbtLote.Checked And dtg_tmp.Rows.Count = 0) Then
                msj_advert("No ha elegido ninguna Valvula")
                Exit Sub
            End If
            If (rbtturno.Checked And dtglistado_turnos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Turno")
                Exit Sub
            End If
            If (rbtmodulo.Checked And dtglistado_modulos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Modulo")
                Exit Sub
            End If
            If (rbtfundo.Checked And dtglistado_fundos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Fundo")
                Exit Sub
            End If
            If (dtglistado_fechas.Rows.Count = 0) Then
                msj_advert("No ha generado el Cronograma de Fechas")
                btngenerar_fechas.Focus()
                Exit Sub
            End If
            Guardar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub restaurar_colores()
        grupo_fundo.BackColor = Color.Transparent
        grupo_modulo.BackColor = Color.Transparent
        grupo_turno.BackColor = Color.Transparent
        grupo_lote.BackColor = Color.Transparent
    End Sub
    Private Sub txthoras_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs)
        basicas.ValidarNumeros(e)
    End Sub
    Sub cambio()
        restaurar_colores()

        If (rbtfundo.Checked) Then
            grupo_fundo.BackColor = Color.Blue
            grupo_modulo.Enabled = False
            grupo_lote.Enabled = False
            grupo_turno.Enabled = False
            btnagregar_valvula.Visible = False
            panel_valvulas.Visible = False

        ElseIf (rbtmodulo.Checked) Then
            grupo_modulo.BackColor = Color.Blue
            grupo_modulo.Enabled = True
            panel_valvulas.Visible = False
            grupo_lote.Enabled = False
            grupo_turno.Enabled = False
            btnagregar_valvula.Visible = False

        ElseIf (rbtturno.Checked) Then
            grupo_turno.BackColor = Color.Blue
            grupo_turno.Enabled = True
            grupo_lote.Enabled = False
            btnagregar_valvula.Visible = False
            panel_valvulas.Visible = False

        ElseIf (rbtLote.Checked) Then
            grupo_modulo.Enabled = True
            grupo_lote.Enabled = True
            grupo_turno.Enabled = True
            grupo_lote.BackColor = Color.Blue
            grupo_lote.Enabled = True
            btnagregar_valvula.Visible = True
            panel_valvulas.Visible = True

        End If
        VP_Idvalvula = 0
        VP_IdLote = 0
        TablaTmp()
        TablaTmp_Fechas()
    End Sub
    Private Sub rbtLote_CheckedChanged(sender As Object, e As EventArgs) Handles rbtLote.CheckedChanged
        cambio()
    End Sub

    Private Sub rbtValvula_CheckedChanged(sender As Object, e As EventArgs)
        cambio()
    End Sub
    Sub listar_cultivos()
        'Listamos los cultivos'
        Dim obj As New CoValulas
        With cbxcultivo
            .DataSource = cn_valvulas.Cn_ConsultarCultivos()
            .DisplayMember = "Descripcion"
            .ValueMember = "CodCult"
            .Value = 1
        End With
    End Sub

    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Al iniciar el formulario cargamos todos los elementos
        dtfecha1.Value = Now.Date
        cambio()
        listar_cultivos()

        If (codigo <> 0) Then
            ConsultarDatos(codigo)
        End If
        Consultar_Fundos()
    End Sub


    Dim cn_fundo As New CnFundos
    Dim cn_modulo As New CnModulo
    Dim cn_turno As New CnTurnos
    Dim cn_lotes As New CnLotes
    Dim cn_valvulas As New CnValvulas

    Sub Consultar_Fundos()
        Dim obj As New CoFundos
        obj.Descripcion = ""
        obj.Descripcion = IIf(rbtmotupe.Checked, "MOTUPE", "OLMOS")
        dtglistado_fundos.DataSource = cn_fundo.Cn_Consultar(obj)
        'If (dtglistado_fundos.Rows.Count = 0) Then
        '    btneditar_turno.Enabled = False
        '    btneliminar_turno.Enabled = False
        '    btneditar_valvula.Enabled = False
        '    btneliminar_valvula.Enabled = False
        '    btneditar_lotes.Enabled = False
        '    btneliminar_lotes.Enabled = False
        '    btneditar_modulo.Enabled = False
        '    btneliminar_modulo.Enabled = False
        '    btnuevo_modulo.Enabled = False
        'Else
        '    'btnuevo_modulo.Enabled = True
        '    'btneditar_modulo.Enabled = True
        '    'btneliminar_modulo.Enabled = True
        '    'btneditar_turno.Enabled = True
        '    'btneliminar_turno.Enabled = True
        '    'btneditar_valvula.Enabled = True
        '    'btneliminar_valvula.Enabled = True
        '    'btneditar_lotes.Enabled = True
        '    'btneliminar_lotes.Enabled = True
        'End If
    End Sub
    Sub Consultar_Modulos(ByVal idfundo As Integer)
        Dim obj As New CoModulo
        obj.Descripcion = ""
        obj.Codfundo = idfundo
        dtglistado_modulos.DataSource = cn_modulo.Cn_Consultar(obj)
        If (dtglistado_modulos.Rows.Count = 0) Then
            dtglistado_lotes.DataSource = Nothing
            dtglistado_turnos.DataSource = Nothing

            'btneditar_turno.Enabled = False
            'btneliminar_turno.Enabled = False
            'btneditar_valvula.Enabled = False
            'btneliminar_valvula.Enabled = False
            'btneditar_lotes.Enabled = False
            'btneliminar_lotes.Enabled = False
            'btneditar_modulo.Enabled = False
            'btneliminar_modulo.Enabled = False
            'btnnuevo_turno.Enabled = False
            'btnnuevo_lote.Enabled = False
            'btnnuevo_fundo.Enabled = False
            'btneliminar_valvula.Enabled = False
            'btnnuevo_valvula.Enabled = False
        Else
            'btnnuevo_turno.Enabled = True

            'btneditar_modulo.Enabled = True
            'btneliminar_modulo.Enabled = True
            'btneditar_turno.Enabled = True
            'btneliminar_turno.Enabled = True
            'btneditar_valvula.Enabled = True
            'btneliminar_valvula.Enabled = True
            'btneditar_lotes.Enabled = True
            'btneliminar_lotes.Enabled = True

        End If
    End Sub
    Sub Consultar_Turnos(ByVal idmodulo As Integer)
        Dim obj As New CoTurno
        obj.Descripcion = ""
        obj.Codmodulo = idmodulo
        dtglistado_turnos.DataSource = cn_turno.Cn_Consultar(obj)
        If (dtglistado_turnos.Rows.Count = 0) Then
            dtglistado_lotes.DataSource = Nothing

            'btneditar_turno.Enabled = False
            'btneliminar_turno.Enabled = False

            'btneditar_valvula.Enabled = False
            'btneliminar_valvula.Enabled = False
            'btneditar_lotes.Enabled = False
            'btneliminar_lotes.Enabled = False
            'btnnuevo_lote.Enabled = False
            'btnnuevo_valvula.Enabled = False
        Else
            'btneditar_turno.Enabled = True
            'btneliminar_turno.Enabled = True
            'btnnuevo_lote.Enabled = True
            'btneditar_valvula.Enabled = True
            'btneliminar_valvula.Enabled = True
            'btneditar_lotes.Enabled = True
            'btneliminar_lotes.Enabled = True
        End If

    End Sub
    Sub Consultar_Lotes(ByVal idturno As Integer)
        Dim obj As New CoLotes
        obj.Descripcion = ""
        obj.Codturno = idturno
        dtglistado_lotes.DataSource = cn_lotes.Cn_Consultar_Lote_y_Valvula(obj)
        basicas.Formato_Tablas_Grid_TablasMaestrasSSGG(dtglistado_lotes)
        If (dtglistado_lotes.Rows.Count = 0) Then
            'btneditar_valvula.Enabled = False
            'btneliminar_valvula.Enabled = False
            'btneditar_lotes.Enabled = False
            'btneliminar_lotes.Enabled = False
            'btnnuevo_valvula.Enabled = False
        Else
            'btnnuevo_valvula.Enabled = True
            'btneditar_valvula.Enabled = True
            'btneliminar_valvula.Enabled = True
            'btneditar_lotes.Enabled = True
            'btneliminar_lotes.Enabled = True
        End If
        dtglistado_lotes.DisplayLayout.Bands(0).Groups.Clear()
        Dim band As UltraGridBand = dtglistado_lotes.DisplayLayout.Bands(0)
        band.RowLayoutStyle = RowLayoutStyle.GroupLayout
        Dim group1 As UltraGridGroup = band.Groups.Add("Lote", "")
        band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1

        Dim group As UltraGridGroup = band.Groups.Add("Valula", "Valvula")
        band.Columns(9).RowLayoutColumnInfo.ParentGroup = group
        band.Columns(10).RowLayoutColumnInfo.ParentGroup = group

    End Sub

    Private Sub dtglistado_fundos_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dtglistado_fundos.InitializeLayout
        'Le damos formato a la grilla de fundos
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                    .Columns(0).Width = 50
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).Hidden = True
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Width = 180
                    .Columns(1).Header.Caption = "Fundo"
                    .Columns(2).Hidden = True
                End With
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtglistado_modulos_InitializeLayout(ByVal sender As System.Object, ByVal e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dtglistado_modulos.InitializeLayout
        'Le damos formato a la grilla de modulos
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                    .Columns(0).Width = 50
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(0).Hidden = True
                    .Columns(1).Width = 70
                    .Columns(1).Header.Caption = "Módulo"
                    .Columns(2).Width = 70
                    .Columns(2).Header.Caption = "N° Dream"
                    .Columns(3).Hidden = True
                    .Columns(4).Hidden = True
                End With
            End With
            'basicas.Totales_Formato(dtglistado_modulos, e, 2)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FrmMaestrosSG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Consultar_Fundos()
    End Sub

    Private Sub dtglistado_fundos_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtglistado_fundos.AfterRowActivate
        Try
            If dtglistado_fundos.Rows.Count > 0 Then
                Consultar_Modulos(dtglistado_fundos.ActiveRow.Cells(0).Value.ToString)
                txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_modulos_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtglistado_modulos.AfterRowActivate
        'Try
        '    If dtglistado_modulos.Rows.Count > 0 Then
        '        Consultar_Turnos(dtglistado_modulos.ActiveRow.Cells(0).Value.ToString)
        '    End If
        'Catch ex As Exception
        '    basicas.controlException(Name, ex)
        'End Try
    End Sub
    Private Sub dtglistado_turnos_AfterRowActivate(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dtglistado_turnos.AfterRowActivate
        'Try
        '    If dtglistado_turnos.Rows.Count > 0 Then
        '        Consultar_Lotes(dtglistado_turnos.ActiveRow.Cells(0).Value.ToString)
        '    End If
        'Catch ex As Exception
        '    basicas.controlException(Name, ex)
        'End Try
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub dtglistado_turnos_InitializeLayout(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dtglistado_turnos.InitializeLayout
        'Le damos formato a la grilla de turnos
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                    .Columns(0).Width = 50
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(0).Hidden = True
                    .Columns(1).Width = 70
                    .Columns(1).Header.Caption = "Turno"
                    .Columns(2).Width = 70
                    .Columns(2).Header.Caption = "Número"
                    .Columns(3).Hidden = True
                    .Columns(4).Hidden = True
                    .Columns(5).Hidden = True
                End With
            End With
            'basicas.Totales_Formato(dtglistado_turnos, e, 2)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_lotes_InitializeLayout(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dtglistado_lotes.InitializeLayout
        'Le damos formato a la grilla de lotes
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                    .Columns(0).Width = 50
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(0).Hidden = True
                    .Columns(1).Width = 70
                    .Columns(1).Header.Caption = "Lote"
                    .Columns(2).Hidden = True
                    .Columns(3).Hidden = True
                    .Columns(4).Hidden = True
                    .Columns(5).Hidden = True
                    .Columns(6).Hidden = True
                    .Columns(7).Hidden = True
                    .Columns(8).Hidden = True
                    .Columns(9).Header.Caption = "Valvula"
                End With
            End With

            Me.dtglistado_lotes.DisplayLayout.Bands(0).Columns(1).MergedCellStyle = MergedCellStyle.Always
            Me.dtglistado_lotes.DisplayLayout.Bands(0).Columns(1).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
            Me.dtglistado_lotes.DisplayLayout.Override.MergedCellAppearance.BackColor = Color.LightYellow
            'basicas.Totales_Formato(dtglistado_lotes, e, 1)

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_valvulas_InitializeLayout(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs)
        'Le damos formato a la grilla de las valvulas
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                    .Columns(0).Width = 50
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(0).Hidden = True
                    .Columns(1).Width = 70
                    .Columns(1).Header.Caption = "N° Válvula"
                    .Columns(2).Width = 70
                    .Columns(2).Header.Caption = "Ha"
                    .Columns(3).Hidden = True 'Codigo de Lote
                    .Columns(4).Hidden = False
                    .Columns(5).Hidden = True
                    .Columns(6).Hidden = True
                    .Columns(7).Hidden = True
                    .Columns(8).Hidden = True
                    .Columns(9).Hidden = True
                    .Columns(10).Hidden = True
                    .Columns(4).Header.VisiblePosition = 0
                End With
            End With
            'basicas.Totales_Formato(dtglistado_valvulas, e, 2)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub rbtfundo_CheckedChanged(sender As Object, e As EventArgs) Handles rbtfundo.CheckedChanged
        cambio()
    End Sub

    Private Sub rbtmodulo_CheckedChanged(sender As Object, e As EventArgs) Handles rbtmodulo.CheckedChanged
        cambio()
    End Sub

    Private Sub rbtturno_CheckedChanged(sender As Object, e As EventArgs) Handles rbtturno.CheckedChanged
        cambio()
    End Sub
    Public Dttmp As New DataTable("Temp")
    Public Dttmp2 As New DataTable("Temp2")
    Public Dttmp_fechas As New DataTable("Temp_fechas")
    Public Dttmp_labores As New DataTable("Temp_labores")
    Sub TablaTmp()
        ' Creamos nuestra tabla temporal
        Dttmp = New DataTable("Temp")
        Dttmp.Columns.Add("codfundo", GetType(Integer))
        Dttmp.Columns.Add("codmodulo", GetType(Integer))
        Dttmp.Columns.Add("codturno", GetType(Integer))
        Dttmp.Columns.Add("codlote", GetType(Integer))
        Dttmp.Columns.Add("lote", GetType(String))
        Dttmp.Columns.Add("codvalvula", GetType(Integer))
        Dttmp.Columns.Add("numvalvula", GetType(String))
        Dttmp.Columns.Add("ha", GetType(Decimal))
        dtg_tmp.DataSource = Dttmp

    End Sub
    Sub TablaTmp_Fechas()
        ' Create Columns
        Dttmp_fechas = New DataTable("Temp_fechas")
        Dttmp_fechas.Columns.Add("fecha", GetType(String))
        Dttmp_fechas.Columns.Add("Día", GetType(String))
        dtglistado_fechas.DataSource = Dttmp_fechas

    End Sub
    'Sub TablaTmpLabores()
    '    ' Create Columns
    '    Dttmp_labores = New DataTable("Temp_labores")
    '    Dttmp_labores.Columns.Add("codtipolabor", GetType(Integer))
    '    Dttmp_labores.Columns.Add("fecha", GetType(Date))
    '    Dttmp_labores.Columns.Add("cantidad", GetType(Integer))
    '    dtglista_labores.DataSource = Dttmp_labores
    'End Sub
    Sub creacion_de_arrary_labores()
        array_labores = ""
        Dim v As Integer = 0
        For ii = 0 To dtgtipolabores.Rows.Count - 1
            Dim indice = 1
            For i = 0 To dtglistado_fechas.Rows.Count - 1
                Dim indice2 = 0
                indice2 = indice + 4
                If (dtgtipolabores.Rows(ii).Cells(indice2).Value.ToString <> "0") Then
                    array_labores = array_labores + dtgtipolabores.Rows(ii).Cells("codact").Value.ToString + "+" + dtgtipolabores.Rows(ii).Cells("codlab").Value.ToString + "+" + dtgtipolabores.Rows(ii).Cells(indice2).Value.ToString + "+" + dtglistado_fechas.Rows(i).Cells(0).Value.ToString + "*"
                    v = v + 1
                End If
                indice = indice + 1
            Next
        Next
        If (v = 1) Then
            array_labores = array_labores + ","
        End If
        array_labores = array_labores.Substring(0, array_labores.Length - 1)
    End Sub


    'Sub AgregarLabor(codactividad As String, codtipolabor As String, actividad As String, tipolabor As String, cantidad As Integer, descripcion As String)
    '    'Llenamos nuestra tabla temporal
    '    Dim v As Boolean = False
    '    For i = 0 To dtglista_labores.Rows.Count - 1
    '        If (codtipolabor = dtglista_labores.Rows(i).Cells("codtipolabor").Value.ToString) Then
    '            v = True
    '        End If
    '    Next

    '    If (v = True) Then
    '        msj_advert("Labor ya fue ingresada")
    '        Exit Sub
    '    End If
    '    Dim dr As DataRow = Dttmp_labores.NewRow
    '    dr(0) = codactividad
    '    dr(1) = codtipolabor
    '    dr(2) = actividad
    '    dr(3) = tipolabor
    '    dr(4) = cantidad
    '    Dttmp_labores.Rows.Add(dr)
    '    Dttmp_labores.AcceptChanges()
    '    dtglista_labores.DataSource = Dttmp_labores
    'End Sub

    Sub Agregar()
        'Llenamos nuestra tabla temporal de lotes
        Dim dr As DataRow = Dttmp.NewRow
        dr(0) = dtglistado_lotes.ActiveRow.Cells(6).Value.ToString
        dr(1) = dtglistado_lotes.ActiveRow.Cells(4).Value.ToString
        dr(2) = dtglistado_lotes.ActiveRow.Cells(2).Value.ToString
        dr(3) = dtglistado_lotes.ActiveRow.Cells(0).Value.ToString
        dr(4) = dtglistado_lotes.ActiveRow.Cells(1).Value.ToString
        dr(5) = dtglistado_lotes.ActiveRow.Cells(8).Value.ToString
        dr(6) = dtglistado_lotes.ActiveRow.Cells(9).Value.ToString
        dr(7) = dtglistado_lotes.ActiveRow.Cells(10).Value.ToString
        Dttmp.Rows.Add(dr)
        Dttmp.AcceptChanges()
        dtg_tmp.DataSource = Dttmp
    End Sub


    Private Sub btnagregar_valvula_Click(sender As Object, e As EventArgs) Handles btnagregar_valvula.Click
        'Validamos si la valvula ya esta registrada si no se guarda los datos
        Try
            Dim v As Boolean = False

            If (Dttmp.Rows.Count > 0) Then
                For Each row As DataRow In Dttmp.Rows
                    Dim valor As Integer = CInt(row("codvalvula"))
                    If (valor = dtglistado_lotes.ActiveRow.Cells(8).Value.ToString) Then
                        v = True
                    End If
                Next
                If (v = True) Then
                    msj_advert("Valvula ya fue esta Agregada")
                Else
                    Agregar()
                End If
            Else
                Agregar()
            End If
            Calcular()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Calcular()
        'Calculamos el total de hectareas que tiene nuestra grilla
        Try
            Dim t As Decimal = 0
            If (dtg_tmp.Rows.Count > 0) Then
                For i = 0 To dtg_tmp.Rows.Count - 1
                    t = t + dtg_tmp.Rows(i).Cells("ha").Value.ToString
                Next
                txttotalha.Text = t.ToString
            Else
                txttotalha.Text = "0.00"
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtg_tmp_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_tmp.InitializeLayout
        'Le damos el formato a nuestra tabla temporal
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = Infragistics.Win.UltraWinGrid.AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = Infragistics.Win.UltraWinGrid.CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).Hidden = True
                    .Columns(1).Hidden = True
                    .Columns(2).Hidden = True
                    .Columns(3).Hidden = True
                    .Columns(5).Hidden = True
                    .Columns(4).Header.Caption = "N° Lote"
                    .Columns(5).Header.Caption = "N° Valvula"
                    .Columns(6).Header.Caption = "Ha"
                End With
            End With
            'basicas.Totales_Formato(dtglistado_valvulas, e, 2)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        'Seleccionamos un registro y lo Eliminamos
        Try
            If (dtg_tmp.Rows.Count > 0) Then
                Dttmp.Rows.RemoveAt(dtg_tmp.ActiveRow.Index)
                dtg_tmp.DataSource = Dttmp
                Calcular()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub cbxcultivo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxcultivo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Cóigo"
                .Columns(1).Header.Caption = "Descripción"
                .Columns(1).Width = 150
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btneliminar_fecha.Click
        Try
            If (Dttmp_fechas.Rows.Count > 0) Then
                Dttmp_fechas.Rows.RemoveAt(dtglistado_fechas.ActiveRow.Index)
                dtglistado_fechas.DataSource = Dttmp_fechas
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub ConsultarTiposLaboresPivot()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            'GrupoMasOpcionesBusqueda.Enabled = False
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim cn_tl As New CnTiposLabores
            Dim obj As New CoTiposLabores
            tmp_pivot = cn_tl.Cn_ConsultarLabores_RRHH_pivot(dtfecha1.Value.ToShortDateString, dtFecha2.Value.ToShortDateString).Copy
            tmp_pivot.TableName = "tmp"
            v.Table = tmp_pivot.Copy
            e.Result = tmp_pivot
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        'btn_buscar.Enabled = True
        If e.Error IsNot Nothing Or e.Cancelled = True Then
            msj_advert("Error al Cargar los Datos")
        Else
            dtgtipolabores.DataSource = CType(e.Result, DataTable)
            'Colorear()
            'GrupoMasOpcionesBusqueda.Enabled = True
            ToolStrip1.Enabled = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btngenerar_fechas.Click
        Try
            'Dttmp_fechas.Clear()
            'Dim fecha1 As Date = dtfecha1.Value
            'Dim fecha2 As Date = dtFecha2.Value

            'Dim dias As Integer = 0
            'dias = DateDiff(DateInterval.Day, fecha1, fecha2)

            'For i = 0 To dias
            '    Dim nuevaFecha As Date = fecha1.AddDays(i)
            '    AgregarFechas(nuevaFecha.ToShortDateString, nuevaFecha.ToString("dddd"))
            'Next
            'ConsultarTiposLaboresPivot()
            'basicas.Filtrar_Tabla(dtgtipolabores, True)

            'Logica de Indirectos'

            Dttmp_fechas.Clear()
            Dim fecha1 As Date = dtfecha1.Value
            'Dim fecha2 As Date = dtFecha2.Value

            Dim meses As Integer = 12
            'dias = DateDiff(DateInterval.Day, fecha1, fecha2)

            For i = 0 To meses
                Dim nuevaFecha As Date = fecha1.AddMonths(i)
                AgregarFechas(nuevaFecha.ToShortDateString, nuevaFecha.ToString("MM"))
            Next
            ConsultarTiposLaboresPivot()
            ' basicas.Filtrar_Tabla(dtgtipolabores, True)

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub AgregarFechas(fecha As String, dias As String)
        Dim dr As DataRow = Dttmp_fechas.NewRow
        dr(0) = fecha
        dr(1) = dias
        Dttmp_fechas.Rows.Add(dr)
        Dttmp_fechas.AcceptChanges()
        dtglistado_fechas.DataSource = Dttmp_fechas
    End Sub

    Dim tmp_pivot As New DataTable("tmp")

    Dim v As New DataView
    Private Sub btnagregar_labores_Click(sender As Object, e As EventArgs)
        'Validamos nuestros datos antes de registrarlos
        Try
            If (rbtLote.Checked And dtg_tmp.Rows.Count = 0) Then
                msj_advert("No ha elegido ninguna Valvula")
                Exit Sub
            End If
            If (rbtturno.Checked And dtglistado_turnos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Turno")
                Exit Sub
            End If
            If (rbtmodulo.Checked And dtglistado_modulos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Modulo")
                Exit Sub
            End If
            If (rbtfundo.Checked And dtglistado_fundos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Fundo")
                Exit Sub
            End If
            'AgregarLabor(codactividad, codtipolabor, txtactividad.Text, txttipo_labor.Text, txtcantidad.Text)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub rbtmotupe_CheckedChanged(sender As Object, e As EventArgs) Handles rbtmotupe.CheckedChanged
        Consultar_Fundos()
    End Sub

    Private Sub rbtolmos_CheckedChanged(sender As Object, e As EventArgs) Handles rbtolmos.CheckedChanged
        Consultar_Fundos()
    End Sub
    Sub Consultar_tipos_labores()
        ToolStrip1.Enabled = True
        Dim obj As New CoTiposLabores
        Dim cn_tl As New CnTiposLabores
        'obj.Descripcion = txtbusqueda.Text
        dtgtipolabores.DataSource = cn_tl.Cn_ConsultarLabores_RRHH(obj)
    End Sub
    Private Sub Button1_Click_1(sender As Object, e As EventArgs)
        Dim tb As New DataTable
        Dim cn_valvulas As New CnValvulas
        'tb = cn_valvulas.Cn_ConsultarProgramacion(dtfecha1.Value, dtFecha2.Value)
        dtgtipolabores.DataSource = tb
    End Sub

    Private Sub dtgtipolabores_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtipolabores.InitializeLayout
        Try
            With e.Layout.Bands(0)
                '.Override.AllowUpdate = DefaultableBoolean.True
                .Columns(0).Header.Caption = "Code"
                .Columns(0).CellClickAction = CellClickAction.RowSelect
                .Columns(1).Header.Caption = "Labor"
                .Columns(1).Width = 200
                .Columns(1).CellClickAction = CellClickAction.RowSelect
                .Columns(1).CellActivation = Activation.NoEdit
                '.Columns(2).Hidden = True
                .Columns(2).CellClickAction = CellClickAction.RowSelect
                .Columns(3).Header.Caption = "Nº tarea proyecto"
                .Columns(3).Header.Caption = "Tarea o Proyecto"
                .Columns(3).Width = 200
                .Columns(3).CellActivation = Activation.NoEdit
                .Columns(3).CellClickAction = CellClickAction.RowSelect
                .Columns(4).Header.Caption = "Descripción"
                .Columns(4).Width = 200
                .Columns(4).Hidden = True

                .Columns(1).Header.Fixed = True
                .Columns(3).Header.Fixed = True

                Dim indice = 1
                For i = 0 To dtglistado_fechas.Rows.Count - 1

                    .Columns(indice + 4).Format = "###,###,##0"
                    .Columns(indice + 4).Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Integer
                    '.Columns(indice + 4).Style = UltraWinGrid.ColumnStyle.DoublePositiveWithSpin
                    indice = indice + 1
                Next
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Try

            v.RowFilter = String.Format("descripcion like '%{0}%'", TextBox1.Text)

            dtgtipolabores.DataSource = v
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub TextBox1_Click(sender As Object, e As EventArgs) Handles TextBox1.Click
        Try
            v = dtgtipolabores.DataSource
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub AbrirForm_Productos()
        Dim F As New FrmBusquedaProductosNav
        F.ShowDialog()
        If (VP_ProductoNav.Length <> 0) Then
            If (txtcodnav.Text = VP_CodNav) Then
                msj_advert("Producto ya fue Agregado a la Lista")
                VP_CodNav = ""
                VP_ProductoNav = ""
                txtcodnav.Text = ""
                txtdescripcion.Text = ""
                txtpdolares.Text = ""
                txtundmedida.Text = ""
                AbrirForm_Productos()
            Else
                txtcodnav.Text = VP_CodNav
                txtdescripcion.Text = VP_ProductoNav
                txtpsoles.Text = VP_ProductoNavCostoSoles
                txtpdolares.Text = VP_ProductoNavCostoDolares
                txtundmedida.Text = VP_UnidadMedida
            End If
        End If
        VP_ProductoNav = ""
    End Sub
    Sub AbrirForm_Labores()
        Dim F As New FrmBusquedaLaboresNav
        F.ShowDialog()
        If (VP_CodNavLabor.Length <> 0) Then
            If (txtcodlabor.Text = VP_CodNavLabor) Then
                msj_advert("Producto ya fue Agregado a la Lista")
                VP_CodNavLabor = ""
                VP_LaborNav = ""
                VP_ActividadNav = ""
                txtcodlabor.Text = ""
                txtactividad.Text = ""
                txtlabor.Text = ""
                AbrirForm_Labores()
            Else
                txtcodlabor.Text = VP_CodNavLabor
                txtactividad.Text = VP_ActividadNav
                txtlabor.Text = VP_LaborNav
            End If
        End If
        VP_LaborNav = ""
    End Sub
    Private Sub btnbuscar_productos_Click(sender As Object, e As EventArgs) Handles btnbuscar_productos.Click
        AbrirForm_Productos()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        AbrirForm_Labores()
    End Sub


    'Private Sub Button2_Click_1(sender As Object, e As EventArgs)
    '    Try
    '        array_labores = ""

    '        For ii = 0 To dtgtipolabores.Rows.Count - 1
    '            Dim indice = 1
    '            For i = 0 To dtglistado_fechas.Rows.Count - 1
    '                Dim indice2 = 0
    '                indice2 = indice + 4
    '                If (dtgtipolabores.Rows(ii).Cells(indice2).Value.ToString <> "0") Then
    '                    array_labores = array_labores + dtgtipolabores.Rows(ii).Cells("codact").Value.ToString + "+" + dtgtipolabores.Rows(ii).Cells("codlab").Value.ToString + "+" + dtgtipolabores.Rows(ii).Cells(indice2).Value.ToString + "+'" + dtglistado_fechas.Rows(i).Cells(0).Value.ToString + "'*"
    '                End If
    '                indice = indice + 1
    '            Next

    '        Next

    '        MessageBox.Show(array_labores)
    '    Catch ex As Exception
    '        basicas.controlException(Name, ex)
    '    End Try

    'End Sub
End Class