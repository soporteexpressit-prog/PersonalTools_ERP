Imports System.Data
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid
Public Class v1_FrmRegDocumento
    Public codigo As Integer = 0
    Public operacion As Integer = 0
    Public Dttmp_testigos As New DataTable("Dttmp_testigos")
    Private codreturn As Integer
    Dim archivo As Byte()
    Public new_version As Boolean
    Sub TablaTmpTestigos()
        Try
            ' Create Columns
            Dttmp_testigos = New DataTable("Dttmp_testigos")
            Dttmp_testigos.Columns.Add("dni", GetType(String))
            Dttmp_testigos.Columns.Add("datos", GetType(String))
            dtgtestigos.DataSource = Dttmp_testigos
            basicas.Formato_Tablas_Grid(dtgtestigos)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Mantenimiento()
        'Consultamos todas las areas
        Dim obj As New CoDocumentos
        Dim cn As New CnAreas
        obj.Operacion = operacion
        obj.Id = codigo
        obj.DniResponsable = txtresponsable.AccessibleDescription
        obj.FechaCreacion = dtfecha.Value
        obj.CodSubarea = txtnivelarea.AccessibleDescription

        obj.CodGaprobador = If(ckasignarflujo.Checked, txtgrupoaprobador.AccessibleDescription, 0)
        obj.TipoDocumento = cbxtipodocumento.Text
        obj.Titulo = txttitulo.Text
        obj.Descripcion = txtdescripcion.Text
        obj.Estado = "ACTIVO"
        obj.PalabraClave = txtpalabraclave.Text
        obj.Tamaño = txttamaño.Text
        obj.Extension = txtextension.Text
        obj.CodSede = cbxsede.Value
        obj.DniUser = FI_DniUsuario
        obj.CodigoInterno = txtcodigointerno.Text
        If (txtarchivo.Text.ToString.Length = 0) Then
            obj.SetArchivo(Nothing)
        Else
            Dim pdfData As Byte() = File.ReadAllBytes(txtarchivo.Text)
            obj.SetArchivo(pdfData)
        End If
        obj.RutaArchivo = txtarchivo.Text
        obj.TipoAcceso = cbxtipoacceso.Text
        obj.Numversion = txtversion.Text
        obj.CodDocPrincipal = codigo
        Dim MensajeBgWk As String = cn.Cn_MantenimientoDocumentos(obj)
        VP_NewCod = obj.CodigoRetorno
        codreturn = VP_NewCod
        If (obj.CodigoError = 0) Then
            msj_ok(MensajeBgWk)
            EliminarDatos()
            If (dtgtestigos.Rows.Count > 0) Then
                For i = 0 To dtgtestigos.Rows.Count - 1
                    RegistrarUsuariosDescargas(dtgtestigos.Rows(i).Cells(0).Value.ToString)
                Next
            End If
            Dispose()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Sub RegistrarUsuariosDescargas(dni As String)
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion With {
            .Codigo = codreturn,
            .Dniuser = dni
        }
        la.Cn_v1_RegUsuarioDescarga(obj)
        codreturn = obj.Codreturn
    End Sub
    Sub EliminarDatos()
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion With {
            .Codigo = codreturn
        }
        la.Cn_v1_EliminarUsuariosDescargaDocumentos(obj)
        codreturn = obj.Codreturn

    End Sub

    Dim cn_fundo As New CnFundos

    Dim tb_motupe As New DataTable
    Dim tb_olmos As New DataTable


    Sub ListarCodigoInterno()
        If (txtnivelarea.Text.Length <> 0) Then

            Dim cn_areas As New CnAreas
            Dim obj As New CoAreas
            obj.Codsede = cbxsede.Value
            obj.Tipo = cbxtipodocumento.Text
            obj.Cod = txtnivelarea.AccessibleDescription

            Dim tb As New DataTable
            tb = cn_areas.Cn_v1_ObtenerCodigoInterno(obj)
            tb.TableName = "tmp"
            txtcodigointerno.Text = tb.Rows(0)(0)
        End If
    End Sub


    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TablaTmpTestigos()
        cbxtipoacceso.SelectedIndex = 0
        basicas.ListarSede(cbxsede)
        basicas.ListarTiposDocumentos(cbxtipodocumento)
        dtfecha.Value = Now.Date
        If (codigo <> 0) Then
            ConsultarRegistro()
        Else
            txtversion.Text = "1"
        End If

    End Sub
    Sub ConsultarRegistro()
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Codigo = codigo
            Dim ds As New DataSet
            ds = cn.Cn_v1_Consultar_Documento_x_codigo(obj).Copy
            ds.DataSetName = "tmp"

            With ds.Tables(0)
                cbxsede.Value = .Rows(0)(1).ToString()
                txtresponsable.AccessibleDescription = .Rows(0)(2).ToString()
                txtresponsable.Text = .Rows(0)(3).ToString()
                dtfecha.Value = .Rows(0)(4).ToString()
                txtnivelarea.AccessibleDescription = .Rows(0)(5).ToString()
                txtnivelarea.Text = .Rows(0)(6).ToString()
                txtgrupoaprobador.AccessibleDescription = .Rows(0)(7).ToString()
                txtgrupoaprobador.Text = .Rows(0)(8).ToString()
                cbxtipodocumento.Text = .Rows(0)(9).ToString()
                txttitulo.Text = .Rows(0)(10).ToString()
                txtdescripcion.Text = .Rows(0)(11).ToString()
                txtpalabraclave.Text = .Rows(0)(13).ToString()
                txttamaño.Text = .Rows(0)(14).ToString()
                txtextension.Text = .Rows(0)(15).ToString()
                archivo = .Rows(0)(16)
                txtarchivo.Text = .Rows(0)(17).ToString()
                cbxtipoacceso.Text = .Rows(0)(18).ToString()

                If (new_version) Then
                    txtversion.Text = CInt(.Rows(0)("numversion")) + 1
                    txtarchivo.Text = ""
                    txttamaño.Text = ""
                    txtextension.Text = ""
                    dtfecha.Value = Now.Date
                    cbxtipoacceso.Enabled = False
                    cbxtipodocumento.Enabled = False
                    txtcodigointerno.Enabled = False
                    cbxsede.Enabled = False
                    btnbuscar_area.Enabled = False
                    txtnivelarea.Enabled = False
                    txttitulo.Enabled = False
                    txtgrupoaprobador.Enabled = False
                    archivo = Nothing
                    Me.Text = "NUEVA VERSIÓN DEL DOCUMENTO"
                Else
                    txtversion.Text = .Rows(0)("numversion").ToString()
                End If
            End With

            For i = 0 To ds.Tables(1).Rows.Count - 1
                AgregarUsuarios(ds.Tables(1).Rows(i)(1).ToString(), ds.Tables(1).Rows(i)(2).ToString())
            Next


        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub nuevo()
        operacion = 0
        panel.Visible = True

        dtfecha.Value = Now.Date
        txttitulo.Clear()
        txtnivelarea.Clear()
        txtnivelarea.AccessibleDescription = ""
        txttamaño.Clear()
        txtextension.Clear()

        txtgrupoaprobador.Clear()
        txtgrupoaprobador.AccessibleDescription = ""
        txtresponsable.Clear()
        txtresponsable.AccessibleDescription = ""
        txtarchivo.Clear()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles btnbuscar_area.Click
        Dim f As New v1FrmBuscarSubAreas
        f.ShowDialog()
        txtnivelarea.AccessibleDescription = VP_CodSubArea
        txtnivelarea.Text = VP_Area & " - " & VP_Subarea
        VP_Subarea = ""
        VP_Area = ""
        VP_CodSubArea = 0
        ListarCodigoInterno()
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        Dim F As New v1_FrmBusquedaMaestroGrupoAprobador
        F.ShowDialog()
        txtgrupoaprobador.Text = VP_Relacion2Aprobador
        txtgrupoaprobador.AccessibleDescription = VP_CodAprobador

        VP_CodAprobador = 0
        VP_Relacion1Aprobador = ""
        VP_Relacion2Aprobador = ""

    End Sub

    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click
        Dim F As New v1_FrmBusquedaUsuarios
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


    Private Sub cbxsede_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxsede.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 200
                .Columns(2).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxtipodocumento_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxtipodocumento.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub AbrirForm_Usuarios()
        Dim F As New v1_FrmBusquedaUsuarios
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            If (Validar_Testigos(VP_DniResponsable) = True) Then
                msj_advert("Ya fue Agregado a la Lista")
                VP_DniResponsable = ""
                VP_Responsable = ""
                txtdni.Text = ""
                txtdatos.Text = ""
                AbrirForm_Usuarios()
            Else
                txtdni.Text = VP_DniResponsable
                txtdatos.Text = VP_Responsable
                AgregarUsuarios(txtdni.Text, txtdatos.Text)
                txtdni.Clear()
                txtdatos.Clear()
            End If
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""

    End Sub
    Sub AgregarUsuarios(dni As String, datos As String)
        Dim dr As DataRow = Dttmp_testigos.NewRow
        dr(0) = dni
        dr(1) = datos
        Dttmp_testigos.Rows.Add(dr)
        Dttmp_testigos.AcceptChanges()
        dtgtestigos.DataSource = Dttmp_testigos
        'dtfecha.Enabled = False
    End Sub
    Function Validar_Testigos(dni As String) As Boolean
        Dim v As Boolean = False
        If (dtgtestigos.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgtestigos.Rows.Count - 1
                If (dni = dtgtestigos.Rows(i).Cells(0).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        AbrirForm_Usuarios()
    End Sub

    Private Sub btneliminar_persona_Click(sender As Object, e As EventArgs) Handles btneliminar_persona.Click
        If (dtgtestigos.Rows.Count > 0) Then
            Dttmp_testigos.Rows.RemoveAt(dtgtestigos.ActiveRow.Index)
            dtgtestigos.DataSource = Dttmp_testigos
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub btnEliminarLista_Click(sender As Object, e As EventArgs) Handles btnEliminarLista.Click
        If MsgBox("¿Esta Seguro de Eliminar toda la Lista ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Dttmp_testigos.Clear()
            dtgtestigos.DataSource = Nothing
        End If
    End Sub

    Private Sub cbxtipoacceso_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxtipoacceso.SelectedIndexChanged
        If (cbxtipoacceso.SelectedIndex = 1) Then
            TabControl1.Enabled = True
            PictureBox5.Enabled = True
            txtgrupoaprobador.Enabled = False
            txtgrupoaprobador.Enabled = True
        Else TabControl1.Enabled = False
            PictureBox5.Enabled = False
            txtgrupoaprobador.Enabled = False
            txtgrupoaprobador.AccessibleDescription = "0"
            txtgrupoaprobador.Text = ""
            txtgrupoaprobador.Enabled = False
        End If
    End Sub

    Private Sub ckasignarflujo_CheckedChanged(sender As Object, e As EventArgs) Handles ckasignarflujo.CheckedChanged
        If (ckasignarflujo.Checked) Then
            txtgrupoaprobador.Enabled = True
            PictureBox5.Enabled = True
        Else
            txtgrupoaprobador.Enabled = False
            PictureBox5.Enabled = False
        End If
    End Sub

    Private Sub cbxtipodocumento_ValueChanged(sender As Object, e As EventArgs) Handles cbxtipodocumento.ValueChanged
        ListarCodigoInterno()
    End Sub

    Private Sub pic_buscar_archivo_Click(sender As Object, e As EventArgs) Handles pic_buscar_archivo.Click
        Dim openFileDialog As New OpenFileDialog()

        ' Configurar el filtro para permitir solo archivos PDF, Excel, Word y PowerPoint
        openFileDialog.Filter = "Archivos PDF|*.pdf|Archivos de Excel|*.xls;*.xlsx|Archivos de Word|*.doc;*.docx|Archivos de PowerPoint|*.ppt;*.pptx"
        openFileDialog.Title = "Selecciona un Documento"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Dim selectedFilePath As String = openFileDialog.FileName
            Dim fileInfo As New FileInfo(selectedFilePath)

            ' Obtener el tamaño del archivo en bytes
            Dim fileSizeBytes As Long = fileInfo.Length

            ' Obtener la extensión del archivo
            Dim fileExtension As String = fileInfo.Extension

            ' Puedes mostrar el tamaño y la extensión en controles TextBox o Label
            txtarchivo.Text = selectedFilePath
            txttamaño.Text = fileSizeBytes.ToString() & " bytes"
            txtextension.Text = fileExtension
            If (txtarchivo.Text.ToString.Length = 0) Then
                archivo = Nothing
            Else
                Dim pdfData As Byte() = File.ReadAllBytes(txtarchivo.Text)
                archivo = pdfData
            End If
        End If

    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (txtarchivo.Text.Length = 0) Then
                msj_advert("Seleccione un Archivo")
                Return
            ElseIf (txtdescripcion.Text.Length = 0) Then
                msj_advert("Ingrese una Descripción")
                Return
            ElseIf (txttitulo.Text.Length = 0) Then
                msj_advert("Ingrese una Titulo")
                Return
            ElseIf (txtnivelarea.Text.Length = 0) Then
                msj_advert("Seleccione el Nivel del Área")
                Return
            ElseIf (txtresponsable.Text.Length = 0) Then
                msj_advert("Seleccione un Responsable")
                Return
            End If

            If ckasignarflujo.Checked AndAlso txtgrupoaprobador.Text.Length = 0 Then
                msj_advert("Seleccione un Grupo Aprobador")
                Return
            End If
            Mantenimiento()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncerrar_Click_1(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub

    Private Sub dtgtestigos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtestigos.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Function IsPDF(inputBytes As Byte()) As Boolean
        ' Verificar si los primeros bytes del archivo coinciden con la firma de un archivo PDF
        Dim pdfSignature As Byte() = New Byte() {37, 80, 68, 70, 45, 49, 46}
        For i As Integer = 0 To pdfSignature.Length - 1
            If inputBytes.Length <= i OrElse inputBytes(i) <> pdfSignature(i) Then
                Return False
            End If
        Next
        Return True
    End Function


    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Try
            If (txtarchivo.Text.Length = 0) Then
                msj_advert("Seleccione un Archivo")
                Return
            End If

            Dim extension As String = txtextension.Text
            Dim f As New v1_FrmVisroDocumento
            f.exstension = extension
            f.archivo = archivo
            f.ShowDialog()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub

End Class
