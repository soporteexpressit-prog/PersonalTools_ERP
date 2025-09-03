Imports System.Data
Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports ColumnStyle = Infragistics.Win.UltraWinGrid.ColumnStyle

Public Class v1_FrmRegMovCta
    Public visualizar As Boolean = False
    Public codigo As Integer = 0
    Private DtPedidosProd As New DataTable("TempDetProd")
    Private codreturn As Integer
    Public Dttmp_archivos As New DataTable("Dttmp_archivos")
    Public tipocta As String = ""
    Public codcta_ingreso_referencia As Integer = 0
    Private codtipodoc As Integer = 0
    Sub New(_codtipodoc As Integer)

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().
        codtipodoc = _codtipodoc
    End Sub
    Sub ListarTablas()
        'Listamos todas las categorias'
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim ds As New DataSet
        Dim tipo As String
        If (tipocta = "PC") Then
            tipo = "INGRESO"
        Else
            tipo = "EGRESO"
        End If
        ds = cn.Cn_ListarTablasMaestraMovCta(FI_RucEmpresa, tipo).Copy
        ds.DataSetName = "tmpds"

        With cbxtipocambio
            .DataSource = ds.Tables(0)
            .DisplayMember = ds.Tables(0).Columns(1).ColumnName
            .ValueMember = ds.Tables(0).Columns(0).ColumnName
            If (ds.Tables(0).Rows.Count > 0) Then
                .Value = ds.Tables(0).Rows(0)(0)
            End If
        End With


        With cbxsede
            .DataSource = ds.Tables(1)
            .DisplayMember = ds.Tables(1).Columns(1).ColumnName
            .ValueMember = ds.Tables(1).Columns(0).ColumnName
            If (ds.Tables(1).Rows.Count > 0) Then
                .Value = ds.Tables(1).Rows(0)(0)
            End If
        End With

        With cbxcondicionpago
            .DataSource = ds.Tables(2)
            .DisplayMember = ds.Tables(2).Columns(1).ColumnName
            .ValueMember = ds.Tables(2).Columns(0).ColumnName
            If (ds.Tables(2).Rows.Count > 0) Then
                .Value = ds.Tables(2).Rows(0)(0)
            End If
        End With

        With cbxproyecto
            .DataSource = ds.Tables(3)
            .DisplayMember = ds.Tables(3).Columns(1).ColumnName
            .ValueMember = ds.Tables(3).Columns(0).ColumnName
            If (ds.Tables(3).Rows.Count > 0) Then
                .Value = ds.Tables(3).Rows(0)(0)
            End If
        End With
        Dim v As New DataView
        ds.Tables(4).TableName = "tmp"
        v.Table = ds.Tables(4).Copy

        If (codtipodoc = 0 AndAlso tipocta <> "") Then
            v.RowFilter = "codtipodoc<>7"
        End If
        With cbxtipodoc
            .DataSource = v.ToTable
            .DisplayMember = v.ToTable.Columns(1).ColumnName
            .ValueMember = v.ToTable.Columns(0).ColumnName
            If (v.ToTable.Rows.Count > 0) Then
                If (codtipodoc = 0) Then
                    .Value = v.ToTable.Rows(0)(0)
                    .Enabled = True
                Else
                    .Value = codtipodoc
                    .Enabled = False
                End If

            End If
        End With
    End Sub
    Sub ConsultarxCodigo()
        Dim obj As New CoMovInventario
        Dim cn As New CnMovInventario
        obj.Codigo = codigo
        Dim ds As New DataSet
        ds.DataSetName = "tmp"
        ds = cn.Cn_ConsultarOrdenesMovimientoCtaxCodigo(obj).Copy

        For Each fila As DataRow In ds.Tables(0).Rows
            txtserie.Text = fila(5).Substring(0, Math.Min(fila(5).Length, 4))
            txtcorrelativo.Text = If(fila(5).Length > 5, fila(5).Substring(5), "")

            cbxsede.Text = fila(10).ToString
            cbxproyecto.Text = fila(9).ToString
            cbxcondicionpago.Text = fila(11).ToString
            txtresponsable.AccessibleDescription = fila(5).ToString
            txtresponsable.Text = fila(6).ToString

            txtproveedor.AccessibleDescription = fila(7).ToString
            txtproveedor.Text = fila(8).ToString

            txtobservacion.Text = fila(12).ToString
            dtfecha.Value = fila(2).ToString
        Next
        For Each fila As DataRow In ds.Tables(1).Rows
            Agregar(fila(2).ToString, fila(3).ToString, fila(5).ToString, fila(6).ToString, fila(7).ToString)
        Next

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
        dtfecha.Value = Now.Date
        cbxtipodocunto_adjunto.SelectedIndex = 0
        ListarTablas()
        CargarTablaDetProd()
        TablaTmpArchivos()
        basicas.Formato_Tablas_Grid(Dtg_Listado)
        basicas.ListarFormaPago(cbxformapago)

        If (codigo <> 0) Then
            ConsultarxCodigo()
        End If
        If (tipocta = "PC") Then
            If (codtipodoc = 2) Then
                Me.Text = "NUEVA FACTURA"
            Else
                Me.Text = "NUEVA CUENTA POR COBRAR"
            End If
        Else
            Me.Text = "NUEVA CUENTA POR PAGAR"
        End If

        If (visualizar) Then
            btn_guardar.Enabled = False
        Else
            btn_guardar.Enabled = True
        End If
    End Sub



    'Sub ObtenerFechaVenc()
    '    Try
    '        If (tmptbcondicionpago.Rows.Count = 0) Then
    '            Return
    '        End If
    '        Txt_Vence.Text = (DateAdd(DateInterval.Day, cbxcondicionpago.ActiveRow.Cells(2).Value, CDate(dtfecha.Value))).ToString("dd/MM/yyyy")
    '    Catch ex As Exception
    '        basicas.controlException(Name, ex)
    '    End Try
    'End Sub

    Private Sub cbxalmacen_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxsede.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Sedes"
                .Columns(1).Width = 250
                .Columns(2).Hidden = 2
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxmotivo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxproyecto.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Proyectos"
                .Columns(1).Width = 450
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub




    Sub BuscarConcepto()
        Me.KeyPreview = False
        txtcodprod.Appearance.BackColor = Color.White
        If (tipocta = "PC") Then
            VP_TipoConceptoOS = "INGRESO"
        Else
            VP_TipoConceptoOS = "EGRESO"
        End If
        Dim fr As New v1_FrmBuscarConceptos
        fr.ShowDialog()
        txtcodprod.Text = VP_CodProd
        txtcodprod.AccessibleDescription = VP_CodProdPres
        txtproducto.Text = VP_Producto
        Me.KeyPreview = True

        VP_CodProd = 0
        VP_CodProdPres = 0
        VP_Producto = ""

    End Sub


    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        Try

            If txtresponsable.Text.Length = 0 Then
                MessageBox.Show("Por Favor! Busque un Responsable", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                txtresponsable.Focus()
                Return
            ElseIf txtcodprod.Text.Length = 0 Then
                MessageBox.Show("Por Favor Busque un Concepto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                txtcodprod.Focus()
                Return
            ElseIf txtcodprod.AccessibleDescription = 0 Then
                MessageBox.Show("Por Favor Busque un Concepto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                txtcodprod.Focus()
                Return
            ElseIf txtcantidad.Text.Trim.Length = 0 Then
                MessageBox.Show("Por Favor Ingrese la Cantidad", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                txtcantidad.Select()
                Return
            ElseIf txtcantidad.Text = 0 Then
                MessageBox.Show("Por Favor Ingrese la Cantidad Correctamente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                txtcantidad.Select()
                Return
            ElseIf txtprecio.Text.Trim.Length = 0 Then
                MsgBox("Por Favor Ingrese el Precio")
                txtprecio.Focus()
                Return
            Else

                Agregar(txtcodprod.AccessibleDescription, txtproducto.Text, CDbl(txtcantidad.Text.Trim), CDbl(txtprecio.Text.Trim), txtdetalle.Text)

                txtcodprod.Text = ""
                txtproducto.Text = ""
                txtprecio.Text = ""
                txtcantidad.Text = "1"
                grupo_cliente.Enabled = False
                cbxsede.Enabled = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Sub Agregar(codigo As Integer, producto As String, cantidad As Decimal, precio As Decimal, detalle As String)
        Dim dr As DataRow = DtPedidosProd.NewRow


        dr(0) = codigo
        dr(1) = cantidad
        dr(2) = producto
        dr(3) = "UND"
        dr(4) = precio
        dr(5) = cantidad * precio
        dr(6) = 0
        dr(7) = "Eliminar"
        dr(8) = IIf(detalle.Trim.Length = 0, "NINGUNO", detalle)
        DtPedidosProd.Rows.Add(dr)
        DtPedidosProd.AcceptChanges()
        Dtg_Listado.DataSource = DtPedidosProd
        Dtg_Listado.DataBind()
        CalculaTotal()
    End Sub
    Sub CargarTablaDetProd()
        ' Create Columns
        DtPedidosProd = New DataTable("TempDetProd")
        DtPedidosProd.Columns.Add("codprod", GetType(Integer)) '0
        DtPedidosProd.Columns.Add("cantidad", GetType(Decimal))
        DtPedidosProd.Columns.Add("producto", GetType(String))
        DtPedidosProd.Columns.Add("unidad", GetType(String))
        DtPedidosProd.Columns.Add("precunit", GetType(Decimal))
        DtPedidosProd.Columns.Add("subtotal", GetType(Decimal))
        DtPedidosProd.Columns.Add("iddetpedpres", GetType(Integer))
        DtPedidosProd.Columns.Add("btneliminar", GetType(String))
        DtPedidosProd.Columns.Add("detalle", GetType(String))
        Dtg_Listado.DataSource = DtPedidosProd
    End Sub
    Private Sub Dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles Dtg_Listado.InitializeLayout
        Try
            e.Layout.Bands(0).Override.CellClickAction = CellClickAction.CellSelect
            With e.Layout.Bands(0)
                .Override.AllowUpdate = DefaultableBoolean.True
                .Columns(0).Width = 40
                .Columns(0).Header.Caption = "Codigo"
                .Columns(1).Width = 60
                .Columns(1).Header.Caption = "Cantidad"
                .Columns(1).Format = F_FormatoDecimales
                .Columns(1).Style = ColumnStyle.Double
                .Columns(1).Style = ColumnStyle.DoublePositiveWithSpin
                .Columns(1).CellAppearance.TextHAlign = HAlign.Right
                .Columns(2).Width = 300
                .Columns(2).Header.Caption = "Concepto"
                .Columns(3).Width = 80
                .Columns(3).Header.Caption = "Unidad"
                .Columns(4).CellActivation = Activation.ActivateOnly
                .Columns(4).Style = ColumnStyle.DoublePositiveWithSpin
                .Columns(4).CellClickAction = CellClickAction.CellSelect
                .Columns(4).Width = 65
                .Columns(4).Header.Caption = "Prec.Unit."
                .Columns(4).CellAppearance.TextHAlign = HAlign.Right
                .Columns(4).Format = F_FormatoDecimales
                .Columns(5).Width = 80
                .Columns(5).Header.Caption = "Sub Total"
                .Columns(5).CellAppearance.TextHAlign = HAlign.Right
                .Columns(5).Format = F_FormatoDecimales
                .Columns(6).Hidden = True
                .Columns(7).Header.Caption = ""
                .Columns(7).Width = 70
                .Columns(7).Style = ColumnStyle.Button
                .Columns(7).CellButtonAppearance.Image = My.Resources.cancel
                .Columns(7).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
                .Columns(8).Header.Caption = "Detalle"
                .Columns(8).Header.VisiblePosition = 3

            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles Dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub
    'Private Sub Dtg_Listado_KeyDown( sender As Object,  e As KeyEventArgs) Handles Dtg_Listado.KeyDown
    '    If Dtg_Listado.Rows.Count > 0 Then
    '        If Not Dtg_Listado.ActiveRow Is Nothing Then
    '            If IsDBNull(Dtg_Listado.ActiveRow.Cells(0).Value) = False Then
    '                If Dtg_Listado.ActiveRow.Cells(0).Value.ToString <> "" Then


    '                End If
    '            End If
    '        End If
    '    End If
    'End Sub
    Private Sub Dtg_Listado_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles Dtg_Listado.ClickCellButton
        Try
            With Dtg_Listado
                If (e.Cell.Column.Key = "btneliminar") Then
                    If .ActiveRow IsNot Nothing Then
                        Dim CodProd As Integer = CInt(.ActiveRow.Cells(0).Value.ToString)

                        Dim desc As String = .ActiveRow.Cells(2).Value.ToString
                        If MsgBox("¿Esta Seguro de Eliminar el Concepto ?" & ChrW(13) & ChrW(13) & " Código  :" & CodProd & ChrW(13) & "Descripción :" & desc, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                            DtPedidosProd.Rows.RemoveAt(Dtg_Listado.ActiveRow.Index)
                            Dtg_Listado.DataSource = DtPedidosProd
                            'SepararProdAlm()
                            CalculaTotal()
                            If (Dtg_Listado.Rows.Count = 0) Then
                                grupo_cliente.Enabled = True
                            End If
                        End If
                    End If
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Dtg_Listado_Enter(sender As Object, e As EventArgs) Handles Dtg_Listado.Enter
        Try
            If Dtg_Listado.Rows.Count > 0 Then
                Dtg_Listado.ActiveCell = Dtg_Listado.Rows(0).Cells(0)
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Sub CalculaTotal()
        Dim total As Decimal = 0
        If (Dtg_Listado.Rows.Count > 0) Then

            For Each Fila As DataRow In DtPedidosProd.Rows

                total += CDec(Fila(5).ToString)
            Next

            txttotal.Text = total.ToString(F_FormatoDecimales)
        Else
            txttotal.Text = "0.00"
        End If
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

    Private _lista_detalle As String = ""
    Function creacion_de_arrary() As String

        Dim array_valvulas As String = ""
        If (Dtg_Listado.Rows.Count = 0) Then
            array_valvulas = "0"
        Else
            For i = 0 To Dtg_Listado.Rows.Count - 1
                If (Dtg_Listado.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0) Then
                    array_valvulas = array_valvulas & Dtg_Listado.Rows(i).Cells(0).Value.ToString.Trim & "+" & Dtg_Listado.Rows(i).Cells(1).Value.ToString.Replace(".", "_") & "+" & Dtg_Listado.Rows(i).Cells(4).Value.ToString.Replace(".", "_") & "+" & Dtg_Listado.Rows(i).Cells(8).Value.ToString.Replace(".", "_") & ","
                End If
            Next
            If (Dtg_Listado.Rows.Count = 1) Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Sub Guardar()
        Dim la As New CnMovInventario
        Dim obj As New CoMovInventario
        obj.Codigo = codigo
        obj.CodTipoDoc = cbxtipodoc.Value
        obj.NumeroDocumento = txtserie.Text & "-" & txtcorrelativo.Text
        If (txtproveedor.Text.Length = 0) Then
            obj.Ruc = "0"
        Else
            obj.Ruc = txtproveedor.AccessibleDescription
        End If

        obj.Dniresponsable = txtresponsable.AccessibleDescription
        obj.CodMM = cbxproyecto.Value
        obj.CodCP = cbxcondicionpago.Value
        obj.CodTipoCambio = cbxtipocambio.ActiveRow.Cells("codtipcamb").Value
        obj.Codsede = cbxsede.Value
        obj.Codps = cbxproyecto.Value

        obj.CodAlmacen = cbxsede.Value
        obj.DNIUsuario = FI_DniUsuario
        obj.FechaDocumento = dtfecha.Value
        obj.DNIUsuario = FI_DniUsuario
        obj.Total = txttotal.Text
        obj.Observacion = IIf(txtobservacion.Text.Length = 0, "NINGUNO", txtobservacion.Text)
        obj.Lista = creacion_de_arrary()
        obj.Tipocta = tipocta
        obj.Liquidado = IIf(ckliquidado.Checked, "SI", "NO")
        obj.Codfp = cbxformapago.Value
        obj.Nrodocreferencia = txtdocreferencia.Text
        obj.Codcm = VP_CodCm
        obj.Codbanco = IIf(cbxformapago.Value = 1, 0, cbxbanco.Value)
        obj.Codcta_ingreso = codcta_ingreso_referencia
        obj.Igv_condicion = IIf(ckigv.Checked, "S", "N")
        obj.Inversion = IIf(ckinversion.Checked, "S", "N")
        Dim MensajeBgWk As String = la.Cn_RegistrarMovimientoCta(obj)
        codreturn = obj.Codreturn
        If (obj.Coderror = 1) Then
            msj_advert(MensajeBgWk)
        Else
            msj_ok(MensajeBgWk)
            EliminarDatos()

            If (dtgarchivos.Rows.Count > 0) Then
                For i = 0 To dtgarchivos.Rows.Count - 1
                    RegistrarArchivos(dtgarchivos.Rows(i).Cells(0).Value.ToString, dtgarchivos.Rows(i).Cells(1).Value.ToString, dtgarchivos.Rows(i).Cells(3).Value.ToString, dtgarchivos.Rows(i).Cells(5).Value)
                Next
            End If
            VP_Consular = True
            Dispose()
        End If


    End Sub
    Sub EliminarDatos()
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Codigo = codreturn
        la.Cn_v1_EliminarDatosMovCta(obj)
        codreturn = obj.Codreturn

    End Sub

    Sub RegistrarArchivos(tipo As String, nombre As String, extencion As String, archivo As Byte())
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion With {
            .Codigo = codreturn,
            .Tipo_archivo = tipo,
            .Descripcion = nombre,
            .Extension = extencion
        }
        obj.SetArchivo(archivo)
        la.Cn_v1_RegArchivosMovCta(obj)
        codreturn = obj.Codreturn

    End Sub
    Private Sub btn_guardar_Click(sender As Object, e As EventArgs) Handles btn_guardar.Click
        Try
            basicas.ObtenerSaldoCaja(txtsaldo_caja, cbxsede.Value, cbxtipocambio.Value)
            If (ckliquidado.Checked) Then

                If (VP_CodCm = 0 And cbxformapago.Value = 1) Then
                    msj_advert("Para poder liquidar la Cuenta debe tener Aperturada su Caja")
                    Return
                Else
                    If (CDec(txttotal.Text) > CDec(txtsaldo_caja.Text) And cbxformapago.Value = 1 And tipocta = "PP") Then
                        msj_advert("No cuenta con suficiente Dinero en Caja")
                        Return
                    End If
                End If
            End If
            If (Dtg_Listado.Rows.Count = 0) Then
                msj_advert("No ha ingresado ningun Concepto")
                Return
            ElseIf (txtresponsable.Text.Length = 0) Then
                msj_advert("No ha seleccionado al Responsable")
                txtresponsable.Focus()
                Return
            Else

                If (txtserie.Text.Length = 0) Then
                    msj_advert("No ha ingresado la Serie del Documento")
                    txtserie.Focus()
                    Return
                ElseIf (txtcorrelativo.Text.Length = 0) Then
                    msj_advert("No ha ingresado el Correlativo del Documento")
                    txtcorrelativo.Focus()
                    Return
                End If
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

    Private Sub txtcantidad_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcantidad.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub txtprecio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtprecio.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub ButtonX1_Click_1(sender As Object, e As EventArgs) Handles ButtonX1.Click
        Try
            BuscarConcepto()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Try
            If (tipocta = "PC") Then
                VP_TipoProyectosOS = "INGRESO"
            Else
                VP_TipoProyectosOS = "EGRESO"
            End If

            Dim f As New v1_FrmProyectosOrdenesServicios
            VP_NewRegist = True
            VP_Consular = False
            f.ShowDialog()
            If VP_Consular Then
                ListarTablas()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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

    Private Sub txtdetalle_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdetalle.KeyPress
        basicas.ValidarLetrasCasoSql(e)
    End Sub

    Private Sub ckliquidado_CheckedChanged(sender As Object, e As EventArgs) Handles ckliquidado.CheckedChanged
        Try
            If (ckliquidado.Checked) Then
                grupo_liquidación.Enabled = True
            Else
                grupo_liquidación.Enabled = False
            End If
            basicas.ObtenerSaldoCaja(txtsaldo_caja, cbxsede.Value, cbxtipocambio.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnborrar_Click(sender As Object, e As EventArgs) Handles btnborrar.Click
        txtproducto.Clear()
        txtproducto.AccessibleDescription = ""
    End Sub
    Private Sub cbxtipocambio_ValueChanged_1(sender As Object, e As EventArgs) Handles cbxtipocambio.ValueChanged
        Try
            If cbxtipocambio.DataSource IsNot Nothing AndAlso cbxtipocambio.ActiveRow IsNot Nothing Then
                txttipocambio.Text = cbxtipocambio.ActiveRow.Cells(2).Value?.ToString()
                basicas.ObtenerSaldoCaja(txtsaldo_caja, cbxsede.Value, cbxtipocambio.Value)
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
                    Label12.Visible = False
                    cbxbanco.Visible = False
                    Label8.Visible = True
                    txtsaldo_caja.Visible = True
                Else
                    Label12.Visible = True
                    cbxbanco.Visible = True
                    Label8.Visible = False
                    txtsaldo_caja.Visible = False
                End If

            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtcodprod_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcodprod.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) AndAlso txtcodprod.Text.Length > 0 Then
            basicas.ConsultarCuentaxCodigo(txtcodprod, txtproducto)
        End If
    End Sub

    Private Sub cbxbanco_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxbanco.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Banco"
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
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