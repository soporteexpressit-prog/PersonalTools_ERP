
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class v1_FrmItems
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
                If (txtserie.Text.Length = 0) Then
                    txtserie.Focus()
                    msj_advert("Serie no Válido")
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
            Dim obj As New CoItem With {
                .Operacion = operacion,
                .Codigo = codigo,
                .Codmodelo = VP_Idmodelo,
                .Descripcion = txtdescripcion.Text,
                .Serie = txtserie.Text,
                .Numordencompra = txtnum_compra.Text,
                .Estado = estado,
                .Costocompradolar = CDec(txtcosto.Text),
                .Dni_usuario = FI_DniUsuario
            }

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
    Sub ConsultarItems()
        Dim obj As New CoItem
        Dim cn As New CnItem
        obj.Codigo = codigo
        Dim tb As New DataTable
        tb = cn.Cn_Consultar_x_codigo(obj).Copy
        tb.TableName = "tmp"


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

        txtserie.Text = tb.Rows(0)("Serie").ToString()


        txtnum_compra.Text = tb.Rows(0)("NumOrdenCompra").ToString()
        cbxestado.SelectedIndex = IIf(tb.Rows(0)("Estado").ToString() = "S", 0, 1)
        txtcosto.Text = tb.Rows(0)("CostoCompraDolar").ToString()

        ultimo_codigo = codigo
    End Sub


    Private Sub FrmItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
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


    Private Sub txtcosto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcosto.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub txtserie_TextChanged(sender As Object, e As EventArgs) Handles txtserie.TextChanged
        If (codigo = 0) Then
            txtdescripcion.Text = txttipobien.Text & " - " & txtmarca.Text & " - " & txtmodelo.Text & " Serie : " & txtserie.Text
        End If
    End Sub


End Class
