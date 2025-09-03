Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmBuscarProveedores
    Dim cn As New CnItem
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim ruc As String = 0
    Dim vista As New DataView


    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Filtrar_Tabla(dtg_Listado, True)
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        Dim obj As New CoItem
        obj.Descripcion = txtrazonsocial.Text
        dtg_Listado.DataSource = cn.Cn_ConsultarProveedoresNav(obj)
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
                .Columns(0).Header.Caption = "Ruc"
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 350
                .Columns(1).Header.Caption = "Razon Social"
            End With
        End With
        basicas.Totales_Formato(dtg_Listado, e, 1)
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_Empresa = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                VP_RucEmpresa = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                Close()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_Empresa = ""
        VP_RucEmpresa = ""
        Close()
    End Sub

    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub txtrazonsocial_KeyDown(sender As Object, e As KeyEventArgs) Handles txtrazonsocial.KeyDown
        If (e.KeyData = Keys.Enter) Then
            Consultar()
        End If
    End Sub
End Class