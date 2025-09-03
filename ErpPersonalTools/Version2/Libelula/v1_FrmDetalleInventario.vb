Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmDetalleInventario
    Public codinvent As Integer = 0
    Private coddet As Integer = 0

    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData

            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub


    Dim cn_fundo As New CnFundos


    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            ToolStrip1.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Dim tb_motupe As New DataTable
    Dim tb_olmos As New DataTable
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try

            e.Result = cn_fundo.Cn_ConsultarDetInventarioCorporativo(codinvent)
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            Ptbx_Cargando.Visible = False
            ToolStrip1.Enabled = True
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                msj_advert("Error al Cargar los Datos")
                ToolStrip1.Enabled = True
            Else
                dtg_Listado.DataSource = e.Result
                Colorear()
                ConsultarAgroquimicosFertilizantes()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Al iniciar el formulario cargamos todos los elementos
        cbxch4.SelectedIndex = 0
        cbxco2.SelectedIndex = 0
        cbxn2o.SelectedIndex = 0
        Consultar()

    End Sub
    Sub ConsultarAgroquimicosFertilizantes()

        Dim tb As New DataTable
        tb = cn_fundo.Cn_ConsultarDetInventarioCorporativo_FertilizantesAgroquimicos(codinvent).Copy
        tb.TableName = "tmp"

        If (tb.Rows.Count = 0) Then
            lbla1.Text = "0.00"
            lbla2.Text = "0.00"
            lblb1.Text = "0.00"
            lblb2.Text = "0.00"
            lblc1.Text = "0.00"
            lblc2.Text = "0.00"
            lblhcp1.Text = "0.00"
            lblhcp2.Text = "0.00"

            lbld1.Text = "0.00"
            lble1.Text = "0.00"
            lblf1.Text = "0.00"
            lblg1.Text = "0.00"
            lbltn20.Text = "0.00"
            lblh1.Text = "0.00"
            lblh2.Text = "0.00"
            lbli1.Text = "0.00"
            lbli2.Text = "0.00"
            lblj1.Text = "0.00"
            lblj2.Text = "0.00"
            lblk1.Text = "0.00"
            lblk2.Text = "0.00"
            lbll1.Text = "0.00"
            lbll2.Text = "0.00"
            lblm1.Text = "0.00"
            lblm2.Text = "0.00"
            lbln1.Text = "0.00"
            lbln2.Text = "0.00"
            lblo1.Text = "0.00"
            lblo2.Text = "0.00"
            lblp1.Text = "0.00"
            lblp2.Text = "0.00"
            lblq1.Text = "0.00"
            lblq2.Text = "0.00"
            lblr1.Text = "0.00"
            lblr2.Text = "0.00"
            lbls1.Text = "0.00"
            lbls2.Text = "0.00"
        Else
            lbla1.Text = tb.Rows(0)("a1").ToString()
            lbla2.Text = tb.Rows(0)("a2").ToString()
            lblb1.Text = tb.Rows(0)("b1").ToString()
            lblb2.Text = tb.Rows(0)("b2").ToString()
            lblc1.Text = tb.Rows(0)("c1").ToString()
            lblc2.Text = tb.Rows(0)("c2").ToString()
            lblhcp1.Text = tb.Rows(0)("hcp1").ToString()
            lblhcp2.Text = tb.Rows(0)("hcp2").ToString()

            lbld1.Text = tb.Rows(0)("d1").ToString()
            lble1.Text = tb.Rows(0)("e1").ToString()
            lblf1.Text = tb.Rows(0)("f1").ToString()
            lblg1.Text = tb.Rows(0)("g1").ToString()
            lbltn20.Text = tb.Rows(0)("tn2o1").ToString()
            lblh1.Text = tb.Rows(0)("h1").ToString()
            lblh2.Text = tb.Rows(0)("h2").ToString()
            lbli1.Text = tb.Rows(0)("i1").ToString()

            lbli2.Text = tb.Rows(0)("i2").ToString()
            lblj1.Text = tb.Rows(0)("j1").ToString()
            lblj2.Text = tb.Rows(0)("j2").ToString()
            lblk1.Text = tb.Rows(0)("k1").ToString()
            lblk2.Text = tb.Rows(0)("k2").ToString()
            lbll1.Text = tb.Rows(0)("l1").ToString()
            lbll2.Text = tb.Rows(0)("l2").ToString()
            lblm1.Text = tb.Rows(0)("m1").ToString()

            lblm2.Text = tb.Rows(0)("m2").ToString()
            lbln1.Text = tb.Rows(0)("n1").ToString()
            lbln2.Text = tb.Rows(0)("n2").ToString()
            lblo1.Text = tb.Rows(0)("o1").ToString()

            lblo2.Text = tb.Rows(0)("o2").ToString()
            lblp1.Text = tb.Rows(0)("p1").ToString()
            lblp2.Text = tb.Rows(0)("p2").ToString()
            lblq1.Text = tb.Rows(0)("q1").ToString()
            lblq2.Text = tb.Rows(0)("q2").ToString()

            lblr1.Text = tb.Rows(0)("r1").ToString()
            lblr2.Text = tb.Rows(0)("r2").ToString()
            lbls1.Text = tb.Rows(0)("s1").ToString()
            lbls2.Text = tb.Rows(0)("s2").ToString()
        End If

    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub


    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                With dtg_Listado
                    coddet = .ActiveRow.Cells(0).Value.ToString
                    txtalcance1.Text = .ActiveRow.Cells(1).Value.ToString
                    txtalcance2.Text = .ActiveRow.Cells(2).Value.ToString
                    txtalcance3.Text = .ActiveRow.Cells(3).Value.ToString
                    txtunidadmedida.Text = .ActiveRow.Cells(4).Value.ToString
                    txtvalor.Text = .ActiveRow.Cells(5).Value.ToString

                    cbxco2.Text = CInt(IIf(.ActiveRow.Cells(32).Value.ToString.Length = 0, 0, .ActiveRow.Cells(32).Value.ToString))
                    cbxch4.Text = CInt(IIf(.ActiveRow.Cells(33).Value.ToString.Length = 0, 0, .ActiveRow.Cells(33).Value.ToString))
                    cbxn2o.Text = CInt(IIf(.ActiveRow.Cells(34).Value.ToString.Length = 0, 0, .ActiveRow.Cells(34).Value.ToString))
                End With
                panel_update.Visible = True
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            Dim i As Integer = 5
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1

                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Khaki
                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.Black
                dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True
                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Khaki
                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.Black
                dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True
                dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Khaki
                dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.Black
            Next
        End If
    End Sub

    Sub Mantenimiento_Update()
        Try
            Dim obj As New CoAreas
            Dim cn As New CnAreas
            obj.Cod = coddet
            obj.Valor = txtvalor.Text
            obj.Tear_co2 = cbxco2.Text
            obj.Tear_ch4 = cbxch4.Text
            obj.Tear_n2o = cbxn2o.Text
            Dim MensajeBgWk As String = ""
            MensajeBgWk = cn.Cn_UpdateInventarioCorporativo(obj)
            VP_NewCod = obj.Codreturn
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
                panel_update.Visible = False
                Consultar()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        seleccionar()
    End Sub

    Private Sub btncancelar_hist_Click(sender As Object, e As EventArgs) Handles btncancelar_hist.Click
        panel_update.Visible = False
    End Sub

    Private Sub btnguardar_hist_Click(sender As Object, e As EventArgs) Handles btnguardar_hist.Click
        Mantenimiento_Update()
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout
                .UseFixedHeaders = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                    .CellClickAction = CellClickAction.CellSelect
                End With
                With .Bands(0)
                    .Columns(0).Hidden = True
                    .Columns(2).Width = 350
                    .Columns(3).Width = 350
                    .Columns(4).Width = 150
                    'For i = 6 To 18
                    '    .Columns(i).Hidden = True
                    'Next
                    'For i = 22 To 30
                    '    .Columns(i).Hidden = True
                    'Next
                    For i = 0 To 5
                        .Columns(i).Header.Fixed = True
                    Next
                    For x = 5 To 34
                        .Columns(x).CellAppearance.TextHAlign = HAlign.Center
                    Next

                    .Columns("tear_co2").Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Integer
                    .Columns("tear_ch4").Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Integer
                    .Columns("tear_n2o").Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Integer
                End With
            End With
            basicas.Totales_Formato(dtg_Listado, e, 1)
            For i = 6 To 34
                basicas.SumarTotales_Formato(dtg_Listado, e, i)
            Next
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub ckalcance1_CheckedChanged(sender As Object, e As EventArgs) Handles ckalcance1.CheckedChanged, ckalcance2.CheckedChanged
        If (dtg_Listado.Rows.Count > 0) Then
            With dtg_Listado.DisplayLayout
                With .Bands(0)
                    .Columns(1).Hidden = ckalcance1.Checked
                    .Columns(2).Hidden = ckalcance2.Checked
                End With
            End With

            With dtg_Listado.DisplayLayout
                With .Bands(0)
                    'For i = 6 To 18
                    '    .Columns(i).Hidden = True
                    'Next
                    'For i = 22 To 30
                    '    .Columns(i).Hidden = True
                    'Next
                End With
            End With
        End If
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        Consultar()
    End Sub
End Class
