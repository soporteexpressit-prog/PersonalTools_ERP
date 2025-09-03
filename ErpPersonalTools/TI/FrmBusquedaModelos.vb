Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmBusquedaModelos
    Dim cn_modelo As New CnModelos

    Private Sub FrmModelo_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F4
                btnactualizar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
            If VP_NewRegist Then
                cbxtipobien.Value = VP_NewSecund
                cbxtipobien.Enabled = False
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoModelo
        obj.Descripcion = ""
        obj.Codmarca = 0
        obj.Clasificacion = v_clasificacion
        dtg_Listado.DataSource = cn_modelo.Cn_Consultar(obj)
        basicas.Filtrar_Tabla(dtg_Listado, True)
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Le damos los formatos a nuestra grilla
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
                    .Columns(0).Width = 80
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Width = 200
                    .Columns(1).Header.Caption = "Modelo"
                    .Columns(2).Hidden = True
                    .Columns(3).Width = 180
                    .Columns(3).Header.Caption = "Marca"
                    .Columns(4).Hidden = True
                    .Columns(5).Width = 180
                    .Columns(5).Header.Caption = "Tipo Bien"
                    .Columns(5).Header.VisiblePosition = 0
                    .Columns(3).Header.VisiblePosition = 1
                    .Columns(0).Header.VisiblePosition = 2
                    .Columns(1).Header.VisiblePosition = 3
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
        VP_IdTipobien = 0
        VP_Tipobien = ""
        VP_Idmodelo = 0
        VP_Modelo = ""
        VP_Idmarca = 0
        VP_Marca = ""
        Close()
    End Sub

    Sub seleccionar()
        'Al momento de seleccionar un registro obtenemos los datos de cada celda
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_IdTipobien = dtg_Listado.ActiveRow.Cells(4).Value.ToString
                VP_Tipobien = dtg_Listado.ActiveRow.Cells(5).Value.ToString
                VP_Idmodelo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_Modelo = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                VP_Idmarca = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                VP_Marca = dtg_Listado.ActiveRow.Cells(3).Value.ToString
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

    Private Sub btnnuevo_modelo_Click(sender As Object, e As EventArgs) Handles btnnuevo_modelo.Click
        Dim f As New FrmModelo
        f.ShowDialog()
        Consultar()
    End Sub
End Class