
Imports System.Data
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmItem
    Dim cn_item As New CnItem
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer = 0
    Dim codtipbien As Integer = 0
    Public codigo As Integer = 0
    Dim vista As New DataView

    Private Sub FrmMarcas_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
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
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) Then
                If (cbxcategoria.Value Is Nothing) Then
                    msj_advert("Seleccione una Categoría")
                    Return
                End If
                If (VP_IdTipobien = 0) Then
                    msj_advert("Seleccione un Tipo de Item")
                    Return
                End If
                If (VP_Idmarca = 0) Then
                    msj_advert("Seleccione una Marca")
                    Return
                End If
                If (VP_Idmodelo = 0) Then
                    msj_advert("Seleccione un Modelo")
                    Return
                End If
                If (txtdescripcion.Text.Length = 0) Then
                    txtdescripcion.Focus()
                    msj_advert("Descripción no Válida")
                    Return
                End If
                If (txtobservación.Text.Length = 0) Then
                    txtobservación.Focus()
                    msj_advert("Observación no Válida")
                    Return
                End If
                If (txtcolor.Text.Length = 0) Then
                    txtcolor.Focus()
                    msj_advert("Color no Válido")
                    Return
                End If
                If (txtserie.Text.Length = 0) Then
                    txtserie.Focus()
                    msj_advert("Serie no Válido")
                    Return
                End If
                If (txtcodigo_barras.Text.Length = 0) Then
                    txtcodigo_barras.Focus()
                    msj_advert("Código de Barras no Válido")
                    Return
                End If
                If (txtnum_compra.Text.Length = 0) Then
                    txtnum_compra.Focus()
                    msj_advert("N° Orden de Compra no Válido")
                    Return
                End If
                If (txtcosto.Text.Length = 0) Then
                    txtcosto.Focus()
                    msj_advert("Costo Unitario no Válido")
                    Return
                End If
                If (txtcaracteristicas.Text.Length = 0) Then
                    txtcaracteristicas.Focus()
                    msj_advert("Característica no Válida")
                    Return
                End If
                'If (ruta_origen.Length = 0) Then
                '    msj_advert("Seleccione Una Imagen")
                '    Return
                'End If
            End If

            If Not BackgroundWorker2.IsBusy Then
                estado = IIf(cbxestado.SelectedIndex = 0, "S", "N")
                codigo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                If (codigo = 0) Then
                    Obtener_UltimoCodigo()
                End If
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Dim estado As String = ""
    Dim ultimo_codigo As String = ""
    Sub Obtener_UltimoCodigo()
        Try
            Dim obj As New CoItem
            ultimo_codigo = cn_item.Cn_ObtenerUltimoCodigoItem(obj)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoItem
            obj.Operacion = operacion
            obj.Codigo = codigo
            obj.Codcategorias = cbxcategoria.Value
            obj.Codmodelo = VP_Idmodelo
            obj.Descripcion = txtdescripcion.Text
            obj.Caracteristia = txtcaracteristicas.Text
            obj.Color = txtcolor.Text
            obj.Serie = txtserie.Text
            obj.Codigobarra_fabrica = txtcodigo_barras.Text
            obj.Codigobarra_inventario = txtcodigo_barras.Text
            obj.Fechaadquisicion = dtfecha_aquisicion.Value
            obj.Fechagarantia = dtfecha_garantia.Value
            obj.Fecharegistro = dtfecha_registro.Value
            obj.Urlfoto = "\\STORE-PE-1\sist_imagen\TI\Foto-" & ultimo_codigo & "-" & txtcodigo_barras.Text & ".jpg"
            obj.Numordencompra = txtnum_compra.Text
            obj.Observacion = txtobservación.Text
            obj.Estado = estado
            obj.Costocompradolar = CDec(txtcosto.Text)
            obj.Dni_usuario = FI_DniUsuario

            obj.Numfactura = txtfactura.Text
            obj.Rucproveedor_facturacion = txtrucproveedor.Text
            obj.Proveedor_facturacion = txtdatosproveedor.Text
            obj.Fecha_facturacion = dtfecha_facturacion.Value
            obj.FechaOrden = dtfecha_orden.Value
            MensajeBgWk = cn_item.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Coderror
            VP_NewSecund = codtipbien
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    If (ruta_foto_editar <> ruta_origen) Then
                        File.Copy(ruta_origen, $"\\STORE-PE-1\sist_imagen\TI\Foto-{ultimo_codigo}-{txtcodigo_barras.Text}.jpg", True)
                    End If
                    msj_ok(MensajeBgWk)
                    VP_Consular = True
                    Close()
                Else
                    VP_Consular = False
                    msj_advert(MensajeBgWk)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        txttipobien.Focus()
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txttipobien.Focus()
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Dim ruta_foto_editar As String = ""
    Sub ConsultarItems()
        Dim obj As New CoItem
        Dim cn As New CnItem
        obj.Codigo = codigo
        Dim tb As New DataTable
        tb = cn.Cn_Consultar_x_codigo(obj).Copy
        tb.TableName = "tmp"

        cbxcategoria.Value = tb.Rows(0)("CodCategoria").ToString()
        VP_IdTipobien = tb.Rows(0)("CodTipBien").ToString()
        VP_Tipobien = tb.Rows(0)("tipobien").ToString()
        txttipobien.Text = VP_Tipobien
        VP_Idmarca = tb.Rows(0)("CodMarca").ToString()
        VP_Marca = tb.Rows(0)("marca").ToString()
        txtmarca.Text = VP_Marca
        VP_Idmodelo = tb.Rows(0)("CodModelo").ToString()
        VP_Modelo = tb.Rows(0)("modelo").ToString()
        txtmodelo.Text = VP_Modelo
        txtcodigo.Text = tb.Rows(0)("CodItem").ToString()
        txtdescripcion.Text = tb.Rows(0)("Descripcion").ToString()
        txtcaracteristicas.Text = tb.Rows(0)("Caracteristicas").ToString()
        txtcolor.Text = tb.Rows(0)("Color").ToString()
        txtserie.Text = tb.Rows(0)("Serie").ToString()
        txtcodigo_barras.Text = tb.Rows(0)("CodigoBarrasFabrica").ToString()
        dtfecha_aquisicion.Value = tb.Rows(0)("FechaAdquisicion").ToString()
        dtfecha_garantia.Value = tb.Rows(0)("FechaGarantia").ToString()
        dtfecha_registro.Value = tb.Rows(0)("FechaRegistro").ToString()
        pic_imagen.ImageLocation = tb.Rows(0)("UrlFoto").ToString()
        ruta_origen = tb.Rows(0)("UrlFoto").ToString()
        ruta_foto_editar = tb.Rows(0)("UrlFoto").ToString()
        txtnum_compra.Text = tb.Rows(0)("NumOrdenCompra").ToString()
        txtobservación.Text = tb.Rows(0)("Observacion").ToString()
        cbxestado.SelectedIndex = IIf(tb.Rows(0)("Estado").ToString() = "S", 0, 1)
        txtcosto.Text = tb.Rows(0)("CostoCompraDolar").ToString()

        cbxcondicion.Text = tb.Rows(0)("ult_ondicion").ToString()
        cbxubicacion.Text = tb.Rows(0)("ult_ubicacion").ToString()
        cbxfundo.Text = tb.Rows(0)("ult_fundo").ToString()
        txtnombre_equipo.Text = tb.Rows(0)("ult_nombre_equipo").ToString()
        If (tb.Rows(0)("ult_fecha_movimiento").ToString().Length > 0) Then
            dtfecha_ult_movimiento.Value = tb.Rows(0)("ult_fecha_movimiento").ToString()
        End If

        txtfactura.Text = tb.Rows(0)("num_factura").ToString()
        txtrucproveedor.Text = tb.Rows(0)("ruc_proveedor_facturacion").ToString()
        txtdatosproveedor.Text = tb.Rows(0)("proveedor_facturacion").ToString()

        If (tb.Rows(0)("fecha_facturacion").ToString().Length > 0) Then
            dtfecha_facturacion.Value = tb.Rows(0)("fecha_facturacion").ToString()
        End If
        If (tb.Rows(0)("fecha_orden").ToString().Length > 0) Then
            dtfecha_orden.Value = tb.Rows(0)("fecha_orden").ToString()
        End If

        ultimo_codigo = codigo
    End Sub
    Sub ListarCondicion()
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarCondicion(obj).Copy
        With cbxcondicion
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
        End With
    End Sub
    Sub ListarFundos()
        Dim cn_fundo As New CnFundos
        Dim obj As New CoFundos With {
            .Descripcion = ""
        }
        Dim tb As New DataTable
        tb = cn_fundo.Cn_Consultar(obj)
        With cbxfundo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
        End With
    End Sub
    Sub ListarUbicacion()
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarUbicacion(obj).Copy
        With cbxubicacion
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
        End With
    End Sub
    Private Sub FrmItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            dtfecha_orden.Value = Now.Date
            ListarFundos()
            ListarCondicion()
            ListarUbicacion()
            ListarCategorias()
            If (codigo <> 0) Then
                operacion = 1
                ConsultarItems()
            Else
                cbxestado.SelectedIndex = 0
                cbxestado.Enabled = False
                dtfecha_facturacion.Value = Now().Date
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
        VP_Consular = False
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub

    Sub ListarCategorias()
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione una Categoría"
        With cbxcategoria
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Dim imagen As Boolean = False
    Dim ruta_origen As String = ""
    Sub Cargar_imagen()
        Try
            With OpenFileDialog1
                .Title = "Seleccionar la imagen del Prodsucto"
                .Filter = "Fotos (*.jpg; *.jpeg; *.png; *.bmp)|*.bmp; *.jpg; *.jpeg; *.pnp|Todos (*.*)|*.*"
                .CheckFileExists = True
                .CheckPathExists = True
            End With
            If (OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK) Then
                ruta_origen = OpenFileDialog1.FileName
                pic_imagen.ImageLocation = OpenFileDialog1.FileName
                txt_nombre_imagen.Text = OpenFileDialog1.SafeFileName
                imagen = True
            Else
                Me.pic_imagen.Image = Global.PersonalTools.My.Resources.Resources.sin_imagen
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Private Sub btn_imagen_Click(sender As Object, e As EventArgs) Handles btn_imagen.Click
        Cargar_imagen()
    End Sub

    Private Sub cbxcategoria_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxcategoria.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 290
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub abrir_buscador_modelos()
        Dim F As New FrmBusquedaModelos
        F.ShowDialog()
        txttipobien.Text = VP_Tipobien
        txtmodelo.Text = VP_Modelo
        txtmarca.Text = VP_Marca
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        abrir_buscador_modelos()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        abrir_buscador_modelos()
    End Sub

    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles PictureBox3.Click
        abrir_buscador_modelos()
    End Sub

    Private Sub btnlimpiar_seleccion_Click(sender As Object, e As EventArgs) Handles btnlimpiar_seleccion.Click
        Me.pic_imagen.Image = Global.PersonalTools.My.Resources.Resources.sin_imagen
    End Sub

    Private Sub txtcosto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcosto.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub txtcolor_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcolor.KeyPress
        basicas.ValidarLetras(e)
    End Sub

    Private Sub txtserie_TextChanged(sender As Object, e As EventArgs) Handles txtserie.TextChanged
        If (codigo = 0) Then
            txtdescripcion.Text = txttipobien.Text & " - " & txtmarca.Text & " - " & txtmodelo.Text & " Serie : " & txtserie.Text
        End If
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click_1(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        Try
            MensajeBgWk = ""
            If (codigo = 0) Then
                msj_advert("Primero Guarde el Item")
            Else
                MensajeBgWk = cn_item.Cn_ModificacionItem(codigo, cbxcondicion.SelectedValue, cbxfundo.SelectedValue, cbxubicacion.SelectedValue, txtnombre_equipo.Text, dtfecha_ult_movimiento.Value)
                VP_Consular = True
                msj_ok(MensajeBgWk)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class
