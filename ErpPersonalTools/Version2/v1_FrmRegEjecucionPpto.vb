Imports System.Data
Imports System.Diagnostics
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmRegEjecucionPpto
    Public codigo As Integer = 0
    Dim ds As New DataSet


    Public Dttmp_archivos As New DataTable("Dttmp_archivos")
    Sub TablaTmpArchivos()
        Try
            ' Create Columns
            Dttmp_archivos = New DataTable("Dttmp_archivos")
            Dttmp_archivos.Columns.Add("Nombre", GetType(String))
            Dttmp_archivos.Columns.Add("Ruta", GetType(String))
            Dttmp_archivos.Columns.Add("Extención", GetType(String))
            Dttmp_archivos.Columns.Add("Ver", GetType(String))
            Dttmp_archivos.Columns.Add("byte", GetType(Byte()))
            dtgarchivos.DataSource = Dttmp_archivos
            basicas.Formato_Tablas_Grid(dtgarchivos)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Listar_Tablas_Maestras()
        Try
            Dim cn As New CnCapacitacion
            ds = cn.Cn_Cons_Mano_de_Obra()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Private codreturn As Integer
    Sub Guardar()
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codigo
        obj.Fecha1 = dtfecha1.Value
        obj.Codpa = cbxpartida.Value
        obj.Programaid = txtconcepto.AccessibleDescription
        obj.Dniemisor = txtemisor.AccessibleDescription
        obj.Descripcion = txtdescripcion.Text
        obj.Tipodocumento = txttipodoc.Text
        obj.Documento = txtnumdoc.Text
        obj.Importe = txtimporte.Text
        obj.Numpersonas = txtcantpersonas.Text
        obj.Dniuser = FI_DniUsuario
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_v1_RegistrarEjecPpto(obj)
        codreturn = obj.Codreturn
        msj_ok(MensajeBgWk)

    End Sub


    Sub EliminarDatos()
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_v1_EliminarDatosEjecucionPpto(obj)
        codreturn = obj.Codreturn

    End Sub


    Sub RegistrarArchivos(nombre As String, extencion As String, archivo As Byte())
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        obj.Descripcion = nombre
        obj.Extension = extencion
        obj.SetArchivo(archivo)
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_v1_RegArchivosEjecucionPpto(obj)
        codreturn = obj.Codreturn

    End Sub

    Private _lista_dnis As String = ""

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try

            If (txtdescripcion.Text.Length = 0) Then
                msj_advert("Ingrese la Descripción")
                Return
            ElseIf (txtcantpersonas.Text.Length = 0) Then
                msj_advert("Ingrese la Cantidad de Personas")
            Else
                Guardar()
                EliminarDatos()

                If (dtgarchivos.Rows.Count > 0) Then
                    For i = 0 To dtgarchivos.Rows.Count - 1
                        RegistrarArchivos(dtgarchivos.Rows(i).Cells(0).Value.ToString, dtgarchivos.Rows(i).Cells(2).Value.ToString, dtgarchivos.Rows(i).Cells(4).Value)
                    Next
                End If

                msj_ok("GUARDADO CORRECTAMENTE")
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub ListarPartidas()
        Dim cn_subareas As New CnSubAreas
        Dim obj As New CoSubAreas
        obj.Codarea = VP_CodAreaUsuario

        Dim tb As New DataTable
        tb = cn_subareas.Cn_v1_ConsultarPptos(obj)
        tb.TableName = "tmp"
        With cbxpartida
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Sub ConsultarQueja()
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Codigo = codigo
            Dim ds As New DataSet
            ds = cn.Cn_v1_Consultar_EjecucionPpto_x_codigo(obj).Copy
            ds.DataSetName = "tmp"

            With ds.Tables(0)
                txtemisor.Text = .Rows(0)(0).ToString()
                txtemisor.AccessibleDescription = .Rows(0)(1).ToString()
                dtfecha1.Value = .Rows(0)(2).ToString()
                VP_CodAreaUsuario = .Rows(0)(3).ToString()
                ListarPartidas()
                cbxpartida.Value = .Rows(0)(4).ToString()
                txtconcepto.AccessibleDescription = .Rows(0)(5).ToString()
                txtconcepto.Text = .Rows(0)(6).ToString()
                txtlinea.Text = .Rows(0)(7).ToString()
                txtaccion.Text = .Rows(0)(8).ToString()
                txtindicadores.Text = .Rows(0)(9).ToString()
                txtdescripcion.Text = .Rows(0)(10).ToString()
                txttipodoc.Text = .Rows(0)(11).ToString()
                txtnumdoc.Text = .Rows(0)(12).ToString()
                txtimporte.Text = .Rows(0)(13).ToString()
                txtcantpersonas.Text = .Rows(0)(14).ToString()
            End With


            For i = 0 To ds.Tables(1).Rows.Count - 1
                AgregarArchivo(
                ds.Tables(1).Rows(i)(0).ToString(),
                ds.Tables(1).Rows(i)(0).ToString(),
                ds.Tables(1).Rows(i)(1).ToString(),
                ds.Tables(1).Rows(i)(2)
                )
            Next
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Listar_Tablas_Maestras()

        TablaTmpArchivos()

        dtfecha1.Value = Now()
        If (codigo <> 0) Then
            ConsultarQueja()
        End If


    End Sub


    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_NewRegist = False
        Dispose()
    End Sub


    Private Sub txtduracion_KeyPress(sender As Object, e As KeyPressEventArgs)
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub cbxcentro_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs)
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Descripción"
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxtipo_curso_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs)
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Descripción"
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Function Validar_Archivo(item As String) As Boolean
        Dim v As Boolean = False
        If (dtgarchivos.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgarchivos.Rows.Count - 1
                If (item = dtgarchivos.Rows(i).Cells(0).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function

    Private Sub dtgarchivos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgarchivos.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Archivo"
                .Columns(0).Width = 200
                .Columns(1).Header.Caption = "Extención"
                .Columns(1).Width = 200

                .Columns("Ver").Header.Caption = "Ver"
                .Columns("Ver").Width = 80
                .Columns("Ver").Style = UltraWinGrid.ColumnStyle.Button
                .Columns("Ver").CellButtonAppearance.Image = My.Resources.impresora_distrinort
                .Columns("Ver").ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                .Columns(4).Hidden = True
            End With
        Catch ex As Exception
            'basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtgarchivos_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgarchivos.ClickCellButton
        Try
            With dtgarchivos

                If (e.Cell.Column.Key = "Ver") Then

                    Dim pdfData As Byte() = DirectCast(.ActiveRow.Cells(4).Value, Byte())
                    If pdfData IsNot Nothing AndAlso pdfData.Length > 0 Then
                        Dim tempFilePath As String = dtgarchivos.ActiveRow.Cells(0).Value.ToString

                        File.WriteAllBytes(tempFilePath, pdfData)
                        Process.Start(tempFilePath) ' Abre el archivo PDF con la aplicación predeterminada
                    Else
                        MessageBox.Show("No se encontró el archivo")
                    End If
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub



    Private Sub PictureBox3_Click(sender As Object, e As EventArgs) Handles btnadjuntar.Click
        Dim openFileDialog As New OpenFileDialog()

        openFileDialog.Filter = "Archivos Permitidos (*.pdf;*.doc;*.docx;*.png;*.jpg;*.jpeg)|*.pdf;*.doc;*.docx;*.png;*.jpg;*.jpeg"
        openFileDialog.Title = "Selecciona un archivo"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Dim selectedFilePath As String = openFileDialog.FileName
            txtarchivo.Text = selectedFilePath
        End If

    End Sub
    Sub AgregarArchivo(nombre As String, archivo As String, extencion As String, bytes As Byte())
        Dim dr As DataRow = Dttmp_archivos.NewRow
        dr(0) = nombre
        dr(1) = archivo
        dr(2) = extencion
        dr(3) = "Ver"
        dr(4) = bytes
        Dttmp_archivos.Rows.Add(dr)
        Dttmp_archivos.AcceptChanges()
        dtgarchivos.DataSource = Dttmp_archivos
        'dtfecha.Enabled = False
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnagregar_archivo.Click
        Try
            If (txtnombrearchivo.Text = "") Then
                msj_advert("Ingrese el Nombre")
            ElseIf (txtarchivo.Text = "") Then
                msj_advert("Seleccione el Archivo")
            Else
                If (Validar_Archivo(txtnombrearchivo.Text) = True) Then
                    msj_advert("Ya fue Agregado a la Lista")
                    txtnombrearchivo.Clear()
                    txtarchivo.Clear()
                Else
                    AgregarArchivo(txtnombrearchivo.Text, txtarchivo.Text, Path.GetExtension(txtarchivo.Text).ToString.Replace(".", "").ToUpper, File.ReadAllBytes(txtarchivo.Text))
                    txtnombrearchivo.Clear()
                    txtarchivo.Clear()
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub AbrirForm_Emisor()
        Dim F As New v1_FrmBusquedaUsuarios
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            txtemisor.AccessibleDescription = VP_DniResponsable
            txtemisor.Text = VP_Responsable
            ListarPartidas()
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        AbrirForm_Emisor()
    End Sub

    Sub AbrirForm_Productos()
        Dim F As New v1_FrmBusquedaConceptosxPpto
        F.codppto = cbxpartida.Value
        F.ShowDialog()
    End Sub
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        AbrirForm_Productos()

        txtconcepto.AccessibleDescription = VP_Concepto_Id
        txtconcepto.Text = VP_Concepto
        txtaccion.Text = VP_Concepto_AccionEstratejica
        txtindicadores.Text = VP_Concepto_Indicadores
        txtlinea.Text = VP_Concepto_LineaAccion
    End Sub

    Private Sub txtcantpersonas_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcantpersonas.KeyPress
        basicas.ValidarNumeros(e)
    End Sub
End Class