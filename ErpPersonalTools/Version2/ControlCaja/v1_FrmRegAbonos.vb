Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmRegAbonos
    Public codcta As Integer = 0
    Public tdeuda As Decimal
    Public codsede As Integer
    Public codmoneda As Integer
    Public tipocta As String

    Private Sub v1_FReg_MovimientoInventario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtfecha.Value = Now.Date
        dtfecha_pago.Value = Now.Date
        basicas.ListarTiposDoc(cbxtipodoc)
        basicas.ListarTipoCambio(cbxtipocambio)
        basicas.ListarFormaPago(cbxformapago)
        txtdeuda.Text = basicas.FormatearComoDecimal(tdeuda)
        basicas.ObtenerSaldoCaja(txtsaldo_caja, codsede, cbxtipocambio.Value)
        cbxtipocambio.Value = codmoneda
        cbxtipocambio.Enabled = False
        txtresponsable.Text = FI_DniUsuario
        txtresponsable.AccessibleDescription = FI_Usuario
    End Sub


    Private Sub cbxtipocambio_ValueChanged_1(sender As Object, e As EventArgs) Handles cbxtipocambio.ValueChanged
        Try
            If cbxtipocambio.DataSource IsNot Nothing AndAlso cbxtipocambio.ActiveRow IsNot Nothing Then
                txttipocambio.Text = cbxtipocambio.ActiveRow.Cells(2).Value?.ToString()
                basicas.ListarBanco(cbxbanco, cbxtipocambio.Value)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxformapago_ValueChanged_1(sender As Object, e As EventArgs) Handles cbxformapago.ValueChanged
        Try
            If cbxformapago.DataSource IsNot Nothing AndAlso cbxformapago.ActiveRow IsNot Nothing Then
                If (cbxformapago.Value = 1) Then
                    cbxbanco.Visible = False
                    Label11.Visible = False
                    txtsaldo_caja.Visible = True
                    Label8.Visible = True
                Else
                    cbxbanco.Visible = True
                    Label11.Visible = True
                    txtsaldo_caja.Visible = False
                    Label8.Visible = False
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Sub CalculaTotal()
        Dim total As Decimal = 0


        txtdeuda.Text = total.ToString(F_FormatoDecimales)

    End Sub

    Private Sub cbxtipodoc_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxtipodoc.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Tipo de Documento"
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Guardar()
        Dim la As New CnMovInventario
        Dim obj As New CoMovInventario
        obj.Codigo = codcta
        obj.FechaDocumento = dtfecha.Value
        obj.Fpago = dtfecha_pago.Value
        obj.CodTipoDoc = cbxtipodoc.Value
        obj.NumeroDocumento = txtserie.Text & "-" & txtcorrelativo.Text
        obj.Dniresponsable = txtresponsable.AccessibleDescription
        If (txtproveedor.Text.Length = 0) Then
            obj.Ruc = "0"
        Else
            obj.Ruc = txtproveedor.AccessibleDescription
        End If
        obj.DNIUsuario = FI_DniUsuario
        obj.Codcm = VP_CodCm
        obj.Codfp = cbxformapago.Value
        obj.Nrodocreferencia = txtdocreferencia.Text
        obj.Observacion = IIf(txtobservacion.Text.Length = 0, "NINGUNO", txtobservacion.Text)
        obj.CodTipoCambio = cbxtipocambio.ActiveRow.Cells("codtipcamb").Value
        If (CDec(txtsaldo.Text) = 0) Then
            obj.Liquidado = "S"
        Else
            obj.Liquidado = "N"
        End If
        obj.Total = txtimporte.Text
        If (cbxformapago.Value = 1) Then
            obj.Codbanco = 0
        Else
            obj.Codbanco = cbxbanco.Value
        End If
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_RegistrarAbonoCaja(obj)
        If (obj.Codreturn = 1) Then
            msj_advert(MensajeBgWk)
        Else
            msj_ok(MensajeBgWk)
            VP_Consular = True
            Dispose()
        End If

    End Sub

    Private Sub btn_guardar_Click(sender As Object, e As EventArgs) Handles btn_guardar.Click
        Try
            If (txtimporte.Text.Length = 0) Then
                msj_advert("No ha ingresado el Importe")
                Return
            End If
            If (CDec(txtimporte.Text) = 0) Then
                msj_advert("No ha ingresado el Importe")
                Return
            End If
            If (VP_CodCm = 0 And cbxformapago.Value = 1) Then
                msj_advert("No tiene aperturado su Caja")
            Else
                If (CDec(txtimporte.Text) > CDec(txtsaldo_caja.Text) And cbxformapago.Value = 1 And tipocta = "PP") Then
                    msj_advert("No cuenta con suficiente Dinero en Caja")
                    Return
                End If
                If CDec(txtimporte.Text) > CDec(txtdeuda.Text) Then
                    msj_advert("El Importe no puede ser mayor a la Deuda")
                    Return
                End If
                If (txtresponsable.Text.Length = 0) Then
                    msj_advert("No ha seleccionado al Responsable")
                    txtresponsable.Focus()
                    Return
                Else
                    If (txtserie.Text.Length = 0) Then
                        msj_advert("No ha ingresado la Serie del Documento")
                        txtserie.Focus()
                        Return
                    End If
                    If (txtcorrelativo.Text.Length = 0) Then
                        msj_advert("No ha ingresado el Correlativo del Documento")
                        txtcorrelativo.Focus()
                        Return
                    End If
                    Dim resultado As DialogResult = MessageBox.Show("¿Quieres continuar?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                    If resultado = DialogResult.OK Then
                        Guardar()
                    End If
                End If
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub TsBtn_Cerrar_Click(sender As Object, e As EventArgs) Handles TsBtn_Cerrar.Click
        Dispose()
    End Sub


    Private Sub btnproveedor_Click(sender As Object, e As EventArgs) Handles btnproveedor.Click
        Dim f As New FrmBuscarEmpresas
        f.ShowDialog()
        If (VP_Empresa.Length = 0) Then
            msj_advert("Seleccione una Empresa")
        Else
            txtproveedor.Text = VP_Empresa
            txtproveedor.AccessibleDescription = VP_RucEmpresa
        End If
    End Sub

    Private Sub btnbuscarresponsable_Click(sender As Object, e As EventArgs) Handles btnbuscarresponsable.Click
        Dim F As New v1_FrmBuscarUsuariosyPersonas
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



    Private Sub cbxtipocambio_RowSelected(sender As Object, e As RowSelectedEventArgs) Handles cbxtipocambio.RowSelected

        Try

            If cbxtipocambio.DataSource IsNot Nothing AndAlso cbxtipocambio.ActiveRow IsNot Nothing Then
                basicas.ObtenerSaldoCaja(txtsaldo_caja, codsede, cbxtipocambio.Value)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub txtimporte_KeyPress_1(sender As Object, e As KeyPressEventArgs) Handles txtimporte.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub


    Private Sub txtimporte_TextChanged_1(sender As Object, e As EventArgs) Handles txtimporte.TextChanged
        Try
            If (txtimporte.Text.Length = 0) Then
                txtsaldo.Text = "0.00"
            Else
                Dim td As Decimal
                Dim ti As Decimal
                Dim ts As Decimal
                td = tdeuda
                ti = txtimporte.Text
                ts = td - ti
                txtsaldo.Text = basicas.FormatearComoDecimal(ts)

            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxbanco_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxbanco.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnborrar_Click(sender As Object, e As EventArgs) Handles btnborrar.Click
        txtproveedor.Clear()
        txtproveedor.AccessibleDescription = ""
    End Sub
End Class