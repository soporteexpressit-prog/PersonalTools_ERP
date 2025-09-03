Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win.UltraWinGrid

Public Class FrmBusquedaAreasExamenesMedicos
    Dim cn_item As New CnItem
    Public fecha As Date

    Private Sub FrmBusquedaProductosNav_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Consultar()
        ToolStrip1.Enabled = True
        dtg_Listado.DataSource = cn_item.Cn_ConsultarMaestroExamenes()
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
                    .Columns(1).CellClickAction = CellClickAction.CellSelect
                    .Columns(1).Width = 110
                    .Columns(1).Header.Caption = "Área"
                    .Columns(1).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right

                    .Columns(2).CellClickAction = CellClickAction.CellSelect
                    .Columns(2).Width = 110
                    .Columns(2).Header.Caption = "SubÁrea"
                    .Columns(2).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right

                    .Columns(3).Width = 350
                    .Columns(3).Header.Caption = "Tipo Exámen"
                    .Columns(4).Header.Caption = "N° Días"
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
            If dtg_Listado.Rows.Count > 0 Then
                If dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length = 0 Then
                    Return
                End If
                VP_CodMaestroExam = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_Area = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                VP_TipoExamen = dtg_Listado.ActiveRow.Cells(3).Value.ToString
                VP_ExamNumDias = dtg_Listado.ActiveRow.Cells(4).Value.ToString


                Close()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        seleccionar()
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Dim f As New FrmMaestroExamenesMedicos
        f.ShowDialog()
        Consultar()
    End Sub
End Class