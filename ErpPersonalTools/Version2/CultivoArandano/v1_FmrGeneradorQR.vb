
Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FmrGeneradorQR
    Sub Consultar()
        Try
            Dim cn As New CnIncidencia
            dtg_Listado.DataSource = cn.Cn_ConsultarQRCosecha().Tables(0)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub FMant_Producto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            WindowState = Windows.Forms.FormWindowState.Maximized
            ListarCampañas()
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub dtg_ListaProducto_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 150
                .Columns(2).Width = 150
                .Columns(3).Width = 150
                .Columns(4).Width = 150
                .Columns(7).Header.VisiblePosition = 1
            End With

            e.Layout.Bands(0).Summaries.Clear()
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Sub Guardar(codigo As Integer, cantidad As Integer)
        Dim cn As New CnIncidencia
        Dim msm As String = cn.Cn_Guardar_QRCosecha(cbxcampaña.ActiveRow.Cells(0).Value.ToString, VG_Cultivo, FI_DniUsuario, codigo, cantidad)
        If (msm = "OK") Then
            If (codigo = 0) Then
                msj_ok("GUARDADO CORRECTAMENTE")
            End If
            panel_nuevo.Visible = False
            Consultar()
        Else
            msj_advert(msm)
        End If

    End Sub
    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Close()
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        panel_imprimir.Visible = False
    End Sub
    Private codigo As Integer
    Private cantidad As Integer
    Private Sub btnimprimir_sticker_Click(sender As Object, e As EventArgs) Handles btnimprimir_sticker.Click
        Try
            If (dtg_Listado.Rows.Count = 0) Then
                msj_advert("Seleccione un Registro")
            Else
                If (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                    codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                    cantidad = dtg_Listado.ActiveRow.Cells(5).Value.ToString
                    panel_imprimir.Visible = True
                Else
                    msj_advert("Seleccione un Registro")
                End If
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            Dim tabla As DataTable = New DataTable()
            Dim column As DataColumn
            Dim row As DataRow
            column = New DataColumn()
            column.DataType = System.Type.[GetType]("System.String")
            column.ColumnName = "Codigo"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = Type.[GetType]("System.String")
            column.ColumnName = "Campaña"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = Type.[GetType]("System.String")
            column.ColumnName = "Cultivo"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = Type.[GetType]("System.String")
            column.ColumnName = "Fecha"
            tabla.Columns.Add(column)
            column = New DataColumn()
            column.DataType = Type.[GetType]("System.String")
            column.ColumnName = "Num"
            tabla.Columns.Add(column)

            For x = 1 To CInt(NumericUpDown1.Value)
                row = tabla.NewRow()
                cantidad = cantidad + 1
                row("Codigo") = "unidad" & dtg_Listado.ActiveRow.Cells(2).Value.ToString & "-" & dtg_Listado.ActiveRow.Cells(1).Value.ToString & "-" & cantidad.ToString
                row("Campaña") = dtg_Listado.ActiveRow.Cells(1).Value.ToString
                row("Cultivo") = dtg_Listado.ActiveRow.Cells(7).Value.ToString
                row("Fecha") = Now().Date.ToShortDateString
                row("Num") = cantidad
                tabla.Rows.Add(row)
            Next

            Guardar(codigo, cantidad)

            Dim stiReport1 = New Stimulsoft.Report.StiReport()
            Dim path As String = AppDomain.CurrentDomain.BaseDirectory & "\Reportes\QrCosecha.mrt"
            stiReport1.Load(path)
            stiReport1.Dictionary.Clear()
            tabla.TableName = "tmp"
            stiReport1.RegData(tabla)
            stiReport1.Dictionary.Synchronize()
            stiReport1.Render()
            stiReport1.Show()
            panel_imprimir.Visible = False
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub ListarCampañas()
        Dim obj As New CoAreas
        Dim cn As New CnAreas
        obj.Ruc = FI_RucEmpresa
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarCampañasNav(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione la Campaña"
        With cbxcampaña
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        panel_nuevo.Visible = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        panel_nuevo.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Guardar(0, 0)
    End Sub
End Class