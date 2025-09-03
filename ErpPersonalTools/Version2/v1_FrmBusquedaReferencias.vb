
Imports System.Data
Imports CapaNegocio
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmBusquedaReferencias
    Dim cn_at As New CnAreasTraajo
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codigo As Integer = 0
    Dim codtipo As Integer = 0
    Dim vista As New DataView
    Private unidad_medida As String


    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        ' txtdescripcion.Focus()
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()

            basicas.Filtrar_Tabla(dtg_Listado, True)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        dtg_Listado.DataSource = cn_at.Cn_ConsultarReferencias()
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
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 200
                .Columns(1).Header.Caption = "Referencia"
                .Columns(2).Width = 200
                .Columns(3).Width = 200
                .Columns(4).Width = 200
            End With
        End With
    End Sub





    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub dtg_Listado_DoubleClickCell(sender As Object, e As Infragistics.Win.UltraWinGrid.DoubleClickCellEventArgs) Handles dtg_Listado.DoubleClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_CodReferencia = CInt(dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString)
                VP_Referencia = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
                VP_ReferenciaUnidad = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                VP_ReferenciaValor = dtg_Listado.DisplayLayout.ActiveRow.Cells(4).Value.ToString
                Dispose()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class