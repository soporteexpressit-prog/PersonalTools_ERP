Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Public Class v1_FrmBuscarConceptos
    Dim tbtmp As New DataTable
    Sub ConsultarItems()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True

            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Descripcion = txtnombre.Text
            obj.Tipo = VP_TipoConceptoOS
            tbtmp = cn.Cn_ConsultarConveptosOrdenesServicios(obj).Copy
            tbtmp.TableName = "tmp"
            e.Result = tbtmp

        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        btnbuscar.Enabled = True
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            TreeView1.Nodes.Clear()
            AddHandler TreeView1.NodeMouseDoubleClick, AddressOf TreeView1_NodeMouseDoubleClick
            ' Crear un diccionario para realizar un seguimiento de los nodos por código de cuenta
            Dim nodesDictionary As New Dictionary(Of String, TreeNode)
            ' Recorrer las filas de datos
            For Each row As DataRow In CType(e.Result, DataTable).Rows
                Dim codigoCuenta As String = row("cod_cuenta").ToString()
                Dim descripcion As String = row("descripcion").ToString()
                ' Crear un nuevo nodo para la fila actual
                Dim newNode As New TreeNode(codigoCuenta & "  " & descripcion)
                newNode.Tag = row("codcs").ToString()
                ' Agregar el nuevo nodo al diccionario
                nodesDictionary.Add(codigoCuenta, newNode)
                ' Verificar si el código de cuenta tiene un componente padre
                If codigoCuenta.Length > 2 Then
                    ' Obtener el código del nodo padre
                    Dim codigoPadre As String = codigoCuenta.Substring(0, codigoCuenta.Length - 1)
                    ' Agregar el nuevo nodo al nodo padre correspondiente
                    nodesDictionary(codigoPadre).Nodes.Add(newNode)
                Else
                    ' Si no tiene un componente padre, agregar el nodo al TreeView directamente
                    TreeView1.Nodes.Add(newNode)
                End If
            Next
        End If
    End Sub

    Private Sub TreeView1_NodeMouseDoubleClick(sender As Object, e As TreeNodeMouseClickEventArgs)
        If e.Node.Nodes.Count = 0 AndAlso e.Node.Tag IsNot Nothing AndAlso Not e.Node.Tag.Equals("0") Then
            For Each row As DataRow In tbtmp.Rows
                If row("codcs").ToString() = e.Node.Tag.ToString() Then
                    ' Obtener información de la fila actual
                    VP_CodProd = row("cod_cuenta").ToString()
                    VP_CodProdPres = row("codcs").ToString()
                    VP_Producto = row("descripcion").ToString()
                    'If Validar(row("cod_cuenta")) Then
                    '    msj_advert("Debe seleccionar una Cuenta Correcta")
                    'Else
                    Dispose()
                    'End If
                End If
            Next

        End If
    End Sub
    Function Validar(codigo As String) As Boolean
        Dim v As Boolean = False
        For Each row As DataRow In tbtmp.Rows
            If row("cod_cuenta").ToString() = codigo.Substring(0, codigo.Length - 1) Then
                v = True
            End If
        Next
        Return v
    End Function

    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ConsultarItems()
            TreeView1.BackColor = Color.WhiteSmoke
            TreeView1.ForeColor = Color.Blue
            TreeView1.BorderStyle = BorderStyle.FixedSingle
            For Each node As TreeNode In TreeView1.Nodes
                node.NodeFont = New Font("Arial", 12, FontStyle.Bold)
            Next
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Try
            Dim f As New v1_FrmConceptosOrdenesServicio
            VP_NewRegist = True
            VP_Consular = False
            f.ShowDialog()
            If VP_Consular Then
                ConsultarItems()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btnbuscar_Click(sender As Object, e As EventArgs) Handles btnbuscar.Click
        ConsultarItems()
    End Sub

    Private Sub txtnombre_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles txtnombre.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) AndAlso txtnombre.Text.Length > 0 Then
            btnbuscar.PerformClick()
        End If
    End Sub
End Class