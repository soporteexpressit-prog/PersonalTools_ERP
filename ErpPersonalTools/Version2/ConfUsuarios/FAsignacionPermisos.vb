Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid
Public Class FAsignacionPermisos
    Dim cn_usuario As New CnUsuarios
    Public tipo_permiso As String = ""
    Public tipo As Boolean = True
    Dim MensajeBgWk As String = ""
    Dim tipman As Boolean
    Dim coddenominacion As Integer = 0
    Public cerrar As Boolean = False
    Private DtPermisos As New DataTable("DtPermisos")
    Public dni As String

    Sub cargar()
        Try
            If Not BackgroundWorker1.IsBusy Then
                BackgroundWorker1.RunWorkerAsync()
            End If
        Catch ex As Exception
            MsgBox(ex.Message, 0, "Aviso")
        End Try
    End Sub

    Sub crear_tabla()
        'Creamos una tabla temporal'
        DtPermisos = New DataTable("DtPermisos")
        DtPermisos.Columns.Add("cod", GetType(Integer))
        DtPermisos.Columns.Add("estado", GetType(Boolean))
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            MensajeBgWk = ""
            Dim set1 As New DataSet
            Dim obj As New CoUsuarios
            obj.Dni = dni
            obj.Tipo_permisos = tipo_permiso
            set1 = cn_usuario.Cn_Consultar_Permisos_x_Usuario(obj)
            Dim relation1 As New DataRelation("tabla_relacion_32", set1.Tables.Item(0).Columns.Item("id"), set1.Tables.Item(1).Columns.Item("idprincipal"), True)

            [set1].Relations.Add(relation1)
            e.Result = [set1]
        Catch ex As Exception
            e.Cancel = True
            MensajeBgWk = ex.Message
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            MsgBox(MensajeBgWk)
        Else
            Dim set1 As New DataSet
            set1 = CType(e.Result, DataSet)
            dtg_Listado.DataSource = set1
            dtg_Listado.DataBind()
        End If
    End Sub

    Private Sub f_permisos_predeterminados_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Al momento de cargar el formulario iniciamos las funciones que queremos
        lbltitulo.Text = tipo_permiso
        cargar()
        crear_tabla()
        If (dtg_Listado.Rows.Count > 0) Then
            dtg_Listado.Rows(0).Expanded = True
        End If
    End Sub


    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Le damos el formato que queremos a nuestra grilla
        Try
            dtg_Listado.DisplayLayout.AutoFitStyle = Infragistics.Win.UltraWinGrid.AutoFitStyle.ExtendLastColumn
            With e.Layout.Bands(0)
                .Columns(0).Width = 60
                .Columns(0).Header.Caption = "Estado"
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Width = 80
                .Columns(2).Header.Caption = "Área"
            End With
            e.Layout.EmptyRowSettings.ShowEmptyRows = True
            With e.Layout.Bands(1)
                .Override.AllowDelete = Infragistics.Win.DefaultableBoolean.False
                .Override.AllowUpdate = Infragistics.Win.DefaultableBoolean.True
                .Columns(0).Width = 60
                .Columns(0).Header.Caption = "Estado"
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = "Permiso"
                .Columns(3).Hidden = True
                .Columns(4).Hidden = True
            End With
            dtg_Listado.DisplayLayout.Override.AllowColSizing = Infragistics.Win.UltraWinGrid.AllowColSizing.Free
            dtg_Listado.DisplayLayout.Override.AllowAddNew = AllowAddNew.No
            Formato_Grid(dtg_Listado)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Sub Formato_Grid(nombre As Infragistics.Win.UltraWinGrid.UltraGrid)
        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        With nombre.DisplayLayout
            .Appearance.BackColor = Color.White
            .Override.CardAreaAppearance.BackColor = Color.Transparent
            Appearance62.BackColor = System.Drawing.Color.LightSkyBlue
            Appearance62.BackColor2 = System.Drawing.Color.RoyalBlue
            Appearance62.BackColorAlpha = Alpha.UseAlphaLevel
            Appearance62.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance62.FontData.BoldAsString = "true"
            Appearance62.FontData.Name = "Arial"
            Appearance62.FontData.SizeInPoints = 9.5!
            Appearance62.ForeColor = System.Drawing.Color.Navy
            Appearance62.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
            .Override.HeaderAppearance = Appearance62
            Appearance63.BackColor = System.Drawing.Color.Navy
            Appearance63.ForeColor = Color.White
            Appearance63.FontData.Bold = Infragistics.Win.DefaultableBoolean.True
            .Override.ActiveRowAppearance = Appearance63
            .Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortSingle
            Appearance64.BackColor = System.Drawing.Color.Blue
            Appearance64.BackColor2 = System.Drawing.Color.Green
            Appearance64.ForeColor = Color.White
            Appearance64.FontData.BoldAsString = "True"
            .Override.RowPreviewAppearance = Appearance64
            .Override.SelectedRowAppearance = Appearance64
            .RowConnectorColor = System.Drawing.Color.Red
            .RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
            nombre.Font = New System.Drawing.Font("Times New Roman", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            .Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        End With
    End Sub


    Private Sub dtg_Listado_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles dtg_Listado.MouseUp
        Dim grid As UltraGrid = CType(sender, UltraGrid)
        Dim element As UIElement = grid.DisplayLayout.UIElement.LastElementEntered
        If (TypeOf element Is CheckIndicatorUIElement) Then
            Dim cell As UltraGridCell = TryCast(element.GetContext(GetType(UltraGridCell)), UltraGridCell)
        End If
    End Sub

    Sub efecto_actualizar()
        dtg_Listado.ActiveCell = dtg_Listado.ActiveRow.Cells(3)
    End Sub


    Sub recorrido()
        DtPermisos.Clear()
        Dim ds As New DataSet
        ds = dtg_Listado.DataSource
        For Each row As DataRow In ds.Tables(1).Rows
            add_filas(CInt(row(1).ToString), CBool(row(0).ToString))
        Next
    End Sub
    Sub add_filas(cod As Integer, estado As Boolean)
        Dim f As DataRow = DtPermisos.NewRow
        f(0) = cod
        f(1) = estado
        DtPermisos.AcceptChanges()
        DtPermisos.Rows.Add(f)
    End Sub
    Private permisos As String = ""
    Sub RecorrerTablaPermisos()
        'Recorremos la tabla de los permisos y lo concatenamos en una sola variable'
        permisos = ""
        Dim cont As Integer = 0
        For Each row As DataRow In DtPermisos.Rows
            If (CBool(row("estado").ToString)) Then
                permisos = permisos & row("cod").ToString & ","
                cont += 1
            End If
        Next
        If (permisos.Length = 0) Then
            permisos = "0,"
        Else
            If (cont > 1) Then
                permisos = permisos.Substring(0, permisos.Length - 1)
            End If
        End If


    End Sub
    Sub guardar()
        'Guardamos los Registros ingresados
        If ((Not BackgroundWorker1.IsBusy) AndAlso (Not BackgroundWorker2.IsBusy)) Then
            RecorrerTablaPermisos()
            BackgroundWorker2.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            MensajeBgWk = ""
            Dim obj As New CoUsuarios
            obj.Dni = dni
            obj.Permisos = permisos
            obj.Tipo_permisos = tipo_permiso
            MensajeBgWk = cn_usuario.Cn_MantenimientoPermisos(obj)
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
                If CType(e.Result, Int32) = 0 Then
                    MsgBox("Permisos Asignados Correctamente")
                    cerrar = True
                    Me.Dispose()
                Else
                    MsgBox(MensajeBgWk)
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub dtg_Listado_CellChange(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtg_Listado.CellChange
        'Controlamos la seleccion en la grilla'
        If (e.Cell.Column.Key = "chbx1") Then
            If (e.Cell.Text = "True") Then
                Dim posicion As Integer = e.Cell.Row.Index
                Dim numero As Integer = dtg_Listado.Rows(posicion).ChildBands(0).Rows.Count
                For index As Integer = 0 To numero - 1
                    dtg_Listado.Rows(posicion).ChildBands.Item(0).Rows(index).Cells(0).Value = True
                    Dim numero1 As Integer = dtg_Listado.Rows(posicion).ChildBands.Item(0).Rows(index).ChildBands(0).Rows.Count
                    For index1 As Integer = 0 To numero1 - 1
                        dtg_Listado.Rows(posicion).ChildBands(0).Rows(index).ChildBands(0).Rows(index1).Cells(0).Value = True
                    Next
                Next
            Else
                Dim posicion As Integer = e.Cell.Row.Index
                Dim numero As Integer = dtg_Listado.Rows(posicion).ChildBands(0).Rows.Count
                For index As Integer = 0 To numero - 1
                    dtg_Listado.Rows(posicion).ChildBands.Item(0).Rows(index).Cells(0).Value = False
                    Dim numero1 As Integer = dtg_Listado.Rows(posicion).ChildBands(0).Rows(index).ChildBands(0).Rows.Count
                    For index1 As Integer = 0 To numero1 - 1
                        dtg_Listado.Rows(posicion).ChildBands(0).Rows(index).ChildBands(0).Rows(index1).Cells(0).Value = False
                    Next
                Next
            End If
        Else
            If (e.Cell.Column.Key = "chbx2") Then
                If (e.Cell.Text = "True") Then
                    Dim padre As Integer = dtg_Listado.ActiveRow.ParentRow.Index
                    Dim posicion As Integer = e.Cell.Row.Index
                    dtg_Listado.Rows(padre).Cells(0).Value = True
                    Dim numero As Integer = dtg_Listado.Rows(padre).ChildBands(0).Rows(posicion).ChildBands(0).Rows.Count
                    For index As Integer = 0 To numero - 1
                        dtg_Listado.Rows(padre).ChildBands(0).Rows(posicion).ChildBands(0).Rows(index).Cells(0).Value = True
                    Next
                Else
                    Dim padre As Integer = dtg_Listado.ActiveRow.ParentRow.Index
                    Dim posicion As Integer = e.Cell.Row.Index
                    dtg_Listado.Rows(padre).Cells(0).Value = False
                    Dim numero As Integer = dtg_Listado.Rows(padre).ChildBands(0).Rows(posicion).ChildBands(0).Rows.Count
                    For index As Integer = 0 To numero - 1
                        dtg_Listado.Rows(padre).ChildBands(0).Rows(posicion).ChildBands(0).Rows(index).Cells(0).Value = False
                    Next
                End If

            End If
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        efecto_actualizar()
        recorrido()
        guardar()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Close()
    End Sub
End Class