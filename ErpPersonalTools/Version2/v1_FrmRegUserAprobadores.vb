Imports System.Data
Imports System.Text
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmRegUserAprobadores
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
            sb.Append(dtgtmp1.Rows(i).Cells(2).Value.ToString.Trim())
            sb.Append("+")
            sb.Append(dtgtmp1.Rows(i).Cells(1).Value.ToString.Trim())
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
    Sub Consultar_x_codigo()
        Try
            Dim obj As New CoItem
            Dim cn As New CnItem
            obj.Codigo = codigo
            Dim ds As New DataSet
            ds = cn.Cn_v1_Consultar_UserAprobaciones_x_codigo(obj).Copy
            ds.DataSetName = "tmp"



            For i = 0 To ds.Tables(0).Rows.Count - 1
                AgregarItem(
                ds.Tables(0).Rows(i)(0).ToString(),
                ds.Tables(0).Rows(i)(1).ToString(),
                ds.Tables(0).Rows(i)(2).ToString(),
                ds.Tables(0).Rows(i)(3).ToString(),
                ds.Tables(0).Rows(i)(4).ToString(),
                ds.Tables(0).Rows(i)(5).ToString())
            Next
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TablaTmp()
        If (codigo <> 0) Then
            Consultar_x_codigo()
        End If
    End Sub
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_NewRegist = False
        Dispose()
    End Sub


    Sub AbrirForm_Personas()
        Dim F As New v1_FrmBusquedaUsuarios
        F.ShowDialog()
        If (VP_DniResponsable.Length <> 0) Then
            If Validar_item(VP_DniResponsable) Then
                msj_advert("Responsable ya fue Agregado a la Lista")
                VP_DniResponsable = ""
                VP_Responsable = ""
                VP_ResponsableAbrevSubArea = ""
                VP_ResponsableAbrev = ""
                AbrirForm_Personas()
            Else
                AgregarItem(0, dtgtmp1.Rows.Count + 1, VP_DniResponsable, VP_Responsable, VP_ResponsableAbrevSubArea, VP_ResponsableAbrev)
            End If
        End If
        VP_DniResponsable = ""
        VP_Responsable = ""
        VP_ResponsableAbrevSubArea = ""
        VP_ResponsableAbrev = ""
    End Sub
    Public Dttmp2 As New DataTable("Temp2")
    Sub TablaTmp()
        Try
            ' Create Columns
            Dttmp2 = New DataTable("Temp2")
            Dttmp2.Columns.Add("codigo", GetType(String))
            Dttmp2.Columns.Add("numorden", GetType(String))
            Dttmp2.Columns.Add("dni", GetType(String))
            Dttmp2.Columns.Add("datos", GetType(String))
            Dttmp2.Columns.Add("abrevsubarea", GetType(String))
            Dttmp2.Columns.Add("abrevuser", GetType(String))
            dtgtmp1.DataSource = Dttmp2
            basicas.Formato_Tablas_Grid(dtgtmp1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub AgregarItem(codigo As String, numorden As String, dni As String, datos As String, abrevsubarea As String, abrevuser As String)
        Dim dr As DataRow = Dttmp2.NewRow
        dr(0) = codigo
        dr(1) = numorden
        dr(2) = dni
        dr(3) = datos
        dr(4) = abrevsubarea
        dr(5) = abrevuser
        Dttmp2.Rows.Add(dr)
        Dttmp2.AcceptChanges()
        dtgtmp1.DataSource = Dttmp2
        'dtfecha.Enabled = False


        Dim relacion1 As String = ""
        Dim relacion2 As String = ""

        ' Reemplaza 'DataGridView1' con el nombre de tu DataGridView
        For i = 0 To dtgtmp1.Rows.Count - 1
            relacion1 &= dtgtmp1.Rows(i).Cells(4).Value.ToString() & "-"
            relacion2 &= dtgtmp1.Rows(i).Cells(5).Value.ToString() & "-"
        Next
        relacion1 = relacion1.Substring(0, relacion1.Length - 1)
        relacion2 = relacion2.Substring(0, relacion2.Length - 1)
        txtrelacion1.Text = relacion1
        txtrelacion2.Text = relacion2
    End Sub
    Function Validar_item(codnav As String) As Boolean

        Dim v As Boolean = False
        If (dtgtmp1.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgtmp1.Rows.Count - 1
                If (codnav = dtgtmp1.Rows(i).Cells(2).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function


    Private Sub dtgtmp1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtmp1.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 100
                .Columns(1).Header.Caption = "N° Órden"
                .Columns(2).Hidden = True
                .Columns(3).Width = 250
                .Columns(3).Header.Caption = "Usuario"
                .Columns(4).Hidden = True
                .Columns(5).Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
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
        AbrirForm_Personas()
    End Sub
    Sub Guardar()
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
            obj.Relacionareas = txtrelacion1.Text
            obj.Relacionuser = txtrelacion2.Text
            obj.Dniuser = FI_DniUsuario
            msj = la.Cn_v1_ControlMantUsuariosAprobador(obj)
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