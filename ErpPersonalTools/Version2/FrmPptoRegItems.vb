Imports System.Data
Imports System.Text
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmPptoRegItems
    Public codigo As Integer = 0
    Public sede As String = ""
    Public producto As Boolean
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
    Private _lista_codigos As String = ""

    Function creacion_de_arrary() As String
        If dtgtmp1.Rows.Count = 0 Then
            Return "0"
        End If

        Dim sb As New StringBuilder()
        For i As Integer = 0 To dtgtmp1.Rows.Count - 1
            sb.Append(dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim())
            sb.Append(",")
        Next

        If dtgtmp1.Rows.Count = 1 Then
            sb.Append(",")
        End If

        Return sb.ToString.Substring(0, sb.Length - 1)
    End Function

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            'dtgtipolabores.Refresh()
            Guardar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Dim cn_fundo As New CnFundos


    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TablaTmp()
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_NewRegist = False
        Dispose()
    End Sub


    Sub AbrirForm_Productos()
        Dim F As New v1_FrmBusquedaConceptos
        F.ShowDialog()
    End Sub
    Public Dttmp2 As New DataTable("Temp2")
    Sub TablaTmp()
        Try
            ' Create Columns
            Dttmp2 = New DataTable("Temp2")
            Dttmp2.Columns.Add("codigo", GetType(String))
            Dttmp2.Columns.Add("Concepto", GetType(String))
            Dttmp2.Columns.Add("LineaAccion", GetType(String))
            Dttmp2.Columns.Add("AccionEstratejica", GetType(String))
            Dttmp2.Columns.Add("Indicadores", GetType(String))
            dtgtmp1.DataSource = Dttmp2
            basicas.Formato_Tablas_Grid(dtgtmp1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub AgregarItem()
        Dim dr As DataRow = Dttmp2.NewRow
        dr(0) = VP_Concepto_Id
        dr(1) = VP_Concepto
        dr(2) = VP_Concepto_LineaAccion
        dr(3) = VP_Concepto_AccionEstratejica
        dr(4) = VP_Concepto_Indicadores
        Dttmp2.Rows.Add(dr)
        Dttmp2.AcceptChanges()
        dtgtmp1.DataSource = Dttmp2
        'dtfecha.Enabled = False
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

    Function validar_item_ppto(codnav As String) As Boolean
        Dim v As Boolean = False
        Try

            Dim la As New CnValvulas
            Dim coderror As Integer
            coderror = la.Cn_ValidarItemPpto(codnav, codigo)
            If (coderror = 0) Then
                v = False
            Else
                v = True
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        Return v
    End Function
    Private Sub dtgtmp1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtmp1.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 200
                .Columns(2).Width = 200
                .Columns(3).Width = 200
                .Columns(4).Width = 200
            End With
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnEliminarLista_Click(sender As Object, e As EventArgs) Handles btnEliminarLista.Click
        If MsgBox("¿Esta Seguro de Eliminar toda la Lista ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Dttmp2.Clear()
            dtgtmp1.DataSource = Nothing
        End If
    End Sub

    Private Sub btneliminar_item_Click(sender As Object, e As EventArgs) Handles btneliminar_item.Click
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
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnagregar.Click

        AbrirForm_Productos()

        If (VP_Concepto_Id.Length = 0) Then
            msj_advert("No ha seleccionado el Item")
            Return
        End If


        If (validar_item_ppto(VP_Concepto_Id) = True) Then
            msj_advert("Item ya fue agregado al Presupuesto")
            'AbrirForm_Productos()
        Else
            If (Validar_item(VP_Concepto_Id) = True) Then
                msj_advert("Item ya fue agregado a la Lista")
                'AbrirForm_Productos()
            Else
                AgregarItem()
                VP_Concepto_Id = ""
                VP_Concepto = ""
                VP_Concepto_AccionEstratejica = ""
                VP_Concepto_Indicadores = ""
                VP_Concepto_LineaAccion = ""
            End If
        End If
    End Sub
    Sub Guardar()
        'Pasamos todos los parametros y ejecutamos el hilo para cargar la busqueda
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            ToolStrip1.Enabled = False
            btnEliminarLista.Enabled = False
            btneliminar_item.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub
    Dim msj As String = ""
    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim la As New CnValvulas
            Dim obj As New CoControlLabores
            obj.Cod = codigo
            obj.Array = creacion_de_arrary()
            obj.Sede = sede

            msj = la.Cn_ControlMantProyeccionPpto(obj)
            VP_NewCod = obj.Codreturn

            e.Result = VP_NewCod
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Try
            Ptbx_Cargando.Visible = False
            ToolStrip1.Enabled = True
            btnEliminarLista.Enabled = True
            btneliminar_item.Enabled = True
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                msj_advert("Error al Cargar los Datos")
                ToolStrip1.Enabled = True
                btnEliminarLista.Enabled = True
                btneliminar_item.Enabled = True
            Else
                If (e.Result = 0) Then
                    msj_ok(msj)
                    VP_NewRegist = True
                    Dispose()
                Else
                    msj_advert(msj)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub

End Class