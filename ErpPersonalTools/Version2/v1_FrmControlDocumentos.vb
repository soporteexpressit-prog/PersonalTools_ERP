Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmControlDocumentos
    Public codigo As Integer = 0
    Public operacion As Integer = 0


    Dim cn_fundo As New CnFundos


    Sub Colorear()

        If (dtg_Listado.Rows.Count > 0) Then
            For index As Integer = 0 To dtg_Listado.Rows.Count - 1
                Dim estado As String = dtg_Listado.Rows(index).Cells(1).Value.ToString

                If (estado = "RECHAZADO") Then
                    Dim i As Integer = 1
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

                ElseIf (estado = "PENDIENTE") Then
                    Dim i As Integer = 1
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).Appearance.BackColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).Appearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).Appearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.BackColor2 = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).SelectedAppearance.FontData.Bold = DefaultableBoolean.True

                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.BackColor2 = Color.DarkOrange
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.ForeColor = Color.White
                    dtg_Listado.Rows(index).Cells(i).ActiveAppearance.FontData.Bold = DefaultableBoolean.True

                Else
                    Dim i As Integer = 1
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
                End If
            Next
        End If
    End Sub
    Private ftodos As Integer
    Sub Consultar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            ToolStrip1.Enabled = False
            ftodos = IIf(cktodos.Checked, 0, 1)
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Dim tb_motupe As New DataTable
    Dim tb_olmos As New DataTable
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try

            e.Result = cn_fundo.Cn_ConsultarDocumentos(dtfecha1.Value, dtfecha2.Value, FI_RucEmpresa, FI_DniUsuario, ftodos)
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

    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.WindowState = FormWindowState.Maximized
        dtfecha1.Value = Now.Date
        dtfecha2.Value = Now.Date

        basicas.Formato_Tablas_Grid(dtg_Listado)

        Consultar()
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        seleccionar(False)
    End Sub

    Private Sub dtgtmp1_InitializeLayout_1(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ExtendLastColumn
            dtg_Listado.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)

            'With e.Layout.Override
            '    '.AllowAddNew = AllowAddNew.No
            '    '.AllowDelete = Infragistics.Win.DefaultableBoolean.False
            '    '.AllowUpdate = Infragistics.Win.DefaultableBoolean.False
            '    '.ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
            '    .CellClickAction =CellClickAction.CellSelect
            'End With
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 110
                .Columns(2).Width = 200
                .Columns(3).Width = 100
                .Columns(4).Hidden = True
                .Columns(11).Hidden = True
                .Columns(13).Hidden = True
                .Columns(14).Hidden = True
                .Columns(16).Hidden = True
                .Columns(18).Hidden = True
                .Columns(19).Hidden = True

                .Columns("numversion").Header.Caption = "N° Versión"
                .Columns("numversion").Header.VisiblePosition = 9
                .Columns("tipo_acceso").Header.Caption = "Tipo Acceso"
                .Columns("codigo_interno").Header.Caption = "Código Interno"
                .Columns("codigo_interno").Header.VisiblePosition = 10
                '.Columns(3).Format = "#,#,0.000"
                '.Columns(3).CellAppearance.TextHAlign = HAlign.Right
                '.Columns(5).Format = "#,#,0.000"
                '.Columns(5).CellAppearance.TextHAlign = HAlign.Right

                '.Columns(25).Header.VisiblePosition = 1
                '.Columns(26).Hidden = True
                '.Columns("btnver").Header.Caption = "Ver Documentos"
                '.Columns("btnver").Width = 80
                '.Columns("btnver").Style = UltraWinGrid.ColumnStyle.Button
                '.Columns("btnver").CellButtonAppearance.Image = My.Resources.impresora_distrinort
                '.Columns("btnver").ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                '.Columns("btnver").Header.VisiblePosition = 2
                '.Columns(28).Hidden = True
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub seleccionar(new_version As Boolean)
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then

                With dtg_Listado
                    codigo = .ActiveRow.Cells(0).Value.ToString

                    If (new_version) Then
                        If (.ActiveRow.Cells(1).Value.ToString = "APROBADO") Then
                            Dim f As New v1_FrmRegDocumento
                            f.new_version = new_version
                            f.btnguardar.Enabled = True
                            f.panel_info.Enabled = True
                            f.operacion = 0
                            f.codigo = codigo
                            f.ShowDialog()
                        Else
                            msj_advert("Solo se puede crear una nueva versión de un Documento Aprobado")
                        End If
                    Else
                        Dim f As New v1_FrmRegDocumento
                        f.new_version = new_version
                        If (.ActiveRow.Cells(1).Value.ToString = "RECHAZADO" OrElse .ActiveRow.Cells(1).Value.ToString = "APROBADO") Then
                            f.btnguardar.Enabled = False
                            f.panel_info.Enabled = False
                        Else
                            f.btnguardar.Enabled = True
                            f.panel_info.Enabled = True
                        End If
                        f.operacion = 1
                        f.codigo = codigo
                        f.ShowDialog()
                    End If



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

    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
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

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                With dtg_Listado
                    Dim extension As String = .ActiveRow.Cells("Extensión").Value.ToString
                    Dim archivo As Byte() = DirectCast(.ActiveRow.Cells("archivo").Value, Byte())
                    Dim f As New v1_FrmVisroDocumento With {
                        .exstension = extension,
                        .archivo = archivo
                    }
                    f.ShowDialog()
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                With dtg_Listado
                    If (.ActiveRow.Cells("Estado_Descarga").Value.ToString = "DESCARGAR") Then
                        Dim extension As String = .ActiveRow.Cells("Extensión").Value.ToString
                        Dim titulo As String = .ActiveRow.Cells("Titulo").Value.ToString
                        Dim archivo As Byte() = DirectCast(.ActiveRow.Cells("archivo").Value, Byte())
                        If archivo IsNot Nothing AndAlso archivo.Length > 0 Then
                            Dim descargasDirectory As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                            Dim fileName As String = titulo & extension
                            Dim filePath As String = Path.Combine(descargasDirectory, fileName)
                            File.WriteAllBytes(filePath, archivo)
                            MessageBox.Show("Archivo guardado en la carpeta de documentos: " & filePath)

                            ' Abrir la carpeta de descargas
                            Process.Start("explorer.exe", "/select,""" & filePath & """")
                        Else
                            MessageBox.Show("No se encontró el archivo en la base de datos.")
                        End If
                    Else
                        MessageBox.Show("No tiene acceso para descargar el archivo.")
                    End If
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                With dtg_Listado
                    codigo = .ActiveRow.Cells(0).Value.ToString
                    Dim tb As New DataTable With {
                        .TableName = "tmp"
                    }
                    Dim cn_item As New CnItem
                    tb = cn_item.Cn_v1_SeguimientoAprobaciones(codigo)
                    If (tb.Rows.Count = 0) Then
                        msj_advert("El Documento no tiene Flujo de Aprobación")
                        Return
                    End If

                    If (.ActiveRow.Cells(1).Value.ToString = "RECHAZADO") Then
                        msj_error("El Documento se encuentra RECHAZADO")
                        Return
                    End If
                    If (.ActiveRow.Cells(1).Value.ToString = "APROBADO") Then
                        msj_advert("El Documento se encuentra APROBADO")
                        Return
                    End If


                    If (.ActiveRow.Cells("ultuser").Value.ToString = FI_DniUsuario) Then
                        Dim extension As String = .ActiveRow.Cells("Extensión").Value.ToString
                        Dim archivo As Byte() = DirectCast(.ActiveRow.Cells("archivo").Value, Byte())
                        Dim f As New v1_FrmAprobacionDocumento
                        f.txttitulo.Text = .ActiveRow.Cells("Titulo").Value.ToString
                        f.txtdescripcion1.Text = .ActiveRow.Cells("Descripción").Value.ToString
                        f.tipodocumento = .ActiveRow.Cells("Tipo Documento").Value.ToString
                        f.codigointerno = .ActiveRow.Cells("codigo_interno").Value.ToString
                        f.correo = .ActiveRow.Cells("Correo").Value.ToString
                        f.exstension = extension
                        f.archivo = archivo
                        f.operacion = 1
                        f.codigo = codigo
                        f.ShowDialog()
                        Consultar()
                    Else
                        msj_advert("Sin Acceso al Flujo de Aprobación")
                    End If
                End With
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub NUEVOToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NUEVOToolStripMenuItem.Click
        Dim f As New v1_FrmRegDocumento
        f.ShowDialog()
        Consultar()
    End Sub

    Private Sub NUEVAVERSIÓNToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NUEVAVERSIÓNToolStripMenuItem.Click
        seleccionar(True)
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles btnseguimientoaprobaciones.Click
        Try
            If dtg_Listado.Rows.Count > 0 Then
                If (dtg_Listado.DisplayLayout.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    With dtg_Listado
                        codigo = .ActiveRow.Cells(0).Value.ToString

                        Dim tb As New DataTable With {
                            .TableName = "tmp"
                        }
                        Dim cn_item As New CnItem
                        tb = cn_item.Cn_v1_SeguimientoAprobaciones(codigo)
                        If (tb.Rows.Count = 0) Then
                            msj_advert("El Documento no tiene Flujo de Aprobación")
                        Else
                            Dim f As New v1_FrmSeguimientoAprobaciones With {
                                .tabla = tb
                            }
                            f.ShowDialog()
                        End If

                    End With
                End If
            Else
                msj_advert("Seleccione un Registro")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class
