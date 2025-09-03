
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmCosechadoresReportados
    Dim cn_modelo As New CnModelos
    Dim MensajeBgWk As String = ""
    Dim vista As New DataView

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            cbxmotivo.SelectedIndex = 0
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim tb As New DataTable

        tb = cn_modelo.Cn_ConsultarCosechadoresReportados()
        tb.TableName = "tmp"
        Dim v As New DataView
        v.Table = tb
        v.RowFilter = String.Format("cultivo='{0}'", VG_Cultivo)
        dtg_Listado.DataSource = v.ToTable
        Colorear()
    End Sub
    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim estado As String = dtg_Listado.Rows(index).Cells(0).Value.ToString
                If (estado = "BLOQUEADO") Then
                    Dim i As Integer = 0
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red

                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White

                ElseIf (estado = "ACTIVO") Then

                    Dim i As Integer = 0
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green

                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                ElseIf (estado = "REPORTADO") Then

                    Dim i As Integer = 0

                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.DarkOrange


                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                Else

                    Dim i As Integer = 0
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Maroon
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Maroon
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Maroon

                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White

                End If
            Next
        End If
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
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


                    '.Columns(0).Hidden = True
                    '.Columns(1).Width = 100
                    '.Columns(2).Width = 150
                    '.Columns(3).Width = 100
                    '.Columns(4).Width = 500
                    '.Columns(5).Width = 100
                    '.Columns(6).Width = 130
                    '.Columns(7).Width = 130
                    '.Columns(8).Width = 100
                    '.Columns(9).Width = 200
                    '.Columns(10).Width = 100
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
        Close()
    End Sub

    Private Sub ckactbusqueda_CheckedChanged_1(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub CheckBoxX1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxX1.CheckedChanged
        If (CheckBoxX1.Checked) Then
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = False
        Else
            dtg_Listado.DisplayLayout.ViewStyleBand = Infragistics.Win.UltraWinGrid.ViewStyleBand.OutlookGroupBy
            dtg_Listado.DisplayLayout.GroupByBox.Hidden = True
        End If
    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs)
        basicas.ValidarNumerosDecimales(e)
    End Sub
    Private dni As String

    Sub CargarEstados(estado As String)
        cbxestado.Items.Clear()
        ' Lista de nombres de colores
        Dim colores As String()

        If (estado = "REPORTADO") Then
            colores = {"CAPACITACIÓN", "BLOQUEADO"}
        Else
            colores = {"BLOQUEADO"}
        End If

        ' Agregar elementos al ComboBox
        cbxestado.Items.AddRange(colores)
        cbxestado.SelectedIndex = 0
    End Sub

    Private Sub dtg_Listado_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles dtg_Listado.DoubleClickCell
        Try
            If (dtg_Listado.Rows.Count > 0) AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length > 0) Then
                ToolStrip1.Enabled = False
                dtg_Listado.Enabled = False
                panel_update.Visible = True
                dni = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                CargarEstados(dtg_Listado.ActiveRow.Cells(0).Value.ToString)
                cbxestado.Text = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btnguardar_anulacion_Click(sender As Object, e As EventArgs) Handles btnguardar_hist.Click
        Try
            MensajeBgWk = ""
            Dim obj As New CoModelo With {
                .Dni = dni,
                .Dniuser = FI_DniUsuario,
                .Estado = cbxestado.Text,
                .Comentario = cbxmotivo.Text
            }
            MensajeBgWk = cn_modelo.Cn_ActualizacioCosechadorReportados(obj)
            VP_NewCod = obj.Codreturn
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
                panel_update.Visible = False
                dtg_Listado.Enabled = True
                ToolStrip1.Enabled = True
                Consultar()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncancelar_anulacion_Click(sender As Object, e As EventArgs) Handles btncancelar_hist.Click
        dtg_Listado.Enabled = True
        panel_update.Visible = False

        ToolStrip1.Enabled = True
    End Sub

    Private Sub btnverimagen_Click(sender As Object, e As EventArgs) Handles btnverimagen.Click
        Consultar()
    End Sub

    Private Sub cbxestado_SelectionChangeCommitted(sender As Object, e As EventArgs) Handles cbxestado.SelectionChangeCommitted
        If (cbxestado.Text = "BLOQUEADO") Then
            cbxmotivo.Enabled = True
        Else
            cbxmotivo.Enabled = False
        End If
    End Sub

    Private Sub cbxestado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxestado.SelectedIndexChanged
        If (cbxestado.Text = "BLOQUEADO") Then
            cbxmotivo.Enabled = True
        Else
            cbxmotivo.Enabled = False
        End If
    End Sub
End Class