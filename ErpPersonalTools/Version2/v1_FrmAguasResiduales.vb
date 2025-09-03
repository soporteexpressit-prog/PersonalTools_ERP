Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmAguasResiduales
    Public codigo As Integer = 0
    Public operacion As Integer = 0

    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Sub Mantenimiento()
        'Consultamos todas las areas
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Operacion = operacion
        obj.Cod = codigo
        obj.Codsede = cbxsede.Value
        obj.Descripcion = txtobservacion.Text
        obj.Fecha = dtfecha.Value.ToShortDateString
        obj.Tipo = cbxtipo.Text
        obj.Cantidad = txtcantidad.Text
        obj.Unidadmedida = cbxunidad.Text
        obj.Pesokg = txtpeso.Text
        obj.Guiaremision = txtnumguiaremision.Text
        obj.Guiatransportista = txtnumguiatransportista.Text
        obj.Placa = txtplacas.Text
        obj.Conductor = txtconductor.AccessibleDescription
        obj.Transporte = txttransporte.AccessibleDescription
        obj.Codarealugar = txtlugar.AccessibleDescription
        obj.Destino = txtdestino.AccessibleDescription
        obj.Constancia = txtconstancia.Text
        obj.Userresponsable = txtresponsable.AccessibleDescription
        obj.Userrealizado = FI_DniUsuario
        If (txtarchivo.Text.ToString.Length = 0) Then
            obj.Nombrearchivo = "NINGUNO"
            obj.SetArchivo(Nothing)
        Else
            obj.Nombrearchivo = txtarchivo.Text.ToString
            Dim pdfData As Byte() = File.ReadAllBytes(txtarchivo.Text)
            obj.SetArchivo(pdfData)
        End If


        Dim MensajeBgWk As String = ""

        MensajeBgWk = cn.Cn_MantenimientAguasResiduales(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            cancelar()
            Consultar()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            Mantenimiento()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Dim cn_fundo As New CnFundos


    Sub Colorear()
        'Primero validamos los datos y luego asignamos el formato de color segun la condición indicada
        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim estado As String = dtg_Listado.Rows(index).Cells(25).Value.ToString

                If (estado = "CON ADJUNTO") Then
                    Dim i As Integer = 25
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor2 = Color.Green
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor2 = Color.Green
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True


                Else
                    Dim i As Integer = 25
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor2 = Color.Red
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor2 = Color.Red
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True


                End If


            Next


        End If
    End Sub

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

            e.Result = cn_fundo.Cn_ConsultarAguasResiduales(dtfecha1.Value, dtfecha2.Value, FI_RucEmpresa)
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

            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub

    Sub ListarSede()
        Dim cn_areas As New CnAreas
        ToolStrip1.Enabled = True
        Dim obj As New CoAreas
        obj.Ruc = FI_RucEmpresa

        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarSedes(obj)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Sede"
        With cbxsede
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        dtfecha.Value = Now.Date
        dtfecha1.Value = Now.Date
        dtfecha2.Value = Now.Date

        'Al iniciar el formulario cargamos todos los elementos
        cbxtipo.SelectedIndex = 0
        cbxunidad.SelectedIndex = 0
        basicas.Formato_Tablas_Grid(dtg_Listado)
        ListarSede()
        Consultar()
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        nuevo()
    End Sub
    Sub nuevo()
        operacion = 0
        ToolStrip1.Enabled = False
        panel.Visible = True

        dtfecha.Value = Now.Date
        cbxtipo.SelectedIndex = 0
        txtobservacion.Clear()
        cbxunidad.SelectedIndex = 0
        txtcantidad.Clear()
        txtpeso.Clear()
        txtlugar.Clear()
        txtlugar.AccessibleDescription = ""
        txtdestino.Clear()
        txtdestino.AccessibleDescription = ""
        txtconstancia.Clear()
        txtnumguiaremision.Clear()
        txtnumguiatransportista.Clear()
        txtplacas.Clear()
        txtconductor.Clear()
        txtconductor.AccessibleDescription = ""
        txttransporte.Clear()
        txttransporte.AccessibleDescription = ""
        txtresponsable.Clear()
        txtresponsable.AccessibleDescription = ""
        txtarchivo.Clear()
    End Sub
    Sub editar()
        dtg_Listado.Enabled = False
        operacion = 1
        ToolStrip1.Enabled = False
        panel.Visible = True
        seleccionar()
    End Sub
    Sub cancelar()
        dtg_Listado.Enabled = True
        operacion = 0
        ToolStrip1.Enabled = True
        panel.Visible = False
    End Sub
    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        editar()
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        cancelar()
    End Sub

    Private Sub dtgtmp1_InitializeLayout_1(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            'With e.Layout.Override
            '    '.AllowAddNew = AllowAddNew.No
            '    '.AllowDelete = Infragistics.Win.DefaultableBoolean.False
            '    '.AllowUpdate = Infragistics.Win.DefaultableBoolean.False
            '    '.ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
            '    .CellClickAction =CellClickAction.CellSelect
            'End With
            With e.Layout.Bands(0)
                .Columns(10).Hidden = True
                .Columns(12).Hidden = True
                .Columns(14).Hidden = True
                .Columns(16).Hidden = True
                .Columns(19).Hidden = True
                .Columns(21).Hidden = True

                .Columns(3).Format = "#,#,0.000"
                .Columns(3).CellAppearance.TextHAlign = HAlign.Right
                .Columns(5).Format = "#,#,0.000"
                .Columns(5).CellAppearance.TextHAlign = HAlign.Right

                .Columns(25).Header.VisiblePosition = 1
                .Columns(26).Hidden = True
                .Columns("btnver").Header.Caption = "Ver Documentos"
                .Columns("btnver").Width = 80
                .Columns("btnver").Style = UltraWinGrid.ColumnStyle.Button
                .Columns("btnver").CellButtonAppearance.Image = My.Resources.impresora_distrinort
                .Columns("btnver").ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                .Columns("btnver").Header.VisiblePosition = 2
                .Columns(28).Hidden = True
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)

            basicas.SumarTotales_Formato(dtg_Listado, e, 3)
            basicas.SumarTotales_Formato(dtg_Listado, e, 5)

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                With dtg_Listado
                    codigo = .ActiveRow.Cells(0).Value.ToString
                    dtfecha.Value = .ActiveRow.Cells(1).Value.ToString
                    cbxtipo.Text = .ActiveRow.Cells(2).Value.ToString
                    txtcantidad.Text = .ActiveRow.Cells(3).Value.ToString
                    cbxunidad.Text = .ActiveRow.Cells(4).Value.ToString
                    txtpeso.Text = .ActiveRow.Cells(5).Value.ToString
                    txtobservacion.Text = .ActiveRow.Cells(6).Value.ToString
                    txtnumguiaremision.Text = .ActiveRow.Cells(7).Value.ToString
                    txtnumguiatransportista.Text = .ActiveRow.Cells(8).Value.ToString
                    txtplacas.Text = .ActiveRow.Cells(9).Value.ToString
                    txtconductor.AccessibleDescription = .ActiveRow.Cells(10).Value.ToString
                    txtconductor.Text = .ActiveRow.Cells(11).Value.ToString
                    txttransporte.AccessibleDescription = .ActiveRow.Cells(12).Value.ToString
                    txttransporte.Text = .ActiveRow.Cells(13).Value.ToString
                    txtlugar.AccessibleDescription = .ActiveRow.Cells(14).Value.ToString
                    txtlugar.Text = .ActiveRow.Cells(15).Value.ToString
                    txtdestino.AccessibleDescription = .ActiveRow.Cells(16).Value.ToString
                    txtdestino.Text = .ActiveRow.Cells(17).Value.ToString
                    txtconstancia.Text = .ActiveRow.Cells(18).Value.ToString
                    txtresponsable.AccessibleDescription = .ActiveRow.Cells(19).Value.ToString
                    txtresponsable.Text = .ActiveRow.Cells(20).Value.ToString
                    txtarchivo.Text = .ActiveRow.Cells(28).Value.ToString
                    cbxsede.Value = .ActiveRow.Cells(29).Value.ToString
                End With

            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub Dtg_Listado_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtg_Listado.ClickCellButton
        Try
            With dtg_Listado

                If (e.Cell.Column.Key = "btnver") Then

                    If (.ActiveRow.Cells(25).Value.ToString = "SIN ADJUNTO") Then
                        msj_advert("EL REGISTRO NO TIENE DOCUMENTO EN ADJUNTO")
                        Return
                    Else


                        Dim pdfData As Byte() = DirectCast(.ActiveRow.Cells(26).Value, Byte())
                        If pdfData IsNot Nothing AndAlso pdfData.Length > 0 Then
                            Dim tempFilePath As String = "documento.pdf" ' Cambia esto al nombre y ruta temporal deseada

                            File.WriteAllBytes(tempFilePath, pdfData)
                            Process.Start(tempFilePath) ' Abre el archivo PDF con la aplicación predeterminada
                        Else
                            MessageBox.Show("No se encontró el archivo PDF en la base de datos.")
                        End If
                    End If
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        Dim f As New FrmBusquedaLugaresTrabajo
        f.ShowDialog()
        If (VP_LugarTrabajo.Length = 0) Then
            msj_advert("Seleccione un Lugar")
        Else
            txtlugar.Text = VP_LugarTrabajo
            txtlugar.AccessibleDescription = VP_IdLugar
        End If
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        Dim f As New FrmBuscarEmpresas
        f.ShowDialog()
        If (VP_Empresa.Length = 0) Then
            msj_advert("Seleccione una Empresa")
        Else
            txtdestino.Text = VP_Empresa
            txtdestino.AccessibleDescription = VP_RucEmpresa
        End If
    End Sub
    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        Dim F As New v1_FrmBusquedaPersonas
        F.cargo = "CONDUCTOR"
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            txtconductor.Text = VP_Responsable
            txtconductor.AccessibleDescription = VP_DniResponsable
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""
    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Dim F As New v1_FrmBusquedaPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            txtresponsable.Text = VP_Responsable
            txtresponsable.AccessibleDescription = VP_DniResponsable
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim f As New FrmBuscarEmpresas
        f.ShowDialog()
        If (VP_Empresa.Length = 0) Then
            msj_advert("Seleccione una Empresa")
        Else
            txttransporte.Text = VP_Empresa
            txttransporte.AccessibleDescription = VP_RucEmpresa
        End If
    End Sub

    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim openFileDialog As New OpenFileDialog()

        openFileDialog.Filter = "Archivos PDF|*.pdf|Todos los archivos|*.*"
        openFileDialog.Title = "Selecciona un archivo PDF"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Dim selectedFilePath As String = openFileDialog.FileName
            txtarchivo.Text = selectedFilePath
        End If
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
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
End Class
