Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FMant_RegistroPozos
    Dim cn_valvulas As New CnValvulas

    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de que se inicia el formulario
        Try
            listar_año_y_semana()
            basicas.Formato_Tablas_Grid(dtg_Listado)
            basicas.Filtrar_Tabla(dtg_Listado, True)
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
        'Formateamos el estilo de la grilla
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Pozo"
                .Columns(2).Header.Caption = "Año"
                .Columns(3).Header.Caption = "Semana"
                .Columns(4).Header.Caption = "Profundidad"
                .Columns(5).Header.Caption = "Nivel estatico"
                .Columns(6).Header.Caption = "Nivel dinamico"
                .Columns(7).Header.Caption = "Caudal l/s"
                .Columns(8).Header.Caption = "Ce(mmhos)"
                .Columns(9).Header.Caption = "Ph"
                .Columns(10).Header.Caption = "Arena(ppm)"
                .Columns(11).Header.Caption = "Lectura inicio"
                .Columns(12).Header.Caption = "Lectura final"
                .Columns(13).Header.Caption = "Total m3"
                .Columns(14).Hidden = True

                .Columns(1).Width = 150
                .Columns(2).Width = 100
                .Columns(3).Width = 100
                .Columns(4).Width = 100
                .Columns(5).Width = 100
                .Columns(6).Width = 100
                .Columns(7).Width = 100
                .Columns(8).Width = 100
                .Columns(9).Width = 100
                .Columns(10).Width = 100
                .Columns(11).Width = 100
                .Columns(12).Width = 100
                .Columns(13).Width = 100
                .Columns(14).Width = 100
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub Btn_Ver_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        listar_registros()
    End Sub
    Sub listar_registros()
        Try
            Dim tb As New DataTable
            tb = cn_valvulas.Cn_ConsultarRegistrosPozos(IIf(ck1.Checked, 0, cbxaño.SelectedValue), IIf(ck2.Checked, 0, cbxsemana.SelectedValue))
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
            basicas.ExportarExcel(FolderBrowserDialog1, "Listado de Registros de Pozos", dtg_Listado)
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
        Dim f As New FrmRegistroPozo
        f.codigo = 0
        f.eliminar = 0
        f.ShowDialog()
        btn_buscar.PerformClick()
    End Sub
    Sub Eliminar()
        Dim la As New CnValvulas
        Dim obj As New CoRegPozos
        obj.Cod = dtg_Listado.ActiveRow.Cells(0).Value.ToString
        obj.V1 = 0
        obj.V2 = 0
        obj.V3 = 0
        obj.V4 = 0
        obj.V5 = 0
        obj.V6 = 0
        obj.V7 = 0
        obj.V8 = 0
        obj.V9 = 0
        obj.V10 = 0
        obj.V11 = 0
        obj.Codpozo = 0
        obj.Semana = 0
        obj.Anio = 0
        obj.Eliminar = 1
        Dim MensajeBgWk As String = la.Cn_ControlRegPozos(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            listar_registros()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub
    Private Sub btn_anular_Click(sender As Object, e As EventArgs) Handles btn_anular.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("Registro Eliminado Correctamente")
            Else
                Eliminar()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub

    Private Sub btneditar_Click_1(sender As Object, e As EventArgs) Handles btneditar.Click
        'Obtenemos los datos de la grilla y lo pasamos a cada campo de texto de nuestro formulario
        Try
            If (dtg_Listado.Rows.Count > 0) Then
                Dim f As New FrmRegistroPozo
                f.codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                f.pozo = dtg_Listado.ActiveRow.Cells(15).Value.ToString
                f.año = dtg_Listado.ActiveRow.Cells(2).Value.ToString
                f.semana = dtg_Listado.ActiveRow.Cells(3).Value.ToString
                f.txtv3.Text = dtg_Listado.ActiveRow.Cells(5).Value.ToString
                f.txtv4.Text = dtg_Listado.ActiveRow.Cells(6).Value.ToString
                f.txtv5.Text = dtg_Listado.ActiveRow.Cells(7).Value.ToString
                f.txtv6.Text = dtg_Listado.ActiveRow.Cells(8).Value.ToString
                f.txtv7.Text = dtg_Listado.ActiveRow.Cells(9).Value.ToString
                f.txtv8.Text = dtg_Listado.ActiveRow.Cells(10).Value.ToString
                f.txtv9.Text = dtg_Listado.ActiveRow.Cells(11).Value.ToString
                f.txtv10.Text = dtg_Listado.ActiveRow.Cells(12).Value.ToString
                f.eliminar = 0
                f.ShowDialog()
                listar_registros()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class