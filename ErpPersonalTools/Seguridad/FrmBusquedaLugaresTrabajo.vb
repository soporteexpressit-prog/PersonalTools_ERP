
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmBusquedaLugaresTrabajo
    Dim cn_lt As New CnLugaresTrabajo
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codigo As Integer = 0
    Dim codat As Integer = 0
    Dim vista As New DataView

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            basicas.Filtrar_Tabla(dtg_Listado, True)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        Dim obj As New CoLugaresTrabajo
        obj.Descripcion = txtlugar_trabajo.Text
        dtg_Listado.DataSource = cn_lt.Cn_Consultar(obj)
    End Sub



    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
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
                .Columns(0).Width = 100
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Hidden = True
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 200
                .Columns(1).Header.Caption = "Lugar de Trabajo"
                .Columns(2).Hidden = True
                .Columns(3).Width = 200
                .Columns(3).Header.Caption = "Área de Trabajo"
                .Columns(4).Hidden = True
                .Columns(5).Width = 200
                .Columns(5).Header.Caption = "Fundo"
                .Columns(5).Header.VisiblePosition = 0
                .Columns(3).Header.VisiblePosition = 1
            End With
        End With
        basicas.Totales_Formato(dtg_Listado, e, 1)
    End Sub

    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_LugarTrabajo = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                VP_IdLugar = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                Close()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown

        If e.KeyData = Keys.Enter Then
            seleccionar()
        End If
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        seleccionar()
    End Sub


    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_LugarTrabajo = ""
        VP_IdLugar = 0
        Close()
    End Sub


    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub txtlugar_trabajo_KeyDown(sender As Object, e As KeyEventArgs) Handles txtlugar_trabajo.KeyDown
        If (e.KeyData = Keys.Enter) Then
            Consultar()
        End If
    End Sub
End Class