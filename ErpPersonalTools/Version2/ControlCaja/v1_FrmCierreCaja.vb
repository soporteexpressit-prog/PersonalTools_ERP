Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmCierreCaja
    Sub ConsultarItems()
        Try
            Dim cn As New CnMovInventario
            dtg_Listado.DataSource = cn.Cn_ConsultarCajaPendientes()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Cargamos las funciones al momento de iniciar el formulario
        Try
            WindowState = Windows.Forms.FormWindowState.Maximized
            basicas.Formato_Tablas_Grid(dtg_Listado)
            ConsultarItems()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Formateamos y le damos estilo a nuestra grilla
        Try
            'dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
            'dtg_Listado.DisplayLayout.AutoFitStyle = AutoFitStyle.ExtendLastColumn
            'dtg_Listado.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
            'e.Layout.UseFixedHeaders = True
            With e.Layout.Bands(0)

                '.Columns(0).Hidden = True
                '.Columns("Estado").Header.VisiblePosition = 0
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub


    Sub Guardar()
        Dim la As New CnMovInventario
        Dim obj As New CoMovInventario
        obj.Codcm = dtg_Listado.ActiveRow.Cells(0).Value.ToString
        obj.DNIUsuario = FI_DniUsuario
        Dim MensajeBgWk As String = la.Cn_RegistrarCerrarCaja(obj)
        msj_ok(MensajeBgWk)
        ConsultarItems()
    End Sub
    Private Sub btnexportar_excel_Click(sender As Object, e As EventArgs) Handles btnexportar_excel.Click
        'Validamos sin existen registros, si es asi exportamos a excel toda la lista de la grilla
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("No existen Registros de Cajas")
                Return
            Else
                Guardar()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub


End Class