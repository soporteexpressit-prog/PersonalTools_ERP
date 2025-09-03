
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FItem_Inventario
    Dim cn_item As New CnItem
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer = 0
    Dim codtipbien As Integer = 0
    Public codigo As Integer = 0
    Dim vista As New DataView


    Sub Mantenimiento()
        Try
            If operacion <> 1 AndAlso operacion <> 2 OrElse txtcodigo.Text <> "" AndAlso txtcodigo.Text.Length <> 0 Then
                If operacion = 0 OrElse operacion = 1 Then
                    If cbxcategoria.Value Is Nothing Then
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

                    If (txtcodigo_barras.Text.Length = 0) Then
                        txtcodigo_barras.Focus()
                        msj_advert("Código de Barras no Válido")
                        Return
                    End If

                    If (txtcaracteristicas.Text.Length = 0) Then
                        txtcaracteristicas.Focus()
                        msj_advert("Característica no Válida")
                        Return
                    End If
                End If

                If Not BackgroundWorker2.IsBusy Then
                    estado = IIf(cbxestado.SelectedIndex = 0, "S", "N")
                    codigo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                    If (codigo = 0) Then
                        Obtener_UltimoCodigo()
                    End If
                    BackgroundWorker2.RunWorkerAsync()
                End If
            Else
                msj_advert("Seleccione un Registro")
                Return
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
            obj.Color = ""
            obj.Serie = ""
            obj.Codigobarra_fabrica = txtcodigo_barras.Text
            obj.Codigobarra_inventario = txtcodigo_barras.Text
            obj.Fechaadquisicion = Now.Date
            obj.Fechagarantia = Now.Date
            obj.Fecharegistro = Now.Date
            obj.Urlfoto = "\\STORE-PE-1\sist_imagen\TI\Foto-" & ultimo_codigo & "-" & txtcodigo_barras.Text & ".jpg"
            obj.Numordencompra = ""
            obj.Observacion = txtobservación.Text
            obj.Estado = estado
            obj.Costocompradolar = 0
            obj.Dni_usuario = FI_DniUsuario

            obj.Numfactura = ""
            obj.Rucproveedor_facturacion = ""
            obj.Proveedor_facturacion = ""
            obj.Fecha_facturacion = Now.Date
            obj.FechaOrden = Now.Date
            obj.Codpresentacion = cbxpresentacion.Value
            MensajeBgWk = cn_item.Cn_MantenimientoItemInventario(obj)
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

        txtcodigo_barras.Text = tb.Rows(0)("CodigoBarrasFabrica").ToString()

        ruta_origen = tb.Rows(0)("UrlFoto").ToString()
        ruta_foto_editar = tb.Rows(0)("UrlFoto").ToString()

        txtobservación.Text = tb.Rows(0)("Observacion").ToString()
        cbxestado.SelectedIndex = IIf(tb.Rows(0)("Estado").ToString() = "S", 0, 1)


        ultimo_codigo = codigo
    End Sub

    Private Sub FrmItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ListarCategorias()
            ListarPresentacion()

            If (codigo <> 0) Then
                operacion = 1
                ConsultarItems()
            Else
                cbxestado.SelectedIndex = 0
                cbxestado.Enabled = False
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

    Sub ListarPresentacion()
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarPresentacion(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione una Presentacion"
        With cbxpresentacion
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


End Class
