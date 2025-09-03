Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmBusquedaProductosFertirriego
    Dim cn_prodfert As New CnProductosFertirriego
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
        Dim obj As New CoProductosFertirriego
        obj.Descripcion = txtdatos.Text
        dtg_Listado.DataSource = cn_prodfert.Cn_Consultar(obj)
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
                .Columns(1).Width = 250
                .Columns(1).Header.Caption = "Descripción"
                .Columns(2).Width = 100
                .Columns(2).Header.Caption = "%Nitrogeno"
                .Columns(3).Width = 100
                .Columns(3).Header.Caption = "%Fósforo"
                .Columns(4).Width = 100
                .Columns(4).Header.Caption = "%Potasio"
            End With
        End With
        basicas.Totales_Formato(dtg_Listado, e, 1)
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_CodProdFertirriego = ""
        VP_ProductoFertirriego = ""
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
                VP_CodProdFertirriego = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_ProductoFertirriego = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                Close()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        seleccionar()
    End Sub

    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub txtdatos_KeyDown(sender As Object, e As KeyEventArgs) Handles txtdatos.KeyDown
        If (e.KeyData = Keys.Enter) Then
            Consultar()
        End If
    End Sub
End Class