Imports System.Data
Imports System.Diagnostics
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Public Class v1_FrmVerArchivosMovCta
    Public codigo As Integer = 0
    Private DtPedidosProd As New DataTable("TempDetProd")
    Private codreturn As Integer
    Public Dttmp_archivos As New DataTable("Dttmp_archivos")
    Public tipocta As String = ""


    Sub ConsultarxCodigo()
        Dim obj As New CoMovInventario
        Dim cn As New CnMovInventario
        obj.Codigo = codigo
        Dim ds As New DataSet
        ds.DataSetName = "tmp"
        ds = cn.Cn_ConsultarOrdenesMovimientoCtaxCodigo(obj).Copy

        For i = 0 To ds.Tables(2).Rows.Count - 1
            With ds.Tables(2)
                AgregarArchivo(
           .Rows(i)(0).ToString(),
           .Rows(i)(1).ToString(),
           .Rows(i)(1).ToString(),
                 .Rows(i)(2).ToString(),
            .Rows(i)(3)
            )
            End With
        Next
    End Sub
    Sub AgregarArchivo(tipo As String, nombre As String, archivo As String, extencion As String, bytes As Byte())
        Dim dr As DataRow = Dttmp_archivos.NewRow
        dr(0) = tipo
        dr(1) = nombre
        dr(2) = archivo
        dr(3) = extencion
        dr(4) = "Ver"
        dr(5) = bytes
        Dttmp_archivos.Rows.Add(dr)
        Dttmp_archivos.AcceptChanges()
        dtgarchivos.DataSource = Dttmp_archivos
        'dtfecha.Enabled = False
    End Sub
    Sub TablaTmpArchivos()
        Try
            Dttmp_archivos = New DataTable("Dttmp_archivos")
            Dttmp_archivos.Columns.Add("Tipo", GetType(String))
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
    Private Sub v1_FReg_MovimientoInventario_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cbxtipodocunto_adjunto.SelectedIndex = 0

        TablaTmpArchivos()
        If (codigo <> 0) Then
            ConsultarxCodigo()
        End If
        If (tipocta = "PC") Then
            Me.Text = "NUEVA CUENTA POR COBRAR"
        Else
            Me.Text = "NUEVA CUENTA POR PAGAR"
        End If
    End Sub



    Sub Guardar()

        EliminarDatos()

        If (dtgarchivos.Rows.Count > 0) Then
            For i = 0 To dtgarchivos.Rows.Count - 1
                RegistrarArchivos(dtgarchivos.Rows(i).Cells(0).Value.ToString, dtgarchivos.Rows(i).Cells(1).Value.ToString, dtgarchivos.Rows(i).Cells(3).Value.ToString, dtgarchivos.Rows(i).Cells(5).Value)
            Next
        End If

        msj_ok("GUARDADO CORRECTAMENTE")
        VP_Consular = True
        Dispose()
    End Sub
    Sub EliminarDatos()
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_v1_EliminarDatosMovCta(obj)
        codreturn = obj.Codreturn

    End Sub

    Sub RegistrarArchivos(tipo As String, nombre As String, extencion As String, archivo As Byte())
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        obj.Tipo_archivo = tipo
        obj.Descripcion = nombre
        obj.Extension = extencion
        obj.SetArchivo(archivo)
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_v1_RegArchivosMovCta(obj)
        codreturn = obj.Codreturn

    End Sub
    Private Sub btn_guardar_Click(sender As Object, e As EventArgs) Handles btn_guardar.Click
        Try
            If (dtgarchivos.Rows.Count = 0) Then
                msj_advert("No ha ingresado ningun Archivo")
                Return
            Else
                Dim resultado As DialogResult = MessageBox.Show("¿Quieres continuar?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)
                If resultado = DialogResult.OK Then
                    Guardar()
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub TsBtn_Cerrar_Click(sender As Object, e As EventArgs) Handles TsBtn_Cerrar.Click
        Dispose()
    End Sub


    Private Sub btnadjuntar_Click(sender As Object, e As EventArgs) Handles btnadjuntar.Click
        Dim openFileDialog As New OpenFileDialog()

        openFileDialog.Filter = "Archivos Permitidos (*.pdf;*.doc;*.docx;*.png;*.jpg;*.jpeg)|*.pdf;*.doc;*.docx;*.png;*.jpg;*.jpeg"
        openFileDialog.Title = "Selecciona un archivo"

        If openFileDialog.ShowDialog() = DialogResult.OK Then
            Dim selectedFilePath As String = openFileDialog.FileName
            txtarchivo.Text = selectedFilePath
        End If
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

    Private Sub btnagregar_archivo_Click(sender As Object, e As EventArgs) Handles btnagregar_archivo.Click
        Try
            If (txtnombrearchivo.Text = "") Then
                msj_advert("Ingrese el Nombre")
            ElseIf (txtarchivo.Text = "") Then
                msj_advert("Seleccione el Archivo")
            Else
                If (Validar_Archivo(txtnombrearchivo.Text)) Then
                    msj_advert("Ya fue Agregado a la Lista")
                    txtnombrearchivo.Clear()
                    txtarchivo.Clear()
                Else
                    AgregarArchivo(cbxtipodocunto_adjunto.Text, txtnombrearchivo.Text, txtarchivo.Text, Path.GetExtension(txtarchivo.Text).ToString.Replace(".", "").ToUpper, File.ReadAllBytes(txtarchivo.Text))
                    txtnombrearchivo.Clear()
                    txtarchivo.Clear()
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgarchivos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgarchivos.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Tipo"
                .Columns(0).Width = 150
                .Columns(1).Header.Caption = "Archivo"
                .Columns(1).Width = 200
                .Columns(2).Hidden = True
                .Columns(3).Header.Caption = "Extensión"
                .Columns(3).Width = 110

                .Columns("Ver").Header.Caption = "Ver"
                .Columns("Ver").Width = 80
                .Columns("Ver").Style = UltraWinGrid.ColumnStyle.Button
                .Columns("Ver").CellButtonAppearance.Image = My.Resources.impresora_distrinort
                .Columns("Ver").ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                .Columns(5).Hidden = True
            End With
        Catch ex As Exception
            'basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgarchivos_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgarchivos.ClickCellButton
        Try
            With dtgarchivos

                If (e.Cell.Column.Key = "Ver") Then

                    Dim pdfData As Byte() = DirectCast(.ActiveRow.Cells(5).Value, Byte())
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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If (dtgarchivos.Rows.Count > 0) Then
            Dttmp_archivos.Rows.RemoveAt(dtgarchivos.ActiveRow.Index)
            dtgarchivos.DataSource = Dttmp_archivos
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If MsgBox("¿Esta Seguro de Eliminar toda la Lista ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Dttmp_archivos.Clear()
            dtgarchivos.DataSource = Nothing
        End If
    End Sub

End Class