
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmBusquedaTipoIncidente
    Dim cn_at As New CnTipoIncidencia
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codcat As Integer = 0
    Dim codigo As Integer = 0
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
        Dim obj As New CoTipoIncidencia
        obj.Descripcion = ""
        dtg_Listado.DataSource = cn_at.Cn_Consultar(obj)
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
                .Columns(0).Width = 60
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Hidden = True
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 400
                .Columns(1).Header.Caption = "Tipos de Incidencias"
                .Columns(2).Hidden = True
                .Columns(3).Width = 200
                .Columns(3).Header.Caption = "Categorías"
                .Columns(3).Header.VisiblePosition = 0
            End With
        End With
        basicas.Totales_Formato(dtg_Listado, e, 1)
    End Sub

    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_Idtipo_incidente = codigo
                VP_tipo_incidente = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                VP_CategoriaSeguridad = dtg_Listado.DisplayLayout.ActiveRow.Cells(2).Value.ToString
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
        VP_Idtipo_incidente = 0
        VP_tipo_incidente = ""
        VP_CategoriaSeguridad = ""
        Close()
    End Sub

    Private Sub btnnuevo_modelo_Click(sender As Object, e As EventArgs) Handles btnnuevo_modelo.Click
        Dim f As New FrmTipoIncidentes
        f.ShowDialog()
        Consultar()
    End Sub
End Class