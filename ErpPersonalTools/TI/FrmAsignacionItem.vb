
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class FrmAsignacionItem
    Dim cn_item As New CnItem
    Dim MensajeBgWk As String = ""
    Dim codtipbien As Integer = 0
    Public codigo_item As Integer = 0
    Public _dni_rp As String = ""
    Public _dni_rpa As String = ""

    Private _idcondicion As Integer = 0
    Private _idubicacion As Integer = 0
    Private _tipo As String = ""
    Public _kardex As String = ""
    Private codfundo As Integer = 0
    Sub ListarFundos()
        Dim cn_fundo As New CnFundos
        Dim obj As New CoFundos
        obj.Descripcion = ""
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
    Private Sub FrmMarcas_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        'Configuramos las teclas rapidas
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
        'Validamos los parametros que se guardaran
        Try
            If Not BackgroundWorker2.IsBusy Then
                If (_dni_rp.Length = 0) Then
                    msj_advert("Selecione un Responsable")
                    Return
                End If
                If (_dni_rpa.Length = 0) Then
                    msj_advert("Selecione un Responsable de Área")
                    Return
                End If
                If (txtmotivo.Text.Length = 0) Then
                    msj_advert("Ingrese un Mótivo")
                    Return
                End If
                If (txtobservacion.Text.Length = 0) Then
                    msj_advert("Ingrese una Observación")
                    Return
                End If
                _idcondicion = cbxcondicion.SelectedValue
                _idubicacion = cbxubicacion.SelectedValue
                _tipo = cbxtipo.Text
                If (_kardex = "SALIDA") Then
                    codfundo = cbxfundo.SelectedValue
                Else
                    codfundo = 0
                End If
                BackgroundWorker2.RunWorkerAsync()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoItem
            obj.Codigo = codigo_item
            obj.Adni_usuario = FI_DniUsuario
            obj.Adni_rp = _dni_rp
            obj.Adni_rpa = _dni_rpa
            obj.Atipo = _tipo
            obj.Amotivo = txtmotivo.Text
            obj.Aobservacion = txtobservacion.Text
            obj.Acondicion = _idcondicion
            obj.Aubicacion = _idubicacion
            obj.Afecha = dtfecha.Value
            obj.Kardex = _kardex
            obj.Codfundo = codfundo
            MensajeBgWk = cn_item.Cn_Mantenimiento_Trazabilidad(obj)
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
                    If MsgBox("¿Desea Imprimir el Documento ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                        VP_Imprimir = True
                    Else
                        VP_Imprimir = False
                    End If
                    VP_Consular = True
                    Close()
                Else
                    msj_advert(MensajeBgWk)
                    VP_Consular = False
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub FrmItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Llamos las funciones para consultar nuestras tablas maestras
        Try
            ListarFundos()
            ListarUbicacion()
            ListarCondicion()
            If (_kardex = "SALIDA") Then
                cbxfundo.Visible = True
                lblfundo.Visible = True
                txtmotivo.Enabled = True
            Else
                cbxfundo.Visible = False
                lblfundo.Visible = False
                txtmotivo.Text = "TI"
                txtmotivo.Enabled = False
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_Consular = False
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        If MsgBox("¿Esta Seguro de Guardar ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Mantenimiento()
        End If
    End Sub

    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        Dim F As New v1_FrmBusquedaUsuarios
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            txtresp_area.Text = VP_Responsable
            _dni_rpa = VP_DniResponsable
        End If
        VP_DniResponsable = ""
    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        Dim F As New v1_FrmBusquedaUsuarios
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            txtresponsable.Text = VP_Responsable
            _dni_rp = VP_DniResponsable
        End If
        VP_DniResponsable = ""
    End Sub
End Class