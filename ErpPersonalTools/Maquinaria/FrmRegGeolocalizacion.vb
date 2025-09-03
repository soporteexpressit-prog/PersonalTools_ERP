Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports Infragistics.Win.UltraWinGrid

Public Class FrmRegGeolocalizacion
    Public codigo As Integer = 0
    Public Dttmp2 As New DataTable("Temp2")
    Private cn_data As New CnInventario
    Sub TablaTmpPersonal()
        Try
            ' Create Columns
            Dttmp2 = New DataTable("Temp2")
            Dttmp2.Columns.Add("latitud", GetType(String))
            Dttmp2.Columns.Add("longitud", GetType(String))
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
        Dim MensajeBgWk As String = la.Cn_RegistrarPuntosGeograficos(codigo, txtlatitud_central.Text, txtlongitud_central.Text, _lista_items.Replace("'", "'").Replace(".", "?").Replace("""", "="))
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
                    array_valvulas = array_valvulas & dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim & "+" & dtgtmp1.Rows(i).Cells(1).Value.ToString.Replace(".", "_") & ","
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
            ElseIf (txtlatitud_central.Text.Length = 0) Then
                msj_advert("No ha Ingresado la Latitud Central")
            ElseIf (txtlongitud_central.Text.Length = 0) Then
                msj_advert("No ha Ingresado la Longitud Central")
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
            set1 = CType(cn_data.Cn_Consultar_x_Codigo_PuntosGeograficos(codigo), DataSet)
            For Each row As DataRow In set1.Tables(0).Rows
                If (CStr(row(2)) = "S") Then
                    txtlatitud_central.Text = CStr(row(0))
                    txtlongitud_central.Text = CStr(row(1))
                Else
                    AgregarItem(CStr(row(0)), CStr(row(1)))
                End If

            Next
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


    Sub AgregarItem(lati As String, longit As String)
        Dim dr As DataRow = Dttmp2.NewRow
        dr(0) = lati
        dr(1) = longit
        Dttmp2.Rows.Add(dr)
        Dttmp2.AcceptChanges()
        dtgtmp1.DataSource = Dttmp2
        'dtfecha.Enabled = False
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
        If ((txtlongitud.Text.Length) = 0) Then
            msj_advert("Longitud no Válida")
        ElseIf ((txtlatitud.Text.Length) = 0) Then
            msj_advert("Latitud no Válida")
        Else
            AgregarItem(txtlatitud.Text, txtlongitud.Text)
        End If

    End Sub

    Private Sub dtgtmp1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtmp1.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Latitud"
                .Columns(0).Width = 350
                .Columns(1).Header.Caption = "Longitud"
                .Columns(1).Width = 100
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtcantidad_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtlongitud.KeyPress
        basicas.ValidarNumerosDecimalessin_coma(e)
    End Sub

End Class