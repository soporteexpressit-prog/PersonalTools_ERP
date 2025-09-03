
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmAgentes

    Private cn_usuarios As New CnUsuarios
    Private cn_subareas As New CnSubAreas
    Private cn_cargos As New CnCargos
    Private MensajeBgWk As String = ""
    Private operacion As Integer
    Private codcargo As Integer = 0
    Private codsubarea As Integer = 0
    Private vista As New DataView
    Public tipo As String = "SISTEMA"



    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoUsuarios
        'obj.Descripcion = ""
        obj.Nombre = ""
        obj.Ape_pat = ""
        obj.Ape_mat = ""
        obj.Tipo = tipo
        dtg_Listado.DataSource = cn_usuarios.Cn_ConsultarAgentes(obj)
    End Sub
    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try

            Ptbx_Cargando.Visible = False
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    If VP_NewRegist Then
                        Close()
                    Else
                        Consultar()
                    End If
                Else
                    msj_advert(MensajeBgWk)

                End If
            End If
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
        'Cargamos todas las funciones
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
            basicas.Filtrar_Tabla(dtg_Listado, True)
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
                .Columns(0).CellClickAction = CellClickAction.CellSelect
                .Columns(0).Width = 100
                .Columns(0).Header.Caption = "Dni"
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = "Área"
                .Columns(2).Width = 180
                .Columns(3).Hidden = True
                .Columns(4).Header.Caption = "SubÁrea"
                .Columns(4).Width = 180
                .Columns(5).Hidden = True
                .Columns(6).Header.Caption = "Cargo"
                .Columns(6).Width = 180
                .Columns(7).Header.Caption = "Nombre"
                .Columns(7).Width = 110
                .Columns(8).Header.Caption = "Ape.Paterno"
                .Columns(8).Width = 110
                .Columns(9).Header.Caption = "Ape.Materno"
                .Columns(9).Width = 110
                .Columns(10).Header.Caption = "Estado"
                .Columns(10).Width = 100
                .Columns(11).Header.Caption = "Sede"
                .Columns(11).Width = 100
            End With
        End With
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btnverrecorrido.Click
        If dtg_Listado.Rows.Count > 0 Then
            If (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then

                Dim f As New v1_FrmRecorridoAgentes With {
                    .dniagente = dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString
                }
                f.lbltitulo.Text = "AGENTE : " & dtg_Listado.DisplayLayout.ActiveRow.Cells(7).Value.ToString & " " & dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString & " " & dtg_Listado.DisplayLayout.ActiveRow.Cells(9).Value.ToString
                f.ShowDialog()
            Else
                msj_advert("Seleccione un Registro")
            End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub
End Class