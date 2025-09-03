
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmMaestroAlcances
    Dim cn_fundo As New CnFundos
    Dim cn_modulo As New CnModulo
    Dim cn_turno As New CnTurnos
    Dim cn_lotes As New CnLotes
    Dim cn_valvulas As New CnValvulas

    Sub Consultar_Alcance1()
        Dim obj As New CoFundos
        obj.Descripcion = ""
        dtgalcance1.DataSource = cn_fundo.Cn_ConsultarAlcance1(obj)
        If (dtgalcance1.Rows.Count = 0) Then
            btneditar_turno.Enabled = False
            btneliminar_turno.Enabled = False
            btneditar_modulo.Enabled = False
            btneliminar_modulo.Enabled = False
            btnuevo_modulo.Enabled = False
        Else
            btnuevo_modulo.Enabled = True
            btneditar_modulo.Enabled = True
            btneliminar_modulo.Enabled = True
            btneditar_turno.Enabled = True
            btneliminar_turno.Enabled = True
        End If
    End Sub
    Sub Consultar_Alcance2(idalcance1 As Integer)
        Dim obj As New CoModulo
        obj.Descripcion = ""
        obj.Codfundo = idalcance1
        dtgalcance2.DataSource = cn_modulo.Cn_ConsultarAlcance2(obj)
        If (dtgalcance2.Rows.Count = 0) Then
            dtgalcance3.DataSource = Nothing

            btneditar_turno.Enabled = False
            btneliminar_turno.Enabled = False
            btneditar_modulo.Enabled = False
            btneliminar_modulo.Enabled = False
            btnnuevo_turno.Enabled = False
            'btnnuevo_fundo.Enabled = False
        Else
            btnnuevo_turno.Enabled = True

            btneditar_modulo.Enabled = True
            btneliminar_modulo.Enabled = True
            btneditar_turno.Enabled = True
            btneliminar_turno.Enabled = True

        End If
    End Sub
    Sub Consultar_Alcance3(idalcance2 As Integer)
        Dim obj As New CoTurno
        obj.Descripcion = ""
        obj.Codmodulo = idalcance2
        dtgalcance3.DataSource = cn_turno.Cn_ConsultarAlcance3(obj)
        If (dtgalcance3.Rows.Count = 0) Then

            btneditar_turno.Enabled = False
            btneliminar_turno.Enabled = False

        Else
            btneditar_turno.Enabled = True
            btneliminar_turno.Enabled = True
        End If

    End Sub
    Private Sub dtglistado_fundos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgalcance1.InitializeLayout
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
                    .Columns(0).Hidden = True
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Width = 130
                    .Columns(1).Header.Caption = "Alcance1"
                End With
            End With
            basicas.Totales_Formato(dtgalcance1, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub dtglistado_modulos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgalcance2.InitializeLayout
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
                    .Columns(1).Width = 350
                    .Columns(1).Header.Caption = "Alcance2"
                    .Columns(2).Hidden = True
                    .Columns(3).Hidden = True
                End With
            End With
            basicas.Totales_Formato(dtgalcance2, e, 2)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FrmMaestrosSG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Consultar_Alcance1()
    End Sub

    Private Sub dtglistado_fundos_AfterRowActivate(sender As Object, e As EventArgs) Handles dtgalcance1.AfterRowActivate
        Try
            If dtgalcance1.Rows.Count > 0 Then
                Consultar_Alcance2(dtgalcance1.ActiveRow.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtglistado_modulos_AfterRowActivate(sender As Object, e As EventArgs) Handles dtgalcance2.AfterRowActivate
        Try
            If dtgalcance2.Rows.Count > 0 Then
                Consultar_Alcance3(dtgalcance2.ActiveRow.Cells(0).Value.ToString)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub dtglistado_turnos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgalcance3.InitializeLayout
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
                    .Columns(1).Width = 400
                    .Columns(1).Header.Caption = "Alcance3"
                    .Columns(2).Hidden = True
                    .Columns(3).Hidden = True
                    .Columns(4).Header.Caption = "Unidad Medida"
                    .Columns(4).Width = 200
                End With
            End With
            basicas.Totales_Formato(dtgalcance3, e, 2)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo_fundo.Click
        Dim f As New v1_FrmAlcance1
        f.operacion = 0
        f.ShowDialog()
        Consultar_Alcance1()
    End Sub

    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar_fundo.Click
        Dim f As New v1_FrmAlcance1
        f.operacion = 1
        f.txtcodigo.Text = dtgalcance1.ActiveRow.Cells(0).Value.ToString
        f.txtdescripcion.Text = dtgalcance1.ActiveRow.Cells(1).Value.ToString
        f.ShowDialog()
        Consultar_Alcance1()
    End Sub
    Sub Eliminar_Alcance1()
        Try
            If (dtgalcance1.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoFundos
                obj.Operacion = 2
                obj.Cod = dtgalcance1.ActiveRow.Cells(0).Value.ToString
                obj.Descripcion = ""
                MensajeBgWk = cn_fundo.Cn_MantenimientoAlcance1(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Alcance1()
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
    Sub Eliminar_Alcance2()
        Try
            If (dtgalcance2.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoModulo
                obj.Operacion = 2
                obj.Cod = dtgalcance2.ActiveRow.Cells(0).Value.ToString
                obj.Descripcion = ""
                MensajeBgWk = cn_modulo.Cn_MantenimientoAlcance2(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Alcance2(dtgalcance1.ActiveRow.Cells(0).Value.ToString)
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

    Sub Eliminar_Alcance3()
        Try
            If (dtgalcance3.Rows.Count > 0) Then
                Dim MensajeBgWk As String = ""
                Dim obj As New CoTurno
                obj.Operacion = 2
                obj.Cod = dtgalcance3.ActiveRow.Cells(0).Value.ToString
                obj.Descripcion = ""
                MensajeBgWk = cn_turno.Cn_MantenimientoAlcance3(obj)
                If (obj.Coderror = 0) Then
                    msj_ok(MensajeBgWk)
                    Consultar_Alcance3(dtgalcance2.ActiveRow.Cells(0).Value.ToString)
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



    Private Sub btneliminar_fundo_Click(sender As Object, e As EventArgs) Handles btneliminar_fundo.Click
        If MsgBox("¿Esta Seguro de Eliminar el Alcance 1 ?" & ChrW(13) & ChrW(13) & " " & dtgalcance1.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Alcance1()
        End If
    End Sub

    Private Sub ToolStripButton10_Click(sender As Object, e As EventArgs) Handles btneliminar_modulo.Click
        If MsgBox("¿Esta Seguro de Eliminar el Alcance 2 ?" & ChrW(13) & ChrW(13) & " " & dtgalcance1.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Alcance2()
        End If
    End Sub

    Private Sub btnuevo_modulo_Click(sender As Object, e As EventArgs) Handles btnuevo_modulo.Click
        Try
            Dim f As New v1_FrmAlcance2
            f.operacion = 0
            f.codfundo = dtgalcance1.ActiveRow.Cells(0).Value.ToString
            f.txtfundo.Text = dtgalcance1.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Alcance2(dtgalcance1.ActiveRow.Cells(0).Value.ToString)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneditar_modulo_Click(sender As Object, e As EventArgs) Handles btneditar_modulo.Click
        Try
            Dim f As New v1_FrmAlcance2
            f.operacion = 1
            f.codfundo = dtgalcance1.ActiveRow.Cells(0).Value.ToString
            f.codmodulo = dtgalcance2.ActiveRow.Cells(0).Value.ToString
            f.txtcodigo.Text = f.codmodulo
            f.txtfundo.Text = dtgalcance1.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Alcance2(dtgalcance1.ActiveRow.Cells(0).Value.ToString)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnuevo_turno_Click(sender As Object, e As EventArgs) Handles btnnuevo_turno.Click
        Try
            Dim f As New v1_FrmAlcance3
            f.operacion = 0
            f.codmodulo = dtgalcance2.ActiveRow.Cells(0).Value.ToString
            f.txtfundo.Text = dtgalcance1.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtgalcance2.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Alcance3(f.codmodulo)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneditar_turno_Click(sender As Object, e As EventArgs) Handles btneditar_turno.Click
        Try
            Dim f As New v1_FrmAlcance3
            f.operacion = 1
            f.codmodulo = dtgalcance2.ActiveRow.Cells(0).Value.ToString
            f.codturno = dtgalcance3.ActiveRow.Cells(0).Value.ToString
            f.txtcodigo.Text = f.codturno
            f.txtfundo.Text = dtgalcance1.ActiveRow.Cells(1).Value.ToString
            f.txtmodulo.Text = dtgalcance2.ActiveRow.Cells(1).Value.ToString
            f.ShowDialog()
            Consultar_Alcance3(f.codmodulo)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_turno_Click(sender As Object, e As EventArgs) Handles btneliminar_turno.Click
        If MsgBox("¿Esta Seguro de Eliminar el Alcance 3 ?" & ChrW(13) & ChrW(13) & " " & dtgalcance1.ActiveRow.Cells(1).Value.ToString, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Eliminar_Alcance3()
        End If
    End Sub

    Private Sub FrmMaestrosSG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If (e.KeyData = Keys.Escape) Then
            Dispose()
        End If
    End Sub

End Class