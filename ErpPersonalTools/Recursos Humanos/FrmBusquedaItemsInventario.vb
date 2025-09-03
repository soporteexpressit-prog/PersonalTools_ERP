Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win.UltraWinGrid

Public Class FrmBusquedaItemsInventario
    Dim cn_item As New CnItem
    Public fecha As Date
    Private Sub FrmModelo_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub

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
        dtg_Listado.DataSource = cn_item.Cn_ConsultarItemsInventario()
        basicas.Filtrar_Tabla(dtg_Listado, True)
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Damos el Formato a nuestra Grilla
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
                    .Columns(1).Width = 110
                    .Columns(1).Header.Caption = "Código NAV"
                    .Columns(1).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(2).Width = 350
                    .Columns(2).Header.Caption = "Descripción"
                End With
            End With
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_CodNav = ""
        VP_ProductoNav = ""
        Close()
    End Sub
    Private Sub FBus_ProdIng_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Enter Then
            seleccionar()
        End If
    End Sub
    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_CodItem = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_ProductoNav = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                Close()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        seleccionar()
    End Sub


End Class