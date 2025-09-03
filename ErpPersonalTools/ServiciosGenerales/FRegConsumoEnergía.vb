Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FRegConsumoEnergía
    Public codigo = 0
    Public ubicacion As String = ""
    Public fundo As String = ""
    Public suministro As String = ""
    Public nrecibo As String = ""
    Public kw As Decimal = 0
    Public importe As Decimal = 0
    Public fecha As Date
    Sub ListarFundos()
        Dim cn_fundo As New CnFundos
        Dim obj As New CoFundos
        obj.Descripcion = cbxubicacion.Text
        Dim tb As New DataTable
        tb = cn_fundo.Cn_ConsultarFundos_con_suministro(obj)
        With cbxfundo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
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
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Sub ListarSuministro(codfundo As Integer)
        Dim cn As New CnCategorias
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarSuministro(codfundo).Copy
        With cbxsuministro
            .DataSource = tb
            .DisplayMember = tb.Columns(2).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Sub Guardar()
        Dim la As New CnValvulas
        Dim obj As New CoControlLabores
        obj.Cod = codigo
        obj.Operacion = IIf(codigo = 0, 0, 1)
        obj.Codsumin = cbxsuministro.Value
        obj.Dnijornal = FI_DniUsuario
        obj.Numero_recibo = txtnum_recibo.Text
        obj.Importe = txtimporte_sin_igv.Text
        obj.Kq = txtkw.Text
        obj.Codubi = cbxubicacion.Value
        obj.Fecha_consumo = dtfecha.Value.ToShortDateString
        obj.Estado = "P"
        Dim MensajeBgWk As String = la.Cn_MantenimientoConsumoSumnistro(obj)
        VP_NewCod = obj.Codreturn

        If (codigo <> 0) Then
            msj_ok(MensajeBgWk)
            Close()
        Else
            msj_ok(MensajeBgWk)
            txtkw.Clear()
            txtimporte.Clear()
        End If
    End Sub

    Private Sub cbxfundo_RowSelected(sender As Object, e As EventArgs) Handles cbxfundo.RowSelected
        Try
            ListarSuministro(cbxfundo.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub FRegConsumoEnergía_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListarUbicacion()
        If (ubicacion.Length <> 0) Then
            cbxubicacion.Text = ubicacion
            cbxfundo.Text = fundo
            cbxsuministro.Text = suministro
            txtnum_recibo.Text = nrecibo
            txtkw.Text = kw
            txtimporte.Text = importe
            dtfecha.Value = fecha
        End If
    End Sub

    Private Sub cbxubicacion_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxubicacion.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Ubicación"
                .Columns(1).Width = 300
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxfundo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxfundo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Fundo"
                .Columns(1).Width = 300
                .Columns(2).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxsuministro_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxsuministro.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = "Suministro"
                .Columns(2).Width = 300
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtimporte_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles txtkw.KeyPress, txtimporte.KeyPress, txtimporte_venta_igv.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        If (cbxsuministro.Value Is Nothing) Then
            msj_advert("Seleccione un Suministro")
        ElseIf (txtimporte.Text.Length = 0) Then
            msj_advert("Importe no Válido")
            txtimporte.Focus()
        ElseIf (txtimporte_venta_igv.Text.Length = 0) Then
            msj_advert("Importe Venta Igv no Válido")
            txtimporte_venta_igv.Focus()
        ElseIf (txtnum_recibo.Text.Length = 0) Then
            msj_advert("Numero de Recibo no Válido")
            txtnum_recibo.Focus()
        ElseIf (txtkw.Text.Length = 0) Then
            msj_advert("KW no válido")
            txtkw.Focus()
        Else
            Guardar()
        End If
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        Close()
    End Sub

    Private Sub cbxubicacion_RowSelected(sender As Object, e As Infragistics.Win.UltraWinGrid.RowSelectedEventArgs) Handles cbxubicacion.RowSelected
        ListarFundos()
    End Sub

    Private Sub TextBox2_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles txtkw2.KeyPress, txtkw1.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub
    Sub total_kw()
        Try
            Dim im1 As Decimal = 0
            Dim im2 As Decimal = 0
            If (txtkw1.Text.Length = 0) Then
                im1 = 0
            Else
                im1 = txtkw1.Text
            End If
            If (txtkw2.Text.Length = 0) Then
                im2 = 0
            Else
                im2 = txtkw2.Text
            End If
            txtkw.Text = im1 + im2
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub total_importe_sin_igv()
        Try
            Dim im1 As Decimal = 0
            Dim im2 As Decimal = 0
            If (txtimporte.Text.Length = 0) Then
                im1 = 0
            Else
                im1 = txtimporte.Text
            End If
            If (txtimporte_venta_igv.Text.Length = 0) Then
                im2 = 0
            Else
                im2 = txtimporte_venta_igv.Text
            End If
            txtimporte_sin_igv.Text = im1 - im2
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub txtkw1_TextChanged(sender As Object, e As EventArgs) Handles txtkw1.TextChanged
        total_kw()
    End Sub

    Private Sub txtkw2_TextChanged(sender As Object, e As EventArgs) Handles txtkw2.TextChanged
        total_kw()
    End Sub

    Private Sub txtimporte_TextChanged(sender As Object, e As EventArgs) Handles txtimporte.TextChanged
        total_importe_sin_igv()
    End Sub

    Private Sub txtimporte_venta_igv_TextChanged(sender As Object, e As EventArgs) Handles txtimporte_venta_igv.TextChanged
        total_importe_sin_igv()
    End Sub
End Class