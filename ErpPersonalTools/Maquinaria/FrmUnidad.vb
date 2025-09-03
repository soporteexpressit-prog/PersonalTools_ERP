
Imports System.Data
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmUnidad
    Dim cn_item As New CnUnidadMaq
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
                msj_advert("Seleccione un Registro.")
                Return
            End If

            If (operacion = 0 OrElse operacion = 1) Then
                If (VP_IdTipobien = 0) Then
                    msj_advert("Seleccione un Tipo de Item.")
                    Return
                End If
                If (VP_Idmarca = 0) Then
                    msj_advert("Seleccione una Marca.")
                    Return
                End If
                If (VP_Idmodelo = 0) Then
                    msj_advert("Seleccione un Modelo.")
                    Return
                End If
                If (txtcaracteristicas.Text.Trim() = "") Then
                    txtcaracteristicas.Focus()
                    msj_advert("Ingrese Características válidas.")
                    Return
                End If
                If (txtchasis.Text.Trim() = "") Then
                    txtchasis.Focus()
                    msj_advert("Ingrese un Chasis válido.")
                    Return
                End If
                If (txtalias.Text.Trim() = "") Then
                    txtalias.Focus()
                    msj_advert("Ingrese un Alias válido.")
                    Return
                End If
                If (txtmotor.Text.Trim() = "" AndAlso txtplaca.Text.Trim() = "") Then
                    msj_advert("Por favor registre la Placa o el Motor.")
                    Return
                End If
                If (txtcodigo_barras.Text.Trim() = "") Then
                    txtcodigo_barras.Focus()
                    msj_advert("Ingrese un Código de Barras válido.")
                    Return
                End If
                If (cbxcategoria.SelectedIndex = 1) Then

                    If (txtnum_compra.Text.Trim() = "") Then
                        txtnum_compra.Focus()
                        msj_advert("Ingrese un N° Orden de Compra válido.")
                        Return
                    End If
                    If (txthorasminimas.Text.Trim() = "") Then
                        txthorasminimas.Focus()
                        msj_advert("Ingrese Horas Mínimas Mensuales válidas.")
                        Return
                    End If
                    If (txtcostoxhora.Text.Trim() = "") Then
                        txtcostoxhora.Focus()
                        msj_advert("Ingrese un Costo por Hora válido.")
                        Return
                    End If
                    If (txtcostoexceso.Text.Trim() = "") Then
                        txtcostoexceso.Focus()
                        msj_advert("Ingrese un Costo por Exceso válido.")
                        Return
                    End If
                End If
                'If (ruta_origen.Length = 0) Then
                '    msj_advert("Seleccione una Imagen.")
                '    Return
                'End If
            End If


            If Not BackgroundWorker2.IsBusy Then
                estado = IIf(cbxestado.SelectedIndex = 0, "A", IIf(cbxestado.SelectedIndex = 1, "I", "M"))
                codigo = IIf(txtcodigo.Text.Length = 0, 0, txtcodigo.Text)
                fundo = cbxfundo.Text
                cultivo = cbxcultivo.Text
                categoria = cbxcategoria.Text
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
    Dim fundo As String
    Dim cultivo As String
    Dim categoria As String
    Sub Obtener_UltimoCodigo()
        Try
            Dim obj As New CoUnidad
            ultimo_codigo = cn_item.Cn_ObtenerUltimoCodigoItem(obj)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoUnidad
            obj.Operacion = operacion
            obj.Codigo = codigo
            obj.Codmodelo = VP_Idmodelo
            obj.Alias = txtalias.Text
            obj.Chasis = txtchasis.Text
            obj.Placa = txtplaca.Text
            obj.Motor = txtmotor.Text
            obj.Serie = txtserie.Text
            obj.Codbarras = txtcodigo_barras.Text
            obj.Fundo = fundo
            obj.Cultivo = cultivo
            obj.Horasminimas = txthorasminimas.Text
            obj.Costoxhora = CDec(txtcostoxhora.Text)
            obj.Fechainiciocontrato = dtfechainiciocontrato.Value
            obj.Fechafincontrato = dtfechafincontrato.Value
            obj.Numordencompra = txtnum_compra.Text
            obj.Caracteristia = txtcaracteristicas.Text
            obj.Urlfoto = "\\STORE-PE-1\sist_imagen\MAQUINARIA\Foto-" & ultimo_codigo & "-" & txtcodigo_barras.Text & ".jpg"
            obj.Tracklink = IIf(cktracklink.Checked, "S", "N")
            obj.Estado = estado
            obj.Dni_usuario = FI_DniUsuario
            obj.Codconsumidor = "NINGUNO"
            obj.Categoria = categoria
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
                        File.Copy(ruta_origen, $"\\STORE-PE-1\sist_imagen\MAQUINARIA\Foto-{ultimo_codigo}-{txtcodigo_barras.Text}.jpg", True)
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
        Dim obj As New CoUnidad
        Dim cn As New CnUnidadMaq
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
        txtcodigo.Text = tb.Rows(0)("cod").ToString()

        txtalias.Text = tb.Rows(0)("alias").ToString()
        txtchasis.Text = tb.Rows(0)("chasis").ToString()
        txtplaca.Text = tb.Rows(0)("placa").ToString()
        txtmotor.Text = tb.Rows(0)("motor").ToString()
        txtserie.Text = tb.Rows(0)("serie").ToString()
        txtcodigo_barras.Text = tb.Rows(0)("codigobarras").ToString()
        cbxfundo.Text = tb.Rows(0)("fundo").ToString()
        cbxcultivo.Text = tb.Rows(0)("cultivo").ToString()
        txthorasminimas.Text = tb.Rows(0)("hminmensuales").ToString()
        txtcostoxhora.Text = tb.Rows(0)("costoporhoradolar").ToString()

        dtfechainiciocontrato.Value = tb.Rows(0)("fechainiciocontrato").ToString()
        dtfechafincontrato.Value = tb.Rows(0)("fechafincontrato").ToString()
        txtnum_compra.Text = tb.Rows(0)("numordencompra").ToString()
        txtcaracteristicas.Text = tb.Rows(0)("caracteristicas").ToString()

        pic_imagen.ImageLocation = tb.Rows(0)("urlfoto").ToString()
        ruta_origen = tb.Rows(0)("urlfoto").ToString()
        ruta_foto_editar = tb.Rows(0)("urlfoto").ToString()
        txtcostoexceso.Text = tb.Rows(0)("costoxexceso").ToString()
        cbxestado.SelectedIndex = IIf(tb.Rows(0)("Estado").ToString() = "A", 0, IIf(tb.Rows(0)("Estado").ToString() = "I", 1, 2))
        cbxcategoria.Text = tb.Rows(0)("categoria").ToString()

        ultimo_codigo = codigo
    End Sub


    Private Sub FrmItem_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            cbxfundo.SelectedIndex = 0
            cbxcultivo.SelectedIndex = 0
            cbxcategoria.SelectedIndex = 0
            If (codigo <> 0) Then
                operacion = 1
                ConsultarItems()
            Else
                cbxestado.SelectedIndex = 0
                'cbxestado.Enabled = False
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


    Dim imagen As Boolean = False
    Dim ruta_origen As String = ""

    Public Property Fundo1 As String
        Get
            Return fundo
        End Get
        Set(value As String)
            fundo = value
        End Set
    End Property

    Public Property Cultivo1 As String
        Get
            Return cultivo
        End Get
        Set(value As String)
            cultivo = value
        End Set
    End Property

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

    Private Sub cbxcategoria_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs)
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

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxfundo.SelectedIndexChanged
        txthorasminimas.Text = IIf(cbxfundo.SelectedIndex = 0, "240", "250")
    End Sub

    Private Sub txthorasminimas_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txthorasminimas.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub txtcostoxhora_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcostoxhora.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub


    Private Sub cbxcategoria_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxcategoria.SelectedIndexChanged
        If (cbxcategoria.Text = "PROPIO") Then
            Label15.Visible = False
            Label14.Visible = False
            Label20.Visible = False
            txtnum_compra.Visible = False
            dtfechafincontrato.Visible = False
            dtfechainiciocontrato.Visible = False

            Label16.Visible = False
            Label22.Visible = False
            Label21.Visible = False

            txthorasminimas.Visible = False
            txtcostoxhora.Visible = False
            txtcostoexceso.Visible = False
        Else
            Label15.Visible = True
            Label14.Visible = True
            Label20.Visible = True
            txtnum_compra.Visible = True
            dtfechafincontrato.Visible = True
            dtfechainiciocontrato.Visible = True

            Label16.Visible = True
            Label22.Visible = True
            Label21.Visible = True

            txthorasminimas.Visible = True
            txtcostoxhora.Visible = True
            txtcostoexceso.Visible = True
        End If
    End Sub


End Class
