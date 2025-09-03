
Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1FrmBuscarSubAreas
    Dim cn_subareas As New CnSubAreas
    Dim MensajeBgWk As String = ""

    Dim vista As New DataView
    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoSubAreas
        obj.Descripcion = ""
        obj.Codarea = 0
        dtg_Listado.DataSource = cn_subareas.Cn_Consultar(obj)
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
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
                .Columns(0).Width = 100
                .Columns(0).Header.Caption = "Código"
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 280
                .Columns(1).Header.Caption = "SubÁrea"
                .Columns(2).Width = 110
                .Columns(2).Header.Caption = "Abreviatura"
                .Columns(3).Hidden = True
                .Columns(4).Width = 260
                .Columns(4).Header.Caption = "Área"
            End With
        End With
    End Sub



    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub


    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_CodSubArea = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                VP_Subarea = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                VP_Area = dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString
                Dispose()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

End Class