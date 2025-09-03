Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FMant_Encuesta
    Dim cn_valvulas As New CnValvulas

    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de que se inicia el formulario
        Try
            WindowState = Windows.Forms.FormWindowState.Maximized
            listar_año_y_semana()
            basicas.Formato_Tablas_Grid(dtg_Listado)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Sub listar_año_y_semana()
        With cbxaño
            .DataSource = cn_valvulas.Cn_ConsultarAño_semana().Tables(0)
            .DisplayMember = "año"
            .ValueMember = "año"
        End With
        With cbxsemana
            .DataSource = cn_valvulas.Cn_ConsultarAño_semana().Tables(1)
            .DisplayMember = "semana"
            .ValueMember = "semana"
        End With
    End Sub
    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Año"
                .Columns(2).Header.Caption = "Semana"
                .Columns(3).Header.Caption = "Ubicación"
                .Columns(4).Header.Caption = "Fundo"
                .Columns(5).Header.Caption = "Detalle"
                .Columns(6).Header.Caption = "Problema"
                .Columns(7).Header.Caption = "Solución"
                .Columns(8).Header.Caption = "Encuesta"
                .Columns(9).Header.Caption = "Comite T"
                .Columns(10).Header.Caption = "Buzon"
                .Columns(11).Header.Caption = "Total"
                .Columns(12).Header.Caption = "Fecha"
                .Columns(13).Header.Caption = "Responsable"
                .Columns(14).Header.Caption = "Cultivo"
                .Columns(15).Header.Caption = "N° Personas"

                .Columns(1).Width = 100
                .Columns(2).Width = 100
                .Columns(3).Width = 150
                .Columns(4).Width = 150
                .Columns(5).Width = 200
                .Columns(6).Width = 200
                .Columns(7).Width = 200
                .Columns(8).Width = 100
                .Columns(9).Width = 100
                .Columns(10).Width = 100
                .Columns(11).Width = 100
                .Columns(12).Width = 100
                .Columns(13).Width = 250
                .Columns(14).Width = 120
                .Columns(14).Header.VisiblePosition = 0
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        listar_encuestas()
    End Sub
    Sub listar_encuestas()
        Try
            Dim tb As New DataTable
            tb = cn_valvulas.Cn_ConsultarEncuesta(IIf(ck1.Checked, 0, cbxaño.SelectedValue), IIf(ck2.Checked, 0, cbxsemana.SelectedValue), IIf(cktodos.Checked, "TODOS", IIf(rbtmotupe_ubi.Checked, "TRUJILLO", "OLMOS")))
            If (tb.Rows.Count <> 0) Then
                dtg_Listado.DataSource = tb
            Else
                dtg_Listado.DataSource = Nothing
                msj_advert("No Existen Registros")
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        Try
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Encuestas", dtg_Listado)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FMant_Producto_KeyDown(sender As Object, e As Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown
        'Configuramos las teclas de acceso directo
        Try
            Select Case e.KeyData
                Case Windows.Forms.Keys.F1
                    btn_nuevo.PerformClick()
                Case Windows.Forms.Keys.F2
                    'btn_anular.PerformClick()
                Case Windows.Forms.Keys.F3
                    btnexportar_excel.PerformClick()
                Case Windows.Forms.Keys.F5
                    btn_buscar.PerformClick()
                Case Windows.Forms.Keys.Escape
                    btn_cerrar.PerformClick()
            End Select
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btn_nuevo_Click(sender As Object, e As EventArgs) Handles btn_nuevo.Click
        Dim f As New FrmEncuesta
        f.ShowDialog()
        btn_buscar.PerformClick()
    End Sub
    Sub Eliminar_Encuesta()
        Dim la As New CnValvulas
        Dim obj As New CoControlLabores
        obj.Cod = dtg_Listado.ActiveRow.Cells(0).Value.ToString
        Dim MensajeBgWk As String = la.Cn_EliminarEncuesta(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            listar_encuestas()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Private Sub btn_anular_Click(sender As Object, e As EventArgs) Handles btn_anular.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("Seleccione una Encuesta")
            Else
                If MsgBox("¿Esta Seguro de Eliminar la Encuesta Seleccionada ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    Eliminar_Encuesta()
                End If
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub

    Private Sub btneditar_Click_1(sender As Object, e As EventArgs) Handles btneditar.Click
        'Obtenemos los datos de la grilla y lo pasamos a cada campo de texto de nuestro formulario
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New FrmActualizarEncuesta
                f.txtcant_buzon.Text = dtg_Listado.ActiveRow.Cells(10).Value.ToString
                f.txtcant_encuesta.Text = dtg_Listado.ActiveRow.Cells(8).Value.ToString
                f.txt_cant_comite.Text = dtg_Listado.ActiveRow.Cells(9).Value.ToString
                f.txtdetalle.Text = dtg_Listado.ActiveRow.Cells(5).Value.ToString
                f.txtproblema.Text = dtg_Listado.ActiveRow.Cells(6).Value.ToString
                f.txtsolucion.Text = dtg_Listado.ActiveRow.Cells(7).Value.ToString
                f.codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                f.fecha.Value = IIf(dtg_Listado.ActiveRow.Cells(12).Value.ToString.Length = 0, Now.Date, dtg_Listado.ActiveRow.Cells(12).Value.ToString)
                f.txtresponsable.Text = dtg_Listado.ActiveRow.Cells(13).Value.ToString
                f.txtcant_personas.Text = dtg_Listado.ActiveRow.Cells(15).Value.ToString
                f.ShowDialog()
                listar_encuestas()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class