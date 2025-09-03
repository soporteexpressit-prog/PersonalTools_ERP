Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win.UltraWinGrid

Public Class FAjusteInventario
    Public codprod As String = ""
    Public Dttmp2 As New DataTable("Temp2")
    Sub TablaTmpItem()
        Try
            Dttmp2 = New DataTable("Temp2")
            Dttmp2.Columns.Add("codnav", GetType(String))
            Dttmp2.Columns.Add("item", GetType(String))
            Dttmp2.Columns.Add("cantidad", GetType(Decimal))
            Dttmp2.Columns.Add("coddet", GetType(Integer))
            Dttmp2.Columns.Add("precio", GetType(Decimal))
            dtgtmp1.DataSource = Dttmp2
            basicas.Formato_Tablas_Grid(dtgtmp1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub AbrirForm_Productos()
        Dim F As New FrmBusquedaItemsInventario
        F.ShowDialog()
        If (VP_ProductoNav.Length <> 0) Then
            If (txtcodnav.Text = VP_CodItem.ToString) Then
                msj_advert("Producto ya fue Agregado a la Lista")
                VP_CodItem = 0
                VP_ProductoNav = ""
                txtcodnav.Text = ""
                txtdescripcion.Text = ""
                AbrirForm_Productos()
            Else
                txtcodnav.Text = VP_CodItem
                txtdescripcion.Text = VP_ProductoNav
            End If
        End If
        VP_ProductoNav = ""
    End Sub
    Private Sub btnbuscar_productos_Click(sender As Object, e As EventArgs)
        AbrirForm_Productos()
    End Sub

    Private Sub rbtpositivo_CheckedChanged(sender As Object, e As EventArgs) Handles rbtpositivo.CheckedChanged, rbtnegativo.CheckedChanged
        If (rbtpositivo.Checked) Then
            txtcomentario.Text = "INGRESO"
            grupo_dnis.Visible = False
            Label9.Visible = False
            cbxmotivo.Visible = False
            Label7.Visible = False
            dtf2.Visible = False
            Label3.Visible = True
            txtprecio.Visible = True
            If (dtgtmp1.Rows.Count > 0) Then
                With dtgtmp1.DisplayLayout
                    With .Bands(0)
                        .Columns(4).Hidden = rbtpositivo.Checked
                    End With
                End With
            End If

        Else
            txtcomentario.Text = "SALIDA"
            grupo_dnis.Visible = True
            Label9.Visible = True
            cbxmotivo.Visible = True
            Label7.Visible = True
            dtf2.Visible = True
            Label3.Visible = False
            txtprecio.Visible = False
        End If
    End Sub
    Function Validar_item(codnav As String) As Boolean
        Dim v As Boolean = False
        If dtgtmp1.Rows.Count = 0 Then
            v = False
        Else
            For i = 0 To dtgtmp1.Rows.Count - 1
                If codnav = dtgtmp1.Rows(i).Cells(0).Value.ToString Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function
    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        If txtcodnav.Text = "" Then
            msj_advert("Seleccione un Item")
        ElseIf txtcantidad.Text.Length = 0 Then
            msj_advert("Cantidad no Válida")
        ElseIf CDec(txtcantidad.Text) = 0 Then
            msj_advert("Cantidad no Válida")
        ElseIf Validar_item(txtcodnav.Text) Then
            msj_advert("Item ya fue agregado a la Lista")

        Else
            If rbtpositivo.Checked Then

                If txtprecio.Text.Length = 0 Then
                    msj_advert("Precio no Válido")
                    Return
                ElseIf CDec(txtprecio.Text) = 0 Then
                    msj_advert("Precio no Válido")
                    Return
                Else
                    AgregarItem()
                    txtcodnav.Clear()
                    txtdescripcion.Clear()
                    txtprecio.Text = "0"
                    txtcantidad.Text = "1"
                End If
            Else
                txtprecio.Text = "0"
                AgregarItem()
                txtcodnav.Clear()
                txtdescripcion.Clear()
                txtprecio.Text = "0"
                txtcantidad.Text = "1"
            End If

        End If
    End Sub
    Sub AgregarItem()
        Dim dr As DataRow = Dttmp2.NewRow
        dr(0) = txtcodnav.Text
        dr(1) = txtdescripcion.Text
        dr(2) = txtcantidad.Text
        dr(3) = 0
        dr(4) = txtprecio.Text
        Dttmp2.Rows.Add(dr)
        Dttmp2.AcceptChanges()
        dtgtmp1.DataSource = Dttmp2
        'dtfecha.Enabled = False
    End Sub
    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        AbrirForm_Productos()
    End Sub

    Private Sub btneliminar_persona_Click(sender As Object, e As EventArgs) Handles btneliminar_item.Click
        If dtgtmp1.Rows.Count > 0 Then
            Dttmp2.Rows.RemoveAt(dtgtmp1.ActiveRow.Index)
            dtgtmp1.DataSource = Dttmp2
            'If (dtgtmp1.Rows.Count = 0) Then
            '    dtfecha.Enabled = True
            'End If
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub btnEliminarLista_Click(sender As Object, e As EventArgs) Handles btnEliminarLista.Click
        If MsgBox("¿Esta Seguro de Eliminar toda la Lista ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Dttmp2.Clear()
            dtgtmp1.DataSource = Nothing
            'dtfecha.Enabled = True
        End If
    End Sub
    Sub listar_motivo()
        Dim cn As New CnInventario
        With cbxmotivo
            .DataSource = cn.Cn_ConsultarMotivos()
            .DisplayMember = "descripcion"
            .ValueMember = "codmi"
        End With
        cbxmotivo.Text = "NINGUNO"
    End Sub
    Private Sub FAjusteInventario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TablaTmpItem()
        listar_motivo()
    End Sub

    Private Sub btnpegar_Click(sender As Object, e As EventArgs) Handles btnpegar.Click
        Dim s As String = Clipboard.GetText()                   'Get clipboard data as a string
        Dim rows As String() = s.Split(ControlChars.NewLine)    'Split into rows
        Dim i, j As Integer                                     'Counters
        'Delete current grid
        If (dgv01.Rows.Count > 0) Then
            dgv01.Rows.Clear()
            'For i = 0 To dgv01.Rows.Count - 1
            '    dgv01.Rows.Remove(dgv01.Rows(i))
            'Next
        End If
        Dim r As Integer = 0
        If rows.Length = 1 Then
            r = 1
        Else
            r = 2
        End If
        Try
            For i = 0 To rows.Length - r
                'Add new row
                If dgv01.Rows.Count < rows.Length Then
                    dgv01.Rows.Add()
                End If
                'Split row into cells
                Dim bufferCell As String() = rows(i).Split(ControlChars.Tab)
                'Copy to grid, cell by cell
                For j = 0 To bufferCell.Length - 1
                    'Remove line feed characters 
                    If bufferCell(j).ToString.Contains(ControlChars.Lf) Then
                        bufferCell(j) = bufferCell(j).ToString.Replace(ControlChars.Lf, "")
                    End If
                    dgv01.Item(j, i).Value = bufferCell(j)
                Next
            Next

            lblnumregistros.Text = "N° Items : " & (dgv01.Rows.Count).ToString
        Catch
            MessageBox.Show("Error al copiar los datos " & ControlChars.NewLine & "El número de columnas será máx. " & dgv01.ColumnCount)
        End Try
    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        dgv01.Rows.Clear()
        lblnumregistros.Text = "N° Items a Filtrar : N° 0"
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub
    Dim _lista_dnis As String = ""
    Function creacion_de_arrary_dnis() As String
        Dim array_valvulas As String = ""
        If dgv01.Rows.Count = 0 Then
            array_valvulas = "0"
        Else
            For i = 0 To dgv01.Rows.Count - 1
                If dgv01.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0 Then
                    array_valvulas = array_valvulas & dgv01.Rows(i).Cells(0).Value.ToString.Trim & ","
                End If
            Next
            If dgv01.Rows.Count = 1 Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Private _lista_items As String = ""
    Function creacion_de_arrary() As String

        Dim array_valvulas As String = ""
        If dtgtmp1.Rows.Count = 0 Then
            array_valvulas = "0"
        Else
            For i = 0 To dtgtmp1.Rows.Count - 1
                If dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0 Then
                    array_valvulas = array_valvulas & dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim & "+" & dtgtmp1.Rows(i).Cells(2).Value.ToString.Replace(".", "_") & "+" & dtgtmp1.Rows(i).Cells(3).Value.ToString.Replace(".", "_") & ","
                End If
            Next
            If dtgtmp1.Rows.Count = 1 Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        Try
            If txtcantidad.Text.Length = 0 Then
                msj_advert("Ingrese una Cantidad")
                Return
            ElseIf CDec(txtcantidad.Text) = 0 Then
                msj_advert("Ingrese una Cantidad")
                Return
            ElseIf txtcomentario.Text.Length = 0 Then
                msj_advert("Ingrese un Comentario")
                Return
            Else
                _lista_dnis = creacion_de_arrary_dnis()
                _lista_items = creacion_de_arrary()
                If rbtpositivo.Checked Then
                    If _lista_dnis = "" Then
                        msj_advert("No ha Ingresado los Dnis")
                    End If
                Else
                    If _lista_dnis = "" Then
                        msj_advert("No ha Ingresado los Dnis")
                    End If
                End If

                Dim cn As New CnInventario
                Dim msm As String = ""
                msm = cn.Cn_GuardarAjuste(IIf(rbtpositivo.Checked, "I", "S"), codprod, IIf(rbtmotupe.Checked, "TRUJILLO", "OLMOS"), FI_DniUsuario, txtcomentario.Text, _lista_dnis, _lista_items, dtf1.Value.ToShortDateString, dtf2.Value.ToShortDateString, cbxmotivo.SelectedValue)
                If (msm = "OK") Then
                    msj_ok("REGISTRADO CORRECTAMENTE")
                    VP_NewRegist = True
                    Dispose()
                Else
                    msj_advert(msm)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgtmp1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtmp1.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Header.Caption = "Item"
                .Columns(1).Width = 250
                .Columns(2).Header.Caption = "Cantidad"
                .Columns(3).Hidden = True
                .Columns(4).Header.Caption = "Precio"
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub txtprecio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtprecio.KeyPress, txtcantidad.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub
End Class