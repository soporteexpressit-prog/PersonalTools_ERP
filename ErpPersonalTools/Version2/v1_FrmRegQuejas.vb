Imports System.Data
Imports System.Diagnostics
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmRegQuejas
    Public codigo As Integer = 0
    Dim ds As New DataSet

    Public Dttmp_testigos As New DataTable("Dttmp_testigos")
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
    Public Dttmp_otros As New DataTable("Dttmp_otros")
    Sub TablaTmpOtros()
        Try
            ' Create Columns
            Dttmp_otros = New DataTable("Dttmp_otros")
            Dttmp_otros.Columns.Add("dni", GetType(String))
            Dttmp_otros.Columns.Add("datos", GetType(String))
            dtgotros.DataSource = Dttmp_otros
            basicas.Formato_Tablas_Grid(dtgotros)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Public Dttmp_evidencias As New DataTable("Dttmp_evidencias")
    Sub TablaTmpEvidencias()
        Try
            ' Create Columns
            Dttmp_evidencias = New DataTable("Dttmp_evidencias")
            Dttmp_evidencias.Columns.Add("Descripcion", GetType(String))
            dtgevidencias.DataSource = Dttmp_evidencias
            basicas.Formato_Tablas_Grid(dtgevidencias)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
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
        Dim obj As New Co_Capacitacion With {
            .Codigo = codigo,
            .Dniemisor = txtemisor.AccessibleDescription,
            .Dnisolicitante = txtsolicitante.AccessibleDescription,
            .Codsede = cbxsede.Value,
            .Codcomunidad = cbxcomunidad.Value,
            .Descripcion = txtdescripcion.Text,
            .Mediorecepcion = cbxmediorecepcion.Text,
            .Tipoqueja1 = cbxtipoquejas.Text,
            .Tipoqueja2 = cbxtipoquejaafectacion.Text,
            .Fecha1 = dtfecha1.Value,
            .Fecha2 = dtfecha2.Value,
            .Estado = cbxestado.Text,
            .Derivado = cbxderivado.Text,
            .Respuesta = txtrespuesta.Text,
            .Comentario = txtcomentario.Text,
            .Fecha3 = dtfecha3.Value,
            .Dniuser = FI_DniUsuario,
            .Rucempresa = FI_RucEmpresa
        }
        Dim MensajeBgWk As String = la.Cn_v1_RegistrarQueja(obj)
        codreturn = obj.Codreturn
        msj_ok(MensajeBgWk)

    End Sub


    Sub EliminarDatos()
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        la.Cn_v1_EliminarDatosQueja(obj)
        codreturn = obj.Codreturn

    End Sub
    Sub RegistrarTestigos(dni As String)
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        obj.Dniuser = dni
        la.Cn_v1_RegTestigoQueja(obj)
        codreturn = obj.Codreturn
    End Sub
    Sub RegistrarOtrosIndividuos(dni As String)
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        obj.Dniuser = dni
        la.Cn_v1_RegOtrosIndividuosQueja(obj)
        codreturn = obj.Codreturn
    End Sub
    Sub RegistrarEvidencia(descripcion As String)
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        obj.Descripcion = descripcion
        la.Cn_v1_RegEvidenciaQueja(obj)
        codreturn = obj.Codreturn
    End Sub

    Sub RegistrarArchivos(nombre As String, extencion As String, archivo As Byte())
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion With {
            .Codigo = codreturn,
            .Descripcion = nombre,
            .Extension = extencion
        }
        obj.SetArchivo(archivo)
        la.Cn_v1_RegArchivosQueja(obj)
        codreturn = obj.Codreturn
    End Sub

    Private _lista_dnis As String = ""
    Function creacion_de_arrary() As String

        Dim array_valvulas As String = ""
        If (dtgtestigos.Rows.Count = 0) Then
            array_valvulas = "0"
        Else
            For i = 0 To dtgtestigos.Rows.Count - 1
                If (dtgtestigos.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0) Then
                    array_valvulas = array_valvulas & dtgtestigos.Rows(i).Cells(0).Value.ToString.Trim & "+" & dtgtestigos.Rows(i).Cells(2).Value.ToString & ","
                End If
            Next
            If (dtgtestigos.Rows.Count = 1) Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (txtdescripcion.Text.Length = 0) Then
                msj_advert("Ingrese la Descripción")
            Else
                Guardar()
                EliminarDatos()

                If (dtgtestigos.Rows.Count > 0) Then
                    For i = 0 To dtgtestigos.Rows.Count - 1
                        RegistrarTestigos(dtgtestigos.Rows(i).Cells(0).Value.ToString)
                    Next
                End If

                If (dtgotros.Rows.Count > 0) Then
                    For i = 0 To dtgotros.Rows.Count - 1
                        RegistrarOtrosIndividuos(dtgotros.Rows(i).Cells(0).Value.ToString)
                    Next
                End If

                If (dtgevidencias.Rows.Count > 0) Then
                    For i = 0 To dtgevidencias.Rows.Count - 1
                        RegistrarEvidencia(dtgevidencias.Rows(i).Cells(0).Value.ToString)
                    Next
                End If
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

    Sub ListarSede()
        Dim cn_areas As New CnAreas
        ToolStrip1.Enabled = True
        Dim obj As New CoAreas
        obj.Ruc = FI_RucEmpresa

        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarSedes(obj)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Sede"
        With cbxsede
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(1)
            End If
        End With
    End Sub
    Sub ListarComunidades()
        Dim cn_subareas As New CnSubAreas
        Dim obj As New CoSubAreas
        obj.Descripcion = ""
        obj.Codarea = 0

        Dim tb As New DataTable
        tb = cn_subareas.Cn_v1_ConsultarComunidades(obj)
        tb.TableName = "tmp"
        With cbxcomunidad
            .DataSource = tb
            .DisplayMember = tb.Columns(3).ColumnName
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
            ds = cn.Cn_v1_Consultar_Queja_x_codigo(obj).Copy
            ds.DataSetName = "tmp"

            With ds.Tables(0)
                dtfecha1.Value = .Rows(0)(0).ToString()
                dtfecha2.Value = .Rows(0)(1).ToString()
                txtemisor.AccessibleDescription = .Rows(0)(2).ToString()
                txtemisor.Text = .Rows(0)(3).ToString()
                txtsolicitante.AccessibleDescription = .Rows(0)(4).ToString()
                txtsolicitante.Text = .Rows(0)(5).ToString()
                cbxsede.Text = .Rows(0)(6).ToString()
                cbxcomunidad.Text = .Rows(0)(7).ToString()
                txtdescripcion.Text = .Rows(0)(8).ToString()
                cbxmediorecepcion.Text = .Rows(0)(9).ToString()
                cbxtipoquejas.Text = .Rows(0)(10).ToString()
                cbxtipoquejaafectacion.Text = .Rows(0)(11).ToString()
                cbxestado.Text = .Rows(0)(12).ToString()
                cbxderivado.Text = .Rows(0)(13).ToString()

                txtrespuesta.Text = .Rows(0)(14).ToString()
                txtcomentario.Text = .Rows(0)(15).ToString()
                dtfecha3.Value = .Rows(0)(16).ToString()
            End With

            For i = 0 To ds.Tables(1).Rows.Count - 1
                AgregarTestigos(ds.Tables(1).Rows(i)(0).ToString(), ds.Tables(1).Rows(i)(1).ToString())
            Next

            For i = 0 To ds.Tables(2).Rows.Count - 1
                AgregarOtros(ds.Tables(2).Rows(i)(0).ToString(), ds.Tables(2).Rows(i)(1).ToString())
            Next

            For i = 0 To ds.Tables(3).Rows.Count - 1
                AgregarEvidencia(ds.Tables(3).Rows(i)(0).ToString())
            Next

            For i = 0 To ds.Tables(4).Rows.Count - 1
                AgregarArchivo(
                ds.Tables(4).Rows(i)(0).ToString(),
                ds.Tables(4).Rows(i)(0).ToString(),
                ds.Tables(4).Rows(i)(1).ToString(),
                ds.Tables(4).Rows(i)(2)
                )
            Next
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ListarSede()
        ListarComunidades()
        cbxmediorecepcion.SelectedIndex = 0
        cbxtipoquejas.SelectedIndex = 0
        cbxtipoquejaafectacion.SelectedIndex = 0
        Listar_Tablas_Maestras()
        TablaTmpTestigos()
        TablaTmpOtros()
        TablaTmpEvidencias()
        TablaTmpArchivos()
        cbxestado.SelectedIndex = 0
        cbxderivado.SelectedIndex = 0
        dtfecha1.Value = Now()
        dtfecha2.Value = Now()
        dtfecha3.Value = Now()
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


    Sub AgregarTestigos(dni As String, datos As String)
        Dim dr As DataRow = Dttmp_testigos.NewRow
        dr(0) = dni
        dr(1) = datos
        Dttmp_testigos.Rows.Add(dr)
        Dttmp_testigos.AcceptChanges()
        dtgtestigos.DataSource = Dttmp_testigos
        'dtfecha.Enabled = False
    End Sub
    Sub AgregarOtros(dni As String, datos As String)
        Dim dr As DataRow = Dttmp_otros.NewRow
        dr(0) = dni
        dr(1) = datos
        Dttmp_otros.Rows.Add(dr)
        Dttmp_otros.AcceptChanges()
        dtgotros.DataSource = Dttmp_otros
        'dtfecha.Enabled = False
    End Sub
    Sub AgregarEvidencia(evidencia As String)
        Dim dr As DataRow = Dttmp_evidencias.NewRow
        dr(0) = evidencia
        Dttmp_evidencias.Rows.Add(dr)
        Dttmp_evidencias.AcceptChanges()
        dtgevidencias.DataSource = Dttmp_evidencias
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
    Function Validar_Evidencia(item As String) As Boolean
        Dim v As Boolean = False
        If (dtgevidencias.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgevidencias.Rows.Count - 1
                If (item = dtgevidencias.Rows(i).Cells(0).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function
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
    Function Validar_Otros(dni As String) As Boolean
        Dim v As Boolean = False
        If (dtgotros.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgotros.Rows.Count - 1
                If (dni = dtgotros.Rows(i).Cells(0).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function


    Sub AbrirForm_Testigos()
        Dim F As New v1_FrmBusquedaPersonas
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
                AbrirForm_Testigos()
            Else
                txtdni.Text = VP_DniResponsable
                txtdatos.Text = VP_Responsable
                AgregarTestigos(txtdni.Text, txtdatos.Text)
                txtdni.Clear()
                txtdatos.Clear()
            End If
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""

    End Sub
    Sub AbrirForm_OtrosIndividuos()
        Dim F As New v1_FrmBusquedaPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            If Validar_Otros(VP_DniResponsable) Then
                msj_advert("Ya fue Agregado a la Lista")
                VP_DniResponsable = ""
                VP_Responsable = ""
                txtdniotros.Text = ""
                txtdatosotros.Text = ""
                AbrirForm_OtrosIndividuos()
            Else
                txtdniotros.Text = VP_DniResponsable
                txtdatosotros.Text = VP_Responsable
                AgregarOtros(txtdniotros.Text, txtdatosotros.Text)
                txtdniotros.Clear()
                txtdatosotros.Clear()
            End If
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""

    End Sub
    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        AbrirForm_Testigos()
    End Sub

    Private Sub btneliminar_persona_Click(sender As Object, e As EventArgs) Handles btneliminar_persona.Click
        If (dtgtestigos.Rows.Count > 0) Then
            Dttmp_testigos.Rows.RemoveAt(dtgtestigos.ActiveRow.Index)
            dtgtestigos.DataSource = Dttmp_testigos
            'If (dtgtmp1.Rows.Count = 0) Then
            '    dtfecha.Enabled = True
            'End If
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


    Private Sub dtgtmp1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtestigos.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Dni"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Datos"
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            'basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtgotros_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgotros.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Dni"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Datos"
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            'basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtgevidencias_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgevidencias.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Evidencia"
                .Columns(0).Width = 400
            End With
        Catch ex As Exception
            'basicas.controlException(Name, ex)
        End Try
    End Sub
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
    Private Sub btnbuscar_otros_Click(sender As Object, e As EventArgs) Handles btnbuscar_otros.Click
        AbrirForm_OtrosIndividuos()
    End Sub



    Private Sub btneliminar_todos_otros_Click(sender As Object, e As EventArgs) Handles btneliminar_todos_otros.Click
        If MsgBox("¿Esta Seguro de Eliminar toda la Lista ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Dttmp_otros.Clear()
            dtgotros.DataSource = Nothing
        End If
    End Sub

    Private Sub btneliminar_seleccion_otros_Click(sender As Object, e As EventArgs) Handles btneliminar_seleccion_otros.Click
        If (dtgotros.Rows.Count > 0) Then
            Dttmp_otros.Rows.RemoveAt(dtgotros.ActiveRow.Index)
            dtgotros.DataSource = Dttmp_otros
            'If (dtgtmp1.Rows.Count = 0) Then
            '    dtfecha.Enabled = True
            'End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub btnagregar_evidencia_Click(sender As Object, e As EventArgs) Handles btnagregar_evidencia.Click
        If (txtevidencia.Text = "") Then
            msj_advert("Ingrese una Evidencia")
        Else
            If Validar_Evidencia(txtevidencia.Text) Then
                msj_advert("Ya fue Agregado a la Lista")
                txtevidencia.Clear()
            Else
                AgregarEvidencia(txtevidencia.Text)
                txtevidencia.Clear()
            End If


        End If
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
                If Validar_Archivo(txtnombrearchivo.Text) Then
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
        Dim F As New v1_FrmBusquedaPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else

            txtemisor.AccessibleDescription = VP_DniResponsable
            txtemisor.Text = VP_Responsable
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""

    End Sub
    Sub AbrirForm_Solicitante()
        Dim F As New v1_FrmBusquedaPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else

            txtsolicitante.AccessibleDescription = VP_DniResponsable
            txtsolicitante.Text = VP_Responsable
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""

    End Sub
    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        AbrirForm_Emisor()
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        AbrirForm_Solicitante()
    End Sub
End Class