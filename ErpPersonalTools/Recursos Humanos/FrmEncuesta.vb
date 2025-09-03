Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmEncuesta
    Public codigo As Integer = 0
    Private codtipolabor As String
    Private codactividad As String

    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub


    Private array_labores As String

    Sub creacion_de_arrary_encuestas()
        array_labores = ""
        For Each row As DataRow In Dttmp_encuesta.Rows
            array_labores = array_labores & row("cant_encuesta").ToString & "+" & row("cant_comitet").ToString & "+" & row("cant_buzon").ToString & "+" & row("coddetalle").ToString & "-" & row("problema").ToString & ","
        Next
        If (Dttmp_encuesta.Rows.Count = 1) Then
            array_labores = array_labores & ","
        End If
        array_labores = array_labores.Substring(0, array_labores.Length - 1)
    End Sub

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
        obj.Año = cbxaño.SelectedValue
        obj.Semanas = cbxsemana.SelectedValue
        obj.Cultivo = cbxcultivo.Text
        obj.Cant_personas = txtcant_personas.Text
        creacion_de_arrary_encuestas()
        obj.Array = array_labores
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_ControlEncuestas(obj, IIf(rbtmotupe.Checked, "TRUJILLO", "OLMOS"))
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            If (codigo <> 0) Then
                Close()
            Else
                If MsgBox("¿Desea Continuar Registrando ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    '_dni_rp = ""
                    VP_Idvalvula = 0
                    VP_IdLote = 0
                    Dttmp_encuesta.Clear()
                    dtglista_labores.DataSource = Nothing
                    txtcant_buzon.Text = "0"
                    txtcant_encuesta.Text = "0"
                    txt_cant_comite.Text = "0"
                    'txtresponsable.Clear()
                    'txthoras.Clear()
                    'txtdescripcion.Clear()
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
    Function Validar_Encuesta() As Boolean
        Dim la As New CnValvulas
        Dim obj As New CoControlLabores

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
        obj.Año = cbxaño.SelectedValue
        obj.Semanas = cbxsemana.SelectedValue
        obj.Cod = cbxdetalle.SelectedValue
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_ValidacionEncuesta(obj, IIf(rbtmotupe.Checked, "TRUJILLO", "OLMOS"))
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            Return True
        Else
            Return False
        End If
    End Function

    Private _dni_rp As String = ""
    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try

            If (rbtLote.Checked AndAlso dtg_tmp.Rows.Count = 0) Then
                msj_advert("No ha elegido ninguna Valvula")
                Return
            End If
            If (rbtturno.Checked AndAlso dtglistado_turnos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Turno")
                Return
            End If
            If (rbtmodulo.Checked AndAlso dtglistado_modulos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Modulo")
                Return
            End If
            If (rbtfundo.Checked AndAlso dtglistado_fundos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Fundo")
                Return
            End If
            If (txtcant_personas.Text.Length = 0) Then
                msj_advert("Cantidad de Personas no Válida")
                txtcant_personas.Select()
                Return
            End If
            If (dtglista_labores.Rows.Count = 0) Then
                msj_advert("No existen Registros")
                Return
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
        TablaTmpLabores()
    End Sub
    Private Sub rbtLote_CheckedChanged(sender As Object, e As EventArgs) Handles rbtLote.CheckedChanged
        cambio()
    End Sub

    Sub listar_año_y_semana()
        With cbxaño
            .DataSource = cn_valvulas.Cn_ConsultarAño_semana().Tables(0)
            .DisplayMember = "año"
            .ValueMember = "año"
        End With
        With cbxsemana
            .DataSource = cn_valvulas.Cn_ConsultarAño_semana().Tables(1)
            .DisplayMember = "semana"
            .ValueMember = "semana"
        End With
        With cbxdetalle
            .DataSource = cn_valvulas.Cn_ConsultarAño_semana().Tables(2)
            .DisplayMember = "Descripcion"
            .ValueMember = "Codigo"
        End With
    End Sub
    Sub listar_cultivos()
        With cbxcultivo
            .DataSource = cn_valvulas.Cn_ConsultarCultivos()
            .DisplayMember = "Descripcion"
            .ValueMember = "CodCult"
            .Value = 1
        End With
    End Sub
    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cambio()
        listar_cultivos()
        listar_año_y_semana()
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
        obj.Descripcion = IIf(rbtmotupe.Checked, "TRUJILLO", "OLMOS")
        dtglistado_fundos.DataSource = cn_fundo.Cn_Consultar(obj)
    End Sub
    Sub Consultar_Modulos(idfundo As Integer)
        Dim obj As New CoModulo
        obj.Descripcion = ""
        obj.Codfundo = idfundo
        dtglistado_modulos.DataSource = cn_modulo.Cn_Consultar(obj)
        If (dtglistado_modulos.Rows.Count = 0) Then
            dtglistado_lotes.DataSource = Nothing
            dtglistado_turnos.DataSource = Nothing

        End If
    End Sub
    Sub Consultar_Turnos(idmodulo As Integer)
        Dim obj As New CoTurno
        obj.Descripcion = ""
        obj.Codmodulo = idmodulo
        dtglistado_turnos.DataSource = cn_turno.Cn_Consultar(obj)
        If (dtglistado_turnos.Rows.Count = 0) Then
            dtglistado_lotes.DataSource = Nothing


        End If

    End Sub
    Sub Consultar_Lotes(idturno As Integer)
        Dim obj As New CoLotes
        obj.Descripcion = ""
        obj.Codturno = idturno
        dtglistado_lotes.DataSource = cn_lotes.Cn_Consultar_Lote_y_Valvula(obj)
        basicas.Formato_Tablas_Grid_TablasMaestrasSSGG(dtglistado_lotes)

        dtglistado_lotes.DisplayLayout.Bands(0).Groups.Clear()
        Dim band As UltraGridBand = dtglistado_lotes.DisplayLayout.Bands(0)
        band.RowLayoutStyle = RowLayoutStyle.GroupLayout
        Dim group1 As UltraGridGroup = band.Groups.Add("Lote", "")
        band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1

        Dim group As UltraGridGroup = band.Groups.Add("Valula", "Valvula")
        band.Columns(9).RowLayoutColumnInfo.ParentGroup = group
        band.Columns(10).RowLayoutColumnInfo.ParentGroup = group

    End Sub

    Private Sub dtglistado_fundos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglistado_fundos.InitializeLayout
        Try
            With e.Layout
                '.EmptyRowSettings.ShowEmptyRows = True
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = CellClickAction.CellSelect
                    .Columns(0).Width = 50
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).Hidden = True
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Width = 180
                    .Columns(1).Header.Caption = "Fundo"
                    .Columns(2).Hidden = True
                End With
            End With
            'basicas.Totales_Formato(dtglistado_fundos, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtglistado_modulos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglistado_modulos.InitializeLayout
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = CellClickAction.CellSelect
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

    Private Sub dtglistado_fundos_AfterRowActivate(sender As Object, e As EventArgs) Handles dtglistado_fundos.AfterRowActivate
        Try
            If dtglistado_fundos.Rows.Count > 0 Then
                'Consultar_Modulos(dtglistado_fundos.ActiveRow.Cells(0).Value.ToString)
                txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_modulos_AfterRowActivate(sender As Object, e As EventArgs) Handles dtglistado_modulos.AfterRowActivate
        'Try
        '    If dtglistado_modulos.Rows.Count > 0 Then
        '        Consultar_Turnos(dtglistado_modulos.ActiveRow.Cells(0).Value.ToString)
        '    End If
        'Catch ex As Exception
        '    basicas.controlException(Name, ex)
        'End Try
    End Sub
    Private Sub dtglistado_turnos_AfterRowActivate(sender As Object, e As EventArgs) Handles dtglistado_turnos.AfterRowActivate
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

    Private Sub dtglistado_turnos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglistado_turnos.InitializeLayout
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = CellClickAction.CellSelect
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
    Private Sub dtglistado_lotes_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglistado_lotes.InitializeLayout
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = CellClickAction.CellSelect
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
    Private Sub dtglistado_valvulas_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs)
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).CellClickAction = CellClickAction.CellSelect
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
    Public Dttmp_encuesta As New DataTable("Temp_labores")
    Sub TablaTmp()
        ' Create Columns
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
    Sub TablaTmpLabores()
        ' Create Columns
        Dttmp_encuesta = New DataTable("Temp_labores")
        Dttmp_encuesta.Columns.Add("coddetalle", GetType(Integer))
        Dttmp_encuesta.Columns.Add("detalle", GetType(String))
        Dttmp_encuesta.Columns.Add("cant_encuesta", GetType(Integer))
        Dttmp_encuesta.Columns.Add("cant_comitet", GetType(Integer))
        Dttmp_encuesta.Columns.Add("cant_buzon", GetType(Integer))
        Dttmp_encuesta.Columns.Add("problema", GetType(String))
        dtglista_labores.DataSource = Dttmp_encuesta
    End Sub
    Sub AgregarEncuesta(coddetalle As Integer, detalle As String, cant_encuesta As Integer, cant_comitet As Integer, cant_buzon As Integer, problema As String)
        Dim v As Boolean = False
        For i = 0 To dtglista_labores.Rows.Count - 1
            If (coddetalle = dtglista_labores.Rows(i).Cells("coddetalle").Value.ToString) Then
                v = True
            End If
        Next
        If v Then
            msj_advert("Detalle ya fue ingresado")
            Return
        End If
        Dim dr As DataRow = Dttmp_encuesta.NewRow
        dr(0) = coddetalle
        dr(1) = detalle
        dr(2) = cant_encuesta
        dr(3) = cant_comitet
        dr(4) = cant_buzon
        dr(5) = problema
        Dttmp_encuesta.Rows.Add(dr)
        Dttmp_encuesta.AcceptChanges()
        dtglista_labores.DataSource = Dttmp_encuesta
        txtproblema.Clear()
    End Sub

    Sub Agregar()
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
        Try
            Dim v As Boolean = False

            If (Dttmp.Rows.Count > 0) Then
                For Each row As DataRow In Dttmp.Rows
                    Dim valor As Integer = CInt(row("codvalvula"))
                    If (valor = dtglistado_lotes.ActiveRow.Cells(8).Value.ToString) Then
                        v = True
                    End If
                Next
                If v Then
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
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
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



    Private Sub btnagregar_labores_Click(sender As Object, e As EventArgs) Handles btnagregar_labores.Click
        Try
            If (rbtLote.Checked AndAlso dtg_tmp.Rows.Count = 0) Then
                msj_advert("No ha elegido ninguna Valvula")
                Return
            End If
            If (rbtturno.Checked AndAlso dtglistado_turnos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Turno")
                Return
            End If
            If (rbtmodulo.Checked AndAlso dtglistado_modulos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Modulo")
                Return
            End If
            If (rbtfundo.Checked AndAlso dtglistado_fundos.Rows.Count = 0) Then
                msj_advert("No ha elegido ningún Fundo")
                Return
            End If
            If (txtcant_encuesta.Text.Length = 0) Then
                msj_advert("No ha ingresado la cantidad de encuesta")
                txtcant_encuesta.Focus()
                Return
            End If
            If (txt_cant_comite.Text.Length = 0) Then
                msj_advert("No ha ingresado la cantidad de comite")
                txt_cant_comite.Focus()
                Return
            End If
            If (txtcant_buzon.Text.Length = 0) Then
                msj_advert("No ha ingresado la cantidad de buzon")
                txtcant_buzon.Focus()
                Return
            End If
            If (CInt(txtcant_buzon.Text) = 0 AndAlso CInt(txt_cant_comite.Text) = 0 AndAlso CInt(txtcant_encuesta.Text) = 0) Then
                msj_advert("No ha ingresado ninguna cantidad")
                Return
            End If
            If (Validar_Encuesta() = False) Then
                msj_advert("Encuesta ya se encuentra registrada")
            Else
                AgregarEncuesta(cbxdetalle.SelectedValue, cbxdetalle.Text, txtcant_encuesta.Text, txt_cant_comite.Text, txtcant_buzon.Text, txtproblema.Text.Replace(",", "").Replace("'", "").Replace("""", ""))
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btneliminar_labores.Click
        Try

            If (Dttmp_encuesta.Rows.Count > 0) Then
                Dttmp_encuesta.Rows.RemoveAt(dtglista_labores.ActiveRow.Index)
                dtglista_labores.DataSource = Dttmp_encuesta
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtglista_labores_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglista_labores.InitializeLayout
        Try
            With e.Layout
                With .Override
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).Hidden = True
                    .Columns(1).Header.Caption = "Detalle"
                    .Columns(1).Width = 150
                    .Columns(2).Header.Caption = "Cant. Encuesta"
                    .Columns(2).Width = 100
                    .Columns(3).Header.Caption = "Cant. Comitet"
                    .Columns(3).Width = 100
                    .Columns(4).Header.Caption = "Cant. Buzon"
                    .Columns(4).Width = 100
                    .Columns(5).Header.Caption = "Problema"
                    .Columns(5).Width = 400
                End With
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtcantidad_KeyDown(sender As Object, e As KeyEventArgs) Handles txtcant_encuesta.KeyDown
        If (e.KeyCode = Keys.Enter) Then
            btnagregar_labores.PerformClick()
        End If
    End Sub

    Private Sub txtcant_buzon_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcant_encuesta.KeyPress, txtcant_buzon.KeyPress, txt_cant_comite.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub rbtmotupe_CheckedChanged(sender As Object, e As EventArgs) Handles rbtmotupe.CheckedChanged
        Consultar_Fundos()
    End Sub

    Private Sub rbtolmos_CheckedChanged(sender As Object, e As EventArgs) Handles rbtolmos.CheckedChanged
        Consultar_Fundos()
    End Sub

    Private Sub txtproblema_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtproblema.KeyPress
        basicas.ValidarLetras_sincoma(e)
    End Sub

    Private Sub txtcant_personas_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcant_personas.KeyPress
        basicas.ValidarNumeros(e)
    End Sub
End Class