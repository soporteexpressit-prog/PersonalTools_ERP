
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmBusquedaMaestroGrupoAprobador

    Private cn_data As New CnInventario
    Private MensajeBgWk As String = ""
    Private operacion As Integer
    Private vista As New DataView
    Private estado As String = ""
    Private codigo As Integer


    Sub Consultar()
        Try

            ToolStrip1.Enabled = True
            Dim set1 As New DataSet
            set1 = CType(cn_data.Cn_v1_ConsultarGrupoAprobador(), DataSet)
            Dim relation1 As New DataRelation("tabla_relacion_32", set1.Tables.Item(0).Columns.Item(0), set1.Tables.Item(1).Columns.Item(0), False)

            [set1].Relations.Add(relation1)
            dtg_Listado.DataSource = set1


        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub


    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Le damos el formato a nuestra grilla'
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
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Width = 80
                .Columns(1).Header.Caption = "Relación de Áreas"
                .Columns(1).Width = 250
                .Columns(2).Header.Caption = "Relación de Usuarios"
                .Columns(2).Width = 30

                .Columns(3).Header.Caption = "Estado"
                .Columns(3).Width = 80

                .Columns(4).Header.Caption = "Usuarios Asignados"
                .Columns(4).Width = 150
                .Columns(4).Hidden = True
                .Columns(4).Style = UltraWinGrid.ColumnStyle.Button
                .Columns(4).CellButtonAppearance.Image = My.Resources.lupa
                .Columns(4).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
            End With

            With .Bands(1)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "N° Órden"
                .Columns(1).Width = 100
                .Columns(2).Header.Caption = "Usuario"
                .Columns(2).Width = 200
            End With
        End With
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            With dtg_Listado
                VP_CodAprobador = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_Relacion1Aprobador = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                VP_Relacion2Aprobador = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                Dispose()
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class