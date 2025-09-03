
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmOtrosDatos
    Dim cn_item As New CnItem
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer = 0
    Dim codtipbien As Integer = 0
    Public codigo As Integer = 0
    Public codigo_item As Integer = 0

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
            If Not BackgroundWorker2.IsBusy Then
                codigo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                BackgroundWorker2.RunWorkerAsync()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoOtrosDatos
            obj.Codigo = codigo
            obj.Coditem = codigo_item
            obj.Sistoperativo_original = txt1.Text
            obj.Sistoperativo_migrado = txt2.Text
            obj.Sistoperativo_serie = txt3.Text
            obj.Version_licencia_office = txt4.Text
            obj.Serie_licencia_office = txt5.Text
            obj.Ruc_proveedor_licencia_office = txt6.Text
            obj.Proveedor_licencia_office = txt7.Text
            obj.Factura_licencia_office = txt8.Text
            obj.Fecha_licencia_office = dt1.Value
            obj.Numero_licencia_office = txt9.Text
            obj.Fecha_expiracion_licencia_antivirus = dt2.Value
            obj.Proveedor_licencia_antivirus = txt12.Text
            obj.Ruc_licencia_antivirus = txt11.Text
            obj.Factura_licencia_antivirus = txt13.Text
            obj.Fecha_licencia_antiirus = dt3.Value
            obj.Numero = txt14.Text
            obj.Imei = txt15.Text
            obj.Plan = txt16.Text
            obj.Costo_plan = IIf(txt17.Text.Length = 0, 0, txt17.Text)
            MensajeBgWk = cn_item.Cn_Mantenimiento_OtrosDatos(obj)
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
    End Sub

    Sub ConsultarItems()
        Try
            Dim obj As New CoOtrosDatos
            Dim cn As New CnItem
            obj.Codigo = codigo_item
            Dim tb As New DataTable
            tb = cn.Cn_Consultar_x_codigo_otrosdatos(obj).Copy
            tb.TableName = "tmp"
            If (tb.Rows.Count > 0) Then
                txt1.Text = tb.Rows(0)("sistoperativo_original").ToString()
                txt2.Text = tb.Rows(0)("sistoperativo_migrado").ToString()
                txt3.Text = tb.Rows(0)("sistoperativo_serie").ToString()
                txt4.Text = tb.Rows(0)("version_licencia_office").ToString()
                txt5.Text = tb.Rows(0)("serie_licencia_office").ToString()
                txt6.Text = tb.Rows(0)("ruc_proveedor_licencia_office").ToString()
                txt7.Text = tb.Rows(0)("proveedor_licencia_office").ToString()
                txt8.Text = tb.Rows(0)("factura_licencia_office").ToString()

                If (tb.Rows(0)("fecha_licencia_office").ToString().Length = 0) Then
                    ck1.Checked = False
                Else
                    ck1.Checked = True
                    dt1.Value = tb.Rows(0)("fecha_licencia_office").ToString()
                End If
                txt9.Text = tb.Rows(0)("numero_licencia_office").ToString()

                If (tb.Rows(0)("fecha_expiracion_licencia_antivirus").ToString().Length = 0) Then
                    ck2.Checked = False
                Else
                    ck2.Checked = True
                    dt2.Value = tb.Rows(0)("fecha_expiracion_licencia_antivirus").ToString()
                End If
                txt11.Text = tb.Rows(0)("proveedor_licencia_antivirus").ToString()
                txt12.Text = tb.Rows(0)("ruc_licencia_antivirus").ToString()
                txt13.Text = tb.Rows(0)("factura_licencia_antivirus").ToString()

                If (tb.Rows(0)("fecha_licencia_antiirus").ToString().Length = 0) Then
                    ck3.Checked = False
                Else
                    ck3.Checked = True
                    dt3.Value = tb.Rows(0)("fecha_licencia_antiirus").ToString()
                End If
                txt14.Text = tb.Rows(0)("numero").ToString()
                txt15.Text = tb.Rows(0)("imei").ToString()
                txt16.Text = tb.Rows(0)("plan").ToString()
                txt17.Text = tb.Rows(0)("costo_plan").ToString()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub ConsultarAdicionales()
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Codigo = codigo_item
            Dim tb As New DataTable
            tb = cn.Cn_ConsultarAdicionales(obj).Tables(0).Copy
            tb.TableName = "tmp"
            dtg_Listado.DataSource = tb
            'If (tb.Rows.Count > 0) Then
            '    Me.Width = 994
            'Else
            '    Me.Width = 463
            'End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub FrmItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ConsultarItems()
            ConsultarAdicionales()
            basicas.Formato_Tablas_Grid(dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_Consular = False
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub

    Private Sub txt6_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt6.KeyPress, txt11.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub txt17_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt17.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub txt14_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt14.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub ck1_CheckedChanged(sender As Object, e As EventArgs) Handles ck1.CheckedChanged
        If (ck1.Checked) Then
            dt1.Enabled = True
        Else
            dt1.Enabled = False
        End If
    End Sub

    Private Sub ck2_CheckedChanged(sender As Object, e As EventArgs) Handles ck2.CheckedChanged
        If (ck2.Checked) Then
            dt2.Enabled = True
        Else
            dt2.Enabled = False
        End If
    End Sub

    Private Sub ck3_CheckedChanged(sender As Object, e As EventArgs) Handles ck3.CheckedChanged
        If (ck3.Checked) Then
            dt3.Enabled = True
        Else
            dt3.Enabled = False
        End If
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Hidden = True
                .Columns(3).Header.Caption = "Tipo Bien"
                .Columns(4).Hidden = True
                .Columns(5).Header.Caption = "Marca"
                .Columns(6).Hidden = True
                .Columns(7).Header.Caption = "Modelo"
                .Columns(8).Header.Caption = "Serie"
                .Columns(9).Header.Caption = "Características"
                .Columns(9).Width = 170
                .Columns(10).Header.Caption = "Fecha Registro"
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub mant_adicional(operacion As Integer)
        Try
            Dim o As New CoAdicional
            o.Operacion = operacion
            o.Cod = codigo
            o.Coditem = codigo_item
            o.Codmodelo = VP_Idmodelo
            o.Serie = txtserie2.Text
            o.Caracteristica = txtcaracteristica_2.Text
            o.Orden = IIf(txtorden.Text.Length = 0, "NINGUNO", txtorden.Text)
            o.Fechaorden = dtfecha_orden.Value
            Dim msm As String = ""
            msm = cn_item.Cn_Mantenimiento_Adicional(o)
            msj_ok(msm)
            ConsultarAdicionales()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        If (txtserie2.Text.Length = 0) Then
            msj_advert("Ingrese un N° de Serie")
            txtserie2.Focus()
            Return
        End If
        If (txtcaracteristica_2.Text.Length = 0) Then
            msj_advert("Ingrese una Característica")
            txtcaracteristica_2.Focus()
            Return
        End If
        mant_adicional(0)
    End Sub
    Sub abrir_buscador_modelos()
        Try
            Dim F As New FrmBusquedaModelos
            F.ShowDialog()
            txttipobien.Text = VP_Tipobien
            txtmodelo.Text = VP_Modelo
            txtmarca.Text = VP_Marca
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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
    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        If Not (dtg_Listado.ActiveRow Is Nothing) Then
            codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            If MsgBox("¿Esta Seguro de Eliminar el Adicional ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                mant_adicional(2)
            End If
        End If
    End Sub
End Class