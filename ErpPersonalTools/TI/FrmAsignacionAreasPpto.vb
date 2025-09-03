
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmAsignacionAreasPpto
    Dim cn_subareas As New CnSubAreas
    Dim MensajeBgWk As String = ""
    Dim operacion As Integer
    Dim codarea As Integer = 0
    Dim cod As Integer = 0
    Dim vista As New DataView

    Sub Nuevo()
        operacion = 0
        btnbuscar_productos.Enabled = True
        Cambio()
        limpiar()
    End Sub
    Sub listar_areas()
        Dim cn_fundo As New CnFundos
        With cbxarea
            .DataSource = cn_fundo.Cn_v1_ConsultarAreas()
            .DisplayMember = "descripcion"
            .ValueMember = "coda"
            .Value = 1
        End With
    End Sub

    Sub limpiar()
        txtcodigo.Text = ""
        txtdatos.Text = ""
        txtdni.Text = ""
        codarea = 0
    End Sub

    Private Sub bnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Nuevo()
    End Sub

    Private Sub bcancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        Cancelar()
    End Sub

    Sub Cancelar()
        btnnuevo.Visible = True
        btnguardar.Visible = False
        btncancelar.Visible = False
        txtcodigo.Enabled = False
        txtdatos.Enabled = False
        txtdni.Enabled = False
        btnbuscar_productos.Enabled = False
        txtcodigo.Clear()
    End Sub

    Sub Mantenimiento()
        Try
            If (operacion = 1 OrElse operacion = 2) AndAlso (txtcodigo.Text = "" OrElse txtcodigo.Text.Length = 0) Then
                msj_advert("Seleccione un Registro")
                Return
            End If
            If (operacion = 0 OrElse operacion = 1) AndAlso (txtdni.Text = "" OrElse txtdni.Text.Length = 0) Then
                msj_advert("Seleccione un Usuario")
                Return
            End If

            If Not BackgroundWorker2.IsBusy Then
                Ptbx_Cargando.Visible = True
                codarea = cbxarea.Value
                BackgroundWorker2.RunWorkerAsync()
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Sub Cambio()
        btnnuevo.Visible = False
        btnguardar.Visible = True
        btncancelar.Visible = True
    End Sub



    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoSubAreas
            obj.Operacion = operacion
            obj.Cod = cod
            obj.Codarea = codarea
            obj.Dniresponsable = txtdni.Text
            obj.Dniuser = FI_DniUsuario
            MensajeBgWk = cn_subareas.Cn_v1_MantenimientoAsignacionAreasPpto(obj)
            VP_NewCod = obj.Codreturn
            VP_NewSecund = codarea
            e.Result = obj.Coderror
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        Try

            Ptbx_Cargando.Visible = False
            If e.Error IsNot Nothing OrElse e.Cancelled Then
                MsgBox(MensajeBgWk)
            Else
                If e.Result.ToString = 0 Then
                    msj_ok(MensajeBgWk)
                    Consultar()
                Else
                    msj_advert(MensajeBgWk)
                End If
                limpiar()
                Cancelar()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Linea_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub


    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            listar_areas()
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Cancelar()
            Consultar()
            If (VP_NewRegist) Then
                cbxarea.Value = VP_NewSecund
                cbxarea.Enabled = False
                btnnuevo.PerformClick()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoSubAreas
        obj.Descripcion = ""
        obj.Codarea = 0
        dtg_Listado.DataSource = cn_subareas.Cn_v1_ConsultarAsignacionAreasPpto(obj)
    End Sub



    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        With e.Layout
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
                .Columns(1).Width = 200
                .Columns(2).Width = 300
                .Columns(3).Width = 300
            End With
        End With
    End Sub

    Private Sub Lnk_Close_Click(sender As Object, e As EventArgs)
        Dispose()
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Delete AndAlso Not (dtg_Listado.ActiveRow Is Nothing) Then
            cod = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            If MsgBox("¿Esta Seguro de Eliminar la asignación ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                operacion = 2
                If Not BackgroundWorker2.IsBusy Then
                    Ptbx_Cargando.Visible = True
                    BackgroundWorker2.RunWorkerAsync()
                End If
            End If
        End If
    End Sub


    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Mantenimiento()
    End Sub

    Private Sub ckactbusqueda_CheckedChanged(sender As Object, e As EventArgs) Handles ckactbusqueda.CheckedChanged
        basicas.Filtrar_Tabla(dtg_Listado, ckactbusqueda.Checked)
    End Sub

    Private Sub cbxarea_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxarea.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub AbrirForm_Personas()
        Dim F As New v1_FrmBusquedaUsuarios
        F.ShowDialog()
        If (VP_DniResponsable.Length <> 0) Then
            If (Validar_Personas()) Then
                msj_advert("Responsable ya fue Agregado a la Lista")
                VP_DniResponsable = ""
                VP_Responsable = ""
                txtdni.Text = ""
                txtdatos.Text = ""
                AbrirForm_Personas()
            Else
                txtdni.Text = VP_DniResponsable
                txtdatos.Text = VP_Responsable
            End If
        End If
        VP_DniResponsable = ""
    End Sub
    Function Validar_Personas() As Boolean
        Dim v As Boolean = False
        If (dtg_Listado.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtg_Listado.Rows.Count - 1
                If (VP_DniResponsable = dtg_Listado.Rows(i).Cells(1).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function
    Private Sub btnbuscar_productos_Click(sender As Object, e As EventArgs) Handles btnbuscar_productos.Click
        AbrirForm_Personas()
    End Sub

End Class