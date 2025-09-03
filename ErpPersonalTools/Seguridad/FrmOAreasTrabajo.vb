
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmOAreasTrabajo
    Dim cn_at As New CnAreasTraajo
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codarea As Integer = 0
    Public codfundo As Integer = 0
    Dim vista As New DataView


    Sub Nuevo()
        operacion = 0
        limpiar()
    End Sub

    Sub limpiar()
        txtdescripcion.Text = ""
        txtdescripcion.Select()
        codarea = 0
    End Sub

    Sub ListarFundos()
        Dim obj As New CoFundos
        Dim cn As New CnFundos
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_Consultar(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione Fundo"
        With cbxfundo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = codfundo
            End If
        End With
    End Sub
    Private Sub bnuevo_Click(sender As Object, e As EventArgs)
        Nuevo()
    End Sub

    Private Sub FrmFundos_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub
    Private Sub bcancelar_Click(sender As Object, e As EventArgs)
        Cancelar()
    End Sub

    Sub Cancelar()
        btnguardar.Visible = False
        txtdescripcion.Clear()
        txtdescripcion.Enabled = False
    End Sub

    Sub Mantenimiento()
        Try
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdescripcion.Text = "" OrElse txtdescripcion.Text.Length = 0) Then
                msj_advert("Descripción no Valida")
                Return
            End If

            If Not BackgroundWorker2.IsBusy Then
                codfundo = cbxfundo.Value
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoAreaTrabajo
            obj.Operacion = operacion
            obj.Cod = codarea
            obj.Codfundo = codfundo
            obj.Descripcion = txtdescripcion.Text
            MensajeBgWk = cn_at.Cn_Mantenimiento(obj)
            VP_NewCod = obj.Codreturn
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    Close()
                Else
                    msj_advert(MensajeBgWk)
                End If
                limpiar()
                Cancelar()
                Nuevo()
                txtdescripcion.Focus()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        txtdescripcion.Focus()
    End Sub

    Private Sub BackgroundWorker2_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker2.ProgressChanged
        txtdescripcion.Focus()
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ListarFundos()

            If VP_NewRegist Then
                Nuevo()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs)
        With e.Layout
            '.EmptyRowSettings.ShowEmptyRows = True
            .GroupByBox.Hidden = True
            With .Override
                .AllowAddNew = AllowAddNew.No
                .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                .AllowUpdate = Infragistics.Win.DefaultableBoolean.False
                .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                .CellClickAction = CellClickAction.CellSelect
            End With
            With .Bands(0)
                .Columns(0).CellClickAction = CellClickAction.CellSelect
                .Columns(0).Width = 100
                .Columns(0).Header.Caption = "Código"
                .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                .Columns(1).Width = 200
                .Columns(1).Header.Caption = "Área Trabajo"
                .Columns(2).Hidden = True
                .Columns(3).Width = 200
                .Columns(3).Header.Caption = "Fundo"
                .Columns(3).Header.VisiblePosition = 0
            End With
        End With
    End Sub


    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs)
        e.DisplayPromptMsg = False
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub


    Private Sub txtdescripcion_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdescripcion.KeyPress
        basicas.ValidarLetrasyNumeros(e)
    End Sub
    Private Sub txtdescripcion_MouseEnter(sender As Object, e As EventArgs) Handles txtdescripcion.GotFocus
        basicas.FormatoCampoActivo(txtdescripcion)
    End Sub
    Private Sub txtdescripcion_MouseLeave(sender As Object, e As EventArgs) Handles txtdescripcion.LostFocus
        basicas.FormatoCampoInactivo(txtdescripcion)
    End Sub


    Private Sub cbxfundo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxfundo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Width = 50
                .Columns(1).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class