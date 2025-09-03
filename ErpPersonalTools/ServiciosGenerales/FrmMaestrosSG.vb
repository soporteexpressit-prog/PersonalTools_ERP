
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmMaestrosSG
    Dim cn_fundo As New CnFundos
    Dim cn_modulo As New CnModulo
    Dim cn_turno As New CnTurnos
    Dim cn_lotes As New CnLotes
    Dim cn_valvulas As New CnValvulas

    Sub Consultar_Fundos()
        Dim obj As New CoFundos
        obj.Descripcion = ""
        dtglistado_fundos.DataSource = cn_fundo.Cn_Consultar(obj)
        If (dtglistado_fundos.Rows.Count = 0) Then
            btneditar_turno.Enabled = False
            btneliminar_turno.Enabled = False
            btneditar_valvula.Enabled = False
            btneliminar_valvula.Enabled = False
            btneditar_lotes.Enabled = False
            btneliminar_lotes.Enabled = False
            btneditar_modulo.Enabled = False
            btneliminar_modulo.Enabled = False
            btnuevo_modulo.Enabled = False
        Else
            btnuevo_modulo.Enabled = True
            btneditar_modulo.Enabled = True
            btneliminar_modulo.Enabled = True
            btneditar_turno.Enabled = True
            btneliminar_turno.Enabled = True
            btneditar_valvula.Enabled = True
            btneliminar_valvula.Enabled = True
            btneditar_lotes.Enabled = True
            btneliminar_lotes.Enabled = True
        End If
    End Sub
    Sub Consultar_Modulos(idfundo As Integer)
        Dim obj As New CoModulo
        obj.Descripcion = ""
        obj.Codfundo = idfundo
        dtglistado_modulos.DataSource = cn_modulo.Cn_Consultar(obj)
        If (dtglistado_modulos.Rows.Count = 0) Then
            dtglistado_valvulas.DataSource = Nothing
            dtglistado_lotes.DataSource = Nothing
            dtglistado_turnos.DataSource = Nothing

            btneditar_turno.Enabled = False
            btneliminar_turno.Enabled = False
            btneditar_valvula.Enabled = False
            btneliminar_valvula.Enabled = False
            btneditar_lotes.Enabled = False
            btneliminar_lotes.Enabled = False
            btneditar_modulo.Enabled = False
            btneliminar_modulo.Enabled = False
            btnnuevo_turno.Enabled = False
            btnnuevo_lote.Enabled = False
            btnnuevo_fundo.Enabled = False
            btneliminar_valvula.Enabled = False
            btnnuevo_valvula.Enabled = False
        Else
            btnnuevo_turno.Enabled = True

            btneditar_modulo.Enabled = True
            btneliminar_modulo.Enabled = True
            btneditar_turno.Enabled = True
            btneliminar_turno.Enabled = True
            btneditar_valvula.Enabled = True
            btneliminar_valvula.Enabled = True
            btneditar_lotes.Enabled = True
            btneliminar_lotes.Enabled = True

        End If
    End Sub
    Sub Consultar_Turnos(idmodulo As Integer)
        Dim obj As New CoTurno
        obj.Descripcion = ""
        obj.Codmodulo = idmodulo
        dtglistado_turnos.DataSource = cn_turno.Cn_Consultar(obj)
        If (dtglistado_turnos.Rows.Count = 0) Then
            dtglistado_valvulas.DataSource = Nothing
            dtglistado_lotes.DataSource = Nothing

            btneditar_turno.Enabled = False
            btneliminar_turno.Enabled = False

            btneditar_valvula.Enabled = False
            btneliminar_valvula.Enabled = False
            btneditar_lotes.Enabled = False
            btneliminar_lotes.Enabled = False
            btnnuevo_lote.Enabled = False
            btnnuevo_valvula.Enabled = False
        Else
            btneditar_turno.Enabled = True
            btneliminar_turno.Enabled = True
            btnnuevo_lote.Enabled = True
            btneditar_valvula.Enabled = True
            btneliminar_valvula.Enabled = True
            btneditar_lotes.Enabled = True
            btneliminar_lotes.Enabled = True
        End If

    End Sub
    Sub Consultar_Lotes(idturno As Integer)
        Dim obj As New CoLotes
        obj.Descripcion = ""
        obj.Codturno = idturno
        dtglistado_lotes.DataSource = cn_lotes.Cn_Consultar(obj)
        If (dtglistado_lotes.Rows.Count = 0) Then
            dtglistado_valvulas.DataSource = Nothing
            btneditar_valvula.Enabled = False
            btneliminar_valvula.Enabled = False
            btneditar_lotes.Enabled = False
            btneliminar_lotes.Enabled = False
            btnnuevo_valvula.Enabled = False
        Else
            btnnuevo_valvula.Enabled = True
            btneditar_valvula.Enabled = True
            btneliminar_valvula.Enabled = True
            btneditar_lotes.Enabled = True
            btneliminar_lotes.Enabled = True
        End If


    End Sub

    Sub Consultar_Valvulas(idlote As Integer)
        Dim obj As New CoValulas
        obj.Codlote = idlote
        dtglistado_valvulas.DataSource = cn_valvulas.Cn_Consultar(obj)
        If (dtglistado_valvulas.Rows.Count > 0) Then
            btneditar_valvula.Enabled = True
            btneliminar_valvula.Enabled = True
        Else
            btneditar_valvula.Enabled = False
            btneliminar_valvula.Enabled = False
        End If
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
                    .Columns(1).Width = 200
                    .Columns(1).Header.Caption = "Fundo"
                End With
            End With
            basicas.Totales_Formato(dtglistado_fundos, e, 1)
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
                    .Columns(1).Width = 120
                    .Columns(1).Header.Caption = "Módulo"
                    .Columns(2).Width = 100
                    .Columns(2).Header.Caption = "N° Dream"
                    .Columns(3).Hidden = True
                    .Columns(4).Hidden = True
                End With
            End With
            basicas.Totales_Formato(dtglistado_modulos, e, 2)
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
                Consultar_Modulos(dtglistado_fundos.ActiveRow.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_modulos_AfterRowActivate(sender As Object, e As EventArgs) Handles dtglistado_modulos.AfterRowActivate
        Try
            If dtglistado_modulos.Rows.Count > 0 Then
                Consultar_Turnos(dtglistado_modulos.ActiveRow.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_turnos_AfterRowActivate(sender As Object, e As EventArgs) Handles dtglistado_turnos.AfterRowActivate
        Try
            If dtglistado_turnos.Rows.Count > 0 Then
                Consultar_Lotes(dtglistado_turnos.ActiveRow.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_lotes_AfterRowActivate(sender As Object, e As EventArgs) Handles dtglistado_lotes.AfterRowActivate
        Try
            If dtglistado_lotes.Rows.Count > 0 Then
                Consultar_Valvulas(dtglistado_lotes.ActiveRow.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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
                    .Columns(1).Width = 80
                    .Columns(1).Header.Caption = "Turno"
                    .Columns(2).Width = 80
                    .Columns(2).Header.Caption = "Número"
                    .Columns(3).Hidden = True
                    .Columns(4).Hidden = True
                    .Columns(5).Hidden = True
                End With
            End With
            basicas.Totales_Formato(dtglistado_turnos, e, 2)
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
                    .Columns(1).Width = 150
                    .Columns(1).Header.Caption = "Lote"
                    .Columns(2).Hidden = True
                    .Columns(3).Hidden = True
                    .Columns(4).Hidden = True
                    .Columns(5).Hidden = True
                    .Columns(6).Hidden = True
                    .Columns(7).Hidden = True
                End With
            End With
            basicas.Totales_Formato(dtglistado_lotes, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_valvulas_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglistado_valvulas.InitializeLayout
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
                    .Columns(1).Width = 100
                    .Columns(1).Header.Caption = "N° Válvula"
                    .Columns(2).Width = 100
                    .Columns(2).Header.Caption = "Ha"
                    .Columns(3).Hidden = True
                    .Columns(4).Hidden = True
                    .Columns(5).Hidden = True
                    .Columns(6).Hidden = True
                    .Columns(7).Hidden = True
                    .Columns(8).Hidden = True
                    .Columns(9).Hidden = True
                    .Columns(10).Hidden = True
                End With
            End With
            basicas.Totales_Formato(dtglistado_valvulas, e, 2)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo_fundo.Click
        Dim f As New FrmOFundos
        f.operacion = 0
        f.ShowDialog()
        Consultar_Fundos()
    End Sub

    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar_fundo.Click
        Dim f As New FrmOFundos
        f.operacion = 1
        f.txtcodigo.Text = dtglistado_fundos.ActiveRow.Cells(0).Value.ToString
        f.txtdescripcion.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
        f.ShowDialog()
        Consultar_Fundos()
    End Sub
    Sub Eliminar_Fundo()
        Try
            If (dtglistado_fundos.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoFundos
                obj.Operacion = 2
                obj.Cod = dtglistado_fundos.ActiveRow.Cells(0).Value.ToString
                obj.Descripcion = ""
                MensajeBgWk = cn_fundo.Cn_Mantenimiento(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Fundos()
                Else
                    msj_error(MensajeBgWk)
                End If
            Else
                msj_advert("Seleccione un Fundo")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Eliminar_Modulo()
        Try
            If (dtglistado_modulos.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoModulo
                obj.Operacion = 2
                obj.Cod = dtglistado_modulos.ActiveRow.Cells(0).Value.ToString
                obj.Descripcion = ""
                MensajeBgWk = cn_modulo.Cn_Mantenimiento(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Modulos(dtglistado_fundos.ActiveRow.Cells(0).Value.ToString)
                Else
                    msj_error(MensajeBgWk)
                End If
            Else
                msj_advert("Seleccione un Módulo")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Eliminar_Turno()
        Try
            If (dtglistado_turnos.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoTurno
                obj.Operacion = 2
                obj.Cod = dtglistado_turnos.ActiveRow.Cells(0).Value.ToString
                obj.Descripcion = ""
                MensajeBgWk = cn_turno.Cn_Mantenimiento(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Turnos(dtglistado_modulos.ActiveRow.Cells(0).Value.ToString)
                Else
                    msj_error(MensajeBgWk)
                End If
            Else
                msj_advert("Seleccione un Turno")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Eliminar_Lote()
        Try
            If (dtglistado_lotes.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoLotes
                obj.Operacion = 2
                obj.Cod = dtglistado_lotes.ActiveRow.Cells(0).Value.ToString
                obj.Descripcion = ""
                MensajeBgWk = cn_lotes.Cn_Mantenimiento(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Lotes(dtglistado_turnos.ActiveRow.Cells(0).Value.ToString)
                Else
                    msj_error(MensajeBgWk)
                End If
            Else
                msj_advert("Seleccione un Lote")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Eliminar_Valvula()
        Try
            If (dtglistado_valvulas.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoValulas
                obj.Operacion = 2
                obj.Cod = dtglistado_valvulas.ActiveRow.Cells(0).Value.ToString
                MensajeBgWk = cn_valvulas.Cn_Mantenimiento(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Valvulas(dtglistado_lotes.ActiveRow.Cells(0).Value.ToString)
                Else
                    msj_error(MensajeBgWk)
                End If
            Else
                msj_advert("Seleccione una Válvula")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_fundo_Click(sender As Object, e As EventArgs) Handles btneliminar_fundo.Click
        If MsgBox("¿Esta Seguro de Eliminar el Fundo ?" & ChrW(13) & ChrW(13) & " " & dtglistado_fundos.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Fundo()
        End If
    End Sub

    Private Sub ToolStripButton10_Click(sender As Object, e As EventArgs) Handles btneliminar_modulo.Click
        If MsgBox("¿Esta Seguro de Eliminar el Módulo ?" & ChrW(13) & ChrW(13) & " " & dtglistado_fundos.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Modulo()
        End If
    End Sub

    Private Sub btnuevo_modulo_Click(sender As Object, e As EventArgs) Handles btnuevo_modulo.Click
        Try
            Dim f As New FrmModulos
            f.operacion = 0
            f.codfundo = dtglistado_fundos.ActiveRow.Cells(0).Value.ToString
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Modulos(dtglistado_fundos.ActiveRow.Cells(0).Value.ToString)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneditar_modulo_Click(sender As Object, e As EventArgs) Handles btneditar_modulo.Click
        Try
            Dim f As New FrmModulos
            f.operacion = 1
            f.codfundo = dtglistado_fundos.ActiveRow.Cells(0).Value.ToString
            f.codmodulo = dtglistado_modulos.ActiveRow.Cells(0).Value.ToString
            f.txtcodigo.Text = f.codmodulo
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Modulos(dtglistado_fundos.ActiveRow.Cells(0).Value.ToString)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnuevo_turno_Click(sender As Object, e As EventArgs) Handles btnnuevo_turno.Click
        Try
            Dim f As New FrmTurnos
            f.operacion = 0
            f.codmodulo = dtglistado_modulos.ActiveRow.Cells(0).Value.ToString
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtglistado_modulos.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Turnos(f.codmodulo)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneditar_turno_Click(sender As Object, e As EventArgs) Handles btneditar_turno.Click
        Try
            Dim f As New FrmTurnos
            f.operacion = 1
            f.codmodulo = dtglistado_modulos.ActiveRow.Cells(0).Value.ToString
            f.codturno = dtglistado_turnos.ActiveRow.Cells(0).Value.ToString
            f.txtcodigo.Text = f.codturno
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtglistado_modulos.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Turnos(f.codmodulo)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_turno_Click(sender As Object, e As EventArgs) Handles btneliminar_turno.Click
        If MsgBox("¿Esta Seguro de Eliminar el Turno ?" & ChrW(13) & ChrW(13) & " " & dtglistado_fundos.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Modulo()
        End If
    End Sub

    Private Sub btnnuevo_lote_Click(sender As Object, e As EventArgs) Handles btnnuevo_lote.Click
        Try
            Dim f As New FrmLote
            f.operacion = 0
            f.codturno = dtglistado_turnos.ActiveRow.Cells(0).Value.ToString
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtglistado_modulos.ActiveRow.Cells(1).Value.ToString
            f.txtturno.Text = dtglistado_turnos.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Lotes(f.codturno)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneditar_lotes_Click(sender As Object, e As EventArgs) Handles btneditar_lotes.Click
        Try
            Dim f As New FrmLote
            f.operacion = 1
            f.codturno = dtglistado_turnos.ActiveRow.Cells(0).Value.ToString
            f.codlote = dtglistado_lotes.ActiveRow.Cells(0).Value.ToString
            f.txtcodigo.Text = f.codlote
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtglistado_modulos.ActiveRow.Cells(1).Value.ToString
            f.txtturno.Text = dtglistado_turnos.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Turnos(f.codturno)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_lotes_Click(sender As Object, e As EventArgs) Handles btneliminar_lotes.Click
        If MsgBox("¿Esta Seguro de Eliminar el Lote ?" & ChrW(13) & ChrW(13) & " " & dtglistado_lotes.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Lote()
        End If
    End Sub

    Private Sub btnnuevo_valvula_Click(sender As Object, e As EventArgs) Handles btnnuevo_valvula.Click
        Try
            Dim f As New FrmValvulas
            f.operacion = 0
            f.codlote = dtglistado_lotes.ActiveRow.Cells(0).Value.ToString
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtglistado_modulos.ActiveRow.Cells(1).Value.ToString
            f.txtturno.Text = dtglistado_turnos.ActiveRow.Cells(1).Value.ToString
            f.txtlote.Text = dtglistado_lotes.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Valvulas(f.codlote)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneditar_valvula_Click(sender As Object, e As EventArgs) Handles btneditar_valvula.Click
        Try
            Dim f As New FrmValvulas
            f.operacion = 1
            f.codlote = dtglistado_lotes.ActiveRow.Cells(0).Value.ToString
            f.codvalvula = dtglistado_valvulas.ActiveRow.Cells(0).Value.ToString
            f.txtcodigo.Text = f.codvalvula
            f.txtfundo.Text = dtglistado_fundos.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtglistado_modulos.ActiveRow.Cells(1).Value.ToString
            f.txtturno.Text = dtglistado_turnos.ActiveRow.Cells(1).Value.ToString
            f.txtlote.Text = dtglistado_lotes.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Valvulas(f.codlote)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_valvula_Click(sender As Object, e As EventArgs) Handles btneliminar_valvula.Click
        If MsgBox("¿Esta Seguro de Eliminar la Válvula ?" & ChrW(13) & ChrW(13) & " " & dtglistado_valvulas.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Valvula()
        End If
    End Sub

    Private Sub FrmMaestrosSG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If (e.KeyData = Keys.Escape) Then
            Dispose()
        End If
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs)
        Dim f As New FrmUbicacionSSGG
        f.ShowDialog()
    End Sub
End Class