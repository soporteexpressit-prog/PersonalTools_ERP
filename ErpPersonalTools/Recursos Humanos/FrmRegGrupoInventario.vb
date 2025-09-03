Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmRegGrupoInventario
    Public codigo As Integer = 0
    Public Dttmp2 As New DataTable("Temp2")
    Private cn_data As New CnInventario
    Sub TablaTmpPersonal()
        Try
            ' Create Columns
            Dttmp2 = New DataTable("Temp2")
            Dttmp2.Columns.Add("codnav", GetType(String))
            Dttmp2.Columns.Add("item", GetType(String))
            Dttmp2.Columns.Add("cantidad", GetType(Decimal))
            Dttmp2.Columns.Add("coddet", GetType(Integer))
            dtgtmp1.DataSource = Dttmp2
            basicas.Formato_Tablas_Grid(dtgtmp1)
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

    Sub Guardar()
        Dim la As New CnInventario
        Dim obj As New Co_Inventario

        obj.Lista_item = _lista_items
        obj.Codigo = codigo
        obj.NumDias = txtdias.text
        obj.Descripcion = txtdescripciongrupo.Text
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_Registrar(obj)
        msj_ok(MensajeBgWk)
        VP_NewRegist = True
        Dispose()
    End Sub


    Private _lista_items As String = ""
    Function creacion_de_arrary() As String

        Dim array_valvulas As String = ""
        If (dtgtmp1.Rows.Count = 0) Then
            array_valvulas = "0"
        Else
            For i = 0 To dtgtmp1.Rows.Count - 1
                If (dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0) Then
                    array_valvulas = array_valvulas & dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim & "+" & dtgtmp1.Rows(i).Cells(2).Value.ToString.Replace(".", "_") & "+" & dtgtmp1.Rows(i).Cells(3).Value.ToString.Replace(".", "_") & ","
                End If
            Next
            If (dtgtmp1.Rows.Count = 1) Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (dtgtmp1.Rows.Count = 0) Then
                msj_advert("No ha ingresado ningun Item")
            ElseIf (txtdias.Text.Length = 0) Then
                msj_advert("N° Días no Válido")
            ElseIf (CInt(txtdias.Text) = 0) Then
                msj_advert("N° Días no Válido")
            Else
                _lista_items = creacion_de_arrary()
                Guardar()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TablaTmpPersonal()
        If codigo <> 0 Then
            Consultar_x_codigo()
        End If
    End Sub

    Sub Consultar_x_codigo()
        Try
            Dim set1 As New DataSet
            set1 = CType(cn_data.Cn_Consultar_x_Codigo(codigo), DataSet)
            For Each row As DataRow In set1.Tables(0).Rows
                txtdescripciongrupo.Text = CStr(row(1))
            Next
            dtgtmp1.DataSource = set1.Tables(1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click

        If (dtgtmp1.Rows.Count > 0) Then
            If MsgBox("¿Esta Seguro de Cerrar el Formulario?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                VP_NewRegist = False
                Dispose()
            End If
        Else
            VP_NewRegist = False
            Dispose()
        End If
    End Sub

    Function Validar_item(codnav As String) As Boolean
        Dim v As Boolean = False
        If (dtgtmp1.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgtmp1.Rows.Count - 1
                If (codnav = dtgtmp1.Rows(i).Cells(0).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function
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

    Sub AgregarItem()
        Dim dr As DataRow = Dttmp2.NewRow
        dr(0) = txtcodnav.Text
        dr(1) = txtdescripcion.Text
        dr(2) = txtcantidad.Text
        dr(3) = 0
        Dttmp2.Rows.Add(dr)
        Dttmp2.AcceptChanges()
        dtgtmp1.DataSource = Dttmp2
        'dtfecha.Enabled = False
    End Sub
    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        AbrirForm_Productos()
    End Sub

    Private Sub btneliminar_persona_Click(sender As Object, e As EventArgs) Handles btneliminar_item.Click
        If (dtgtmp1.Rows.Count > 0) Then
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

    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        If (txtcantidad.Text.Length = 0) Then
            msj_advert("Cantidad no Válida")
        ElseIf (txtdescripcion.Text.Length = 0) Then
            msj_advert("Descripción no Válida")
        ElseIf CDec(txtcantidad.Text) = 0 Then
            msj_advert("Cantidad no Válida")
        ElseIf txtcantidad.Text.ToString.Length = 0 Then
            msj_advert("N° Días de Validación no Válida")
        ElseIf Validar_item(txtcodnav.Text) Then
            msj_advert("Item ya fue agregado a la Lista")
        Else
            AgregarItem()
            txtcodnav.Clear()
            txtdescripcion.Clear()
            txtcantidad.Text = "1"
        End If

    End Sub

    Private Sub dtgtmp1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtmp1.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Item"
                .Columns(1).Width = 350
                .Columns(2).Header.Caption = "Cantidad"
                .Columns(2).Width = 100
                .Columns(3).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtcantidad_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcantidad.KeyPress
        basicas.ValidarNumerosDecimalessin_coma(e)
    End Sub

End Class