Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Imports ColumnStyle = Infragistics.Win.UltraWinGrid.ColumnStyle

Public Class v1_FReg_MovimientoInventario
    Private tmptbmotivo As New DataTable
    Private tmptbcondicionpago As New DataTable
    Private DtPedidosProd As New DataTable("TempDetProd")
    Sub ListarTablas()
        'Listamos todas las categorias'
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim ds As New DataSet
        ds = cn.Cn_ConsultarTablaMaestraMovInventario(FI_RucEmpresa).Copy
        ds.DataSetName = "tmpds"
        tmptbcondicionpago.TableName = "tmpcondicionpago"
        tmptbcondicionpago = ds.Tables(2).Copy
        tmptbmotivo.TableName = "tmpmotivo"
        tmptbmotivo = ds.Tables(3).Copy


        With cbxtipocambio
            .DataSource = ds.Tables(0)
            .DisplayMember = ds.Tables(0).Columns(1).ColumnName
            .ValueMember = ds.Tables(0).Columns(0).ColumnName
            If (ds.Tables(0).Rows.Count > 0) Then
                .Value = ds.Tables(0).Rows(0)(0)
            End If
        End With

        With cbxalmacen_origen
            .DataSource = ds.Tables(1)
            .DisplayMember = ds.Tables(1).Columns(1).ColumnName
            .ValueMember = ds.Tables(1).Columns(0).ColumnName
            If (ds.Tables(1).Rows.Count > 0) Then
                .Value = ds.Tables(1).Rows(0)(0)
            End If
        End With

        With cbxalmacen_destino
            .DataSource = ds.Tables(1)
            .DisplayMember = ds.Tables(1).Columns(1).ColumnName
            .ValueMember = ds.Tables(1).Columns(0).ColumnName
            If (ds.Tables(1).Rows.Count > 0) Then
                .Value = ds.Tables(1).Rows(0)(0)
            End If
        End With

        CargarCondicionPago()

        CargarMotivos()

        With cbxtipodoc
            .DataSource = ds.Tables(4)
            .DisplayMember = ds.Tables(4).Columns(1).ColumnName
            .ValueMember = ds.Tables(4).Columns(0).ColumnName
            If (ds.Tables(4).Rows.Count > 0) Then
                .Value = ds.Tables(4).Rows(0)(0)
            End If
        End With
    End Sub
    Sub CargarCondicionPago()

        With cbxcondicionpago
            .DataSource = tmptbcondicionpago
            .DisplayMember = tmptbcondicionpago.Columns(1).ColumnName
            .ValueMember = tmptbcondicionpago.Columns(0).ColumnName
            If (tmptbcondicionpago.Rows.Count > 0) Then
                .Value = tmptbcondicionpago.Rows(0)(0)
            End If

        End With
    End Sub
    Sub CargarMotivos()
        If (tmptbmotivo.Rows.Count = 0) Then
            Return
        End If
        Dim v As New DataView
        v.Table = tmptbmotivo
        v.RowFilter = String.Format("tipo='{0}'", IIf(rbtingreso.Checked, "INGRESO", "SALIDA"))

        If (rbtingreso.Checked) Then
            v.RowFilter = String.Format("codmm<>3")
        End If

        With cbxmotivo
            .DataSource = v.ToTable
            .DisplayMember = v.ToTable.Columns(1).ColumnName
            .ValueMember = v.ToTable.Columns(0).ColumnName
            If (v.ToTable.Rows.Count > 0) Then
                .Value = v.ToTable.Rows(0)(0)
            End If
        End With
    End Sub
    Private Sub v1_FReg_MovimientoInventario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtfecha.Value = Now.Date
        ListarTablas()
        CargarTablaDetProd()
        basicas.Formato_Tablas_Grid(Dtg_Listado)
    End Sub


    Private Sub cbxtipocambio_ValueChanged_1(sender As Object, e As EventArgs) Handles cbxtipocambio.ValueChanged
        Try
            If cbxtipocambio.DataSource IsNot Nothing AndAlso cbxtipocambio.ActiveRow IsNot Nothing Then
                txttipocambio.Text = cbxtipocambio.ActiveRow.Cells(2).Value?.ToString()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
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

    Private Sub cbxalmacen_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxalmacen_origen.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Almacenes"
                .Columns(1).Width = 250
                .Columns(2).Hidden = 2
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxalmacen_destino_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxalmacen_destino.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Almacenes"
                .Columns(1).Width = 250
                .Columns(2).Hidden = 2
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxmotivo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxmotivo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Motivos"
                .Columns(1).Width = 250
                .Columns(2).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub rbtsalida_CheckedChanged(sender As Object, e As EventArgs) Handles rbtsalida.CheckedChanged, rbtingreso.CheckedChanged
        CargarMotivos()
    End Sub

    Private Sub ButtonX1_Click(sender As Object, e As EventArgs) Handles btnbuscarcliente.Click
        If (rbtusuario.Checked) Then
            Dim F As New v1_FrmBusquedaPersonas
            F.ShowDialog()
            If (VP_DniResponsable.Length = 0) Then
                msj_advert("No ha Seleccionado Ningún Registro")
            Else
                txtdatos.Text = VP_Responsable
                txtdocidentidad.Text = VP_DniResponsable
            End If
            VP_DniResponsable = ""
            VP_Responsable = ""
        Else
            Dim f As New FrmBuscarEmpresas
            f.ShowDialog()
            If (VP_Empresa.Length = 0) Then
                msj_advert("Seleccione una Empresa")
            Else
                txtdatos.Text = VP_Empresa
                txtdocidentidad.Text = VP_RucEmpresa
            End If
        End If
    End Sub

    Private Sub rbtusuario_CheckedChanged(sender As Object, e As EventArgs) Handles rbtusuario.CheckedChanged, rbtproveedor.CheckedChanged
        txtdatos.Clear()
        txtdocidentidad.Clear()
    End Sub

    Private Sub txtcodprod_KeyDown(sender As Object, e As KeyEventArgs) Handles txtcodprod.KeyDown

        If e.KeyData = Keys.Enter Then

            If (txtcodprod.Text.Trim = "") Then
                BuscarProd()
            Else

                'CargarBusProd()
            End If
        End If
    End Sub
    Sub BuscarPresentaciones(cod As Integer)
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Codigo = cod
            obj.Codalmacen = cbxalmacen_origen.Value
            Dim tbtmp As New DataTable
            tbtmp = cn.Cn_ObtenerPresentacionProductos(obj).Copy
            tbtmp.TableName = "tmp"

            With cbxpresentacion
                .DataSource = tbtmp
                .DisplayMember = tbtmp.Columns(1).ColumnName
                .ValueMember = tbtmp.Columns(0).ColumnName
                If (tbtmp.Rows.Count > 0) Then
                    .Value = tbtmp.Rows(0)(0)
                End If
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub BuscarProd()
        Me.KeyPreview = False
        txtcodprod.Appearance.BackColor = Color.White
        Dim fr As New v1_FBusProductoStock
        fr.salida = rbtsalida.Checked
        fr.codalmacen = cbxalmacen_origen.Value
        fr.ShowDialog()
        'VP_CodProdPres = Dtg_Listado.ActiveRow.Cells(0).Value.ToString
        'VP_CodProd = Dtg_Listado.ActiveRow.Cells(1).Value.ToString
        'VP_Producto = Dtg_Listado.ActiveRow.Cells(6).Value.ToString
        'VP_StockProducto = Dtg_Listado.ActiveRow.Cells(10).Value.ToString
        BuscarPresentaciones(VP_CodProd)
        txtcodprod.Text = VP_CodProd
        txtproducto.Text = VP_Producto
        txtstock.Text = VP_StockProducto
        Me.KeyPreview = True

        VP_CodProdPres = 0
        VP_CodProd = 0
        VP_Producto = ""
        VP_StockProducto = 0

    End Sub


    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        Try

            If txtdocidentidad.Text.Length = 0 Then
                MessageBox.Show("Por Favor! Busque un " & IIf(rbtproveedor.Checked, "Proveedor", "Cliente"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
                txtdocidentidad.Focus()
                Return
            ElseIf txtcodprod.Text.Length = 0 Then
                MessageBox.Show("Por Favor Busque un Producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1)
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
            ElseIf CDec(txtprecio.Text) < 0 Then
                MsgBox("El Precio de Venta no puede Tener el valor menor a 0")
                txtprecio.Focus()
                Return
            Else

                If (rbtsalida.Checked) AndAlso (CDec(txtcantidad.Text) > CDec(txtstock.Text)) Then
                    msj_advert("La Cantidad Ingresada es Mayor al Stock Disponible")
                    txtcantidad.Focus()
                    Return
                End If

                Dim dr As DataRow = DtPedidosProd.NewRow
                dr(0) = txtcodprod.Text
                Dim c As Double
                c = CDbl(txtcantidad.Text.Trim).ToString(F_FormatoDecimales)
                dr(1) = c
                dr(2) = txtproducto.Text.Trim
                dr(3) = cbxpresentacion.Text


                Dim p As Double
                p = CDbl(txtprecio.Text).ToString(F_FormatoDecimales)

                If ckigv.Checked Then
                    dr(4) = p
                    dr(5) = c * p
                ElseIf ckigv.Checked = False Then
                    p = CDbl(txtprecio.Text - (txtprecio.Text / 1.18)).ToString(F_FormatoDecimales)
                    dr(4) = p
                    dr(5) = c * p
                End If
                dr(6) = ckigv.Checked
                dr(7) = cbxpresentacion.Value
                DtPedidosProd.Rows.Add(dr)
                DtPedidosProd.AcceptChanges()
                Dtg_Listado.DataSource = DtPedidosProd
                Dtg_Listado.DataBind()
                CalculaTotal()

                txtcodprod.Text = ""
                txtproducto.Text = ""
                txtprecio.Text = ""
                txtcantidad.Text = ""
                txtstock.Text = ""
                cbxpresentacion.DataSource = Nothing
                grupo_cliente.Enabled = False
                cbxalmacen_origen.Enabled = False
                rbtingreso.Enabled = False
                rbtsalida.Enabled = False
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
        DtPedidosProd.Columns.Add("afectoigv", GetType(Boolean))
        DtPedidosProd.Columns.Add("codpresprod", GetType(Integer))
        DtPedidosProd.Columns.Add("iddetpedpres", GetType(Integer))
        DtPedidosProd.Columns.Add("btneliminar", GetType(String))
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
                .Columns(2).Header.Caption = "Producto"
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
                .Columns(7).Hidden = True
                .Columns(8).Hidden = True
                .Columns(9).Header.Caption = ""
                .Columns(9).Width = 70
                .Columns(9).Style = ColumnStyle.Button
                .Columns(9).CellButtonAppearance.Image = My.Resources.cancel
                .Columns(9).ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always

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
                If (e.Cell.Column.Key = "btneliminar") AndAlso .ActiveRow IsNot Nothing Then
                    Dim CodProd As Integer = CInt(.ActiveRow.Cells(0).Value.ToString)
                    Dim desc As String = .ActiveRow.Cells(2).Value.ToString
                    If MsgBox("¿Esta Seguro de Eliminar el Producto ?" & ChrW(13) & ChrW(13) & " Código  :" & CodProd & ChrW(13) & "Descripción :" & desc, MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                        DtPedidosProd.Rows.RemoveAt(Dtg_Listado.ActiveRow.Index)
                        Dtg_Listado.DataSource = DtPedidosProd
                        'SepararProdAlm()
                        CalculaTotal()
                        If (Dtg_Listado.Rows.Count = 0) Then
                            grupo_cliente.Enabled = True
                            cbxalmacen_origen.Enabled = True
                            rbtingreso.Enabled = True
                            rbtsalida.Enabled = True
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
            If ckigv.Checked Then
                txtsubtotal.Text = Math.Round(((total) / (1.18)), F_Redondeo_Decimal).ToString(F_FormatoDecimales)
                txtigv.Text = Math.Round((total) - CDec(txtsubtotal.Text), F_Redondeo_Decimal).ToString(F_FormatoDecimales)
            Else
                txtigv.Text = 0
                txtsubtotal.Text = 0

            End If

            If ckigv.Checked Then
                txttotal.Text = (CDec(txtsubtotal.Text) + CDec(txtigv.Text)).ToString(F_FormatoDecimales)
            Else
                txttotal.Text = total.ToString(F_FormatoDecimales)
                txtsubtotal.Text = total.ToString(F_FormatoDecimales)
            End If
        Else
            txtsubtotal.Text = "0.00"
            txttotal.Text = "0.00"
            txtigv.Text = "0.00"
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
                    array_valvulas = array_valvulas & Dtg_Listado.Rows(i).Cells(7).Value.ToString.Trim & "+" & Dtg_Listado.Rows(i).Cells(1).Value.ToString.Replace(".", "_") & "+" & Dtg_Listado.Rows(i).Cells(4).Value.ToString.Replace(".", "_") & ","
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
        obj.CodTipoDoc = cbxtipodoc.Value
        obj.Numdocidentidad = txtdocidentidad.Text
        obj.Proveedor = txtdatos.Text
        obj.CodMM = cbxmotivo.Value
        obj.CodCP = cbxcondicionpago.Value
        obj.CodTipoCambio = cbxtipocambio.Value
        obj.TipoMovimiento = IIf(rbtingreso.Checked, "INGRESO", "SALIDA")
        obj.NumeroDocumento = txtnrodoc.Text
        obj.CodAlmacen = cbxalmacen_origen.Value
        obj.DNIUsuario = txtdocidentidad.Text
        obj.FechaDocumento = dtfecha.Value
        obj.DNIUsuario = FI_DniUsuario
        obj.Estado = "A"
        obj.IGV = IIf(ckigv.Checked, 0, 1)
        obj.Total = txttotal.Text
        obj.Subtotal = txtsubtotal.Text
        obj.Observacion = txtobservacion.Text
        obj.Codalm_destino = cbxalmacen_destino.Value
        obj.Lista = creacion_de_arrary()
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_Registrar(obj)
        msj_ok(MensajeBgWk)
        VP_Consular = True
        Dispose()
    End Sub
    Private Sub btn_guardar_Click(sender As Object, e As EventArgs) Handles btn_guardar.Click
        Try
            If (Dtg_Listado.Rows.Count = 0) Then
                msj_advert("No ha ingresado ningun Producto")
                Return
            ElseIf (txtdocidentidad.Text.Length = 0) Then
                msj_advert("No ha ingresado el N° de Documento de Identidad")
                txtdocidentidad.Focus()
                Return
            Else
                If (cbxmotivo.Value = 3 OrElse cbxmotivo.Value = 8) Then
                    If (cbxalmacen_destino.Value = cbxalmacen_origen.Value) Then
                        msj_advert("El Almacen Destino no puede ser el Mismo de Origen")
                        Return
                    End If
                Else
                    If (txtnrodoc.Text.Length = 0) Then
                        msj_advert("No ha ingresado el N° de Documento")
                        txtnrodoc.Focus()
                        Return
                    End If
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

    Private Sub cbxmotivo_ValueChanged(sender As Object, e As EventArgs) Handles cbxmotivo.ValueChanged
        Try
            If (cbxmotivo.Value = 3 OrElse cbxmotivo.Value = 8) Then
                cbxalmacen_destino.Visible = True
                Label6.Visible = True
                cbxcondicionpago.Visible = False
                Label11.Visible = False
                txtnrodoc.Enabled = False
                txtnrodoc.Clear()
                cbxtipodoc.Value = 4
            Else
                txtnrodoc.Enabled = True
                cbxalmacen_destino.Visible = False
                Label6.Visible = False
                cbxcondicionpago.Visible = True
                Label11.Visible = True
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

End Class