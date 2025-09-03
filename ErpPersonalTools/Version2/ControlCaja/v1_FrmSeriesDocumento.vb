Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmSeriesDocumento
    Private codigo As Integer = 0
    Private operacion As Integer = 0
    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub
    Sub nuevo()
        Txt_Correlativo.Enabled = True
        Txt_Serie.Enabled = True
        btnguardar.Visible = True
        btnnuevo.Visible = False
        btneditar.Visible = False
        Txt_Serie.Focus()
    End Sub
    Sub cancelar()
        Txt_Correlativo.Enabled = False
        Txt_Serie.Enabled = False
        btnguardar.Visible = False
        btnnuevo.Visible = True
        btneditar.Visible = True
    End Sub
    Private Sub v1_FrmSeriesDocumento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            basicas.ListarSede(cbxsede)
            basicas.ListarTiposDoc(cbxtipodoc)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Consultar()
        Try
            Dim cn As New CnFundos
            ToolStrip1.Enabled = True
            Dim obj As New CoFundos
            obj.Descripcion = ""
            dtg_Listado.DataSource = cn.Cn_ConsultarSeriesDocumentos(obj)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        nuevo()
        codigo = 0
        operacion = 0
    End Sub

    Private Sub btncancelar_Click(sender As Object, e As EventArgs) Handles btncancelar.Click
        cancelar()
    End Sub
    Sub seleccionar()
        If (dtg_Listado.Rows.Count > 0) Then
            With dtg_Listado.ActiveRow
                codigo = .Cells(0).Value.ToString
                cbxsede.Text = .Cells(1).Value.ToString
                cbxtipodoc.Text = .Cells(2).Value.ToString
                Txt_Serie.Text = .Cells(3).Value.ToString
                Txt_Correlativo.Text = .Cells(4).Value.ToString
            End With
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub
    Private Sub btneditar_Click(sender As Object, e As EventArgs) Handles btneditar.Click
        Try
            nuevo()
            operacion = 1
            seleccionar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Mantenimiento()
        Dim cn As New CnSeriesDocumento
        Dim obj As New CoSeriesDocumento With {
            .Operacion = operacion,
            .Cod = codigo,
            .Serie = Txt_Serie.Text,
            .Correlativo = Txt_Correlativo.Text,
            .Codsede = cbxsede.Value,
            .Codtipodoc = cbxtipodoc.Value
        }
        Dim MensajeBgWk As String = cn.Cn_MantmSeriesDoc(obj)
        VP_NewCod = obj.Codreturn
        If (obj.Coderror = 0) Then
            msj_ok(MensajeBgWk)
            Consultar()
        Else
            msj_advert(MensajeBgWk)
        End If
    End Sub

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (operacion = 0 OrElse operacion = 1) Then
                If (Txt_Serie.Text.Length = 0) Then
                    msj_advert("Ingrese una Serie")
                    Txt_Serie.Select()
                    Txt_Serie.Focus()
                    Return
                ElseIf (Txt_Correlativo.Text.Length = 0) Then
                    msj_advert("Ingrese un Correlativo")
                    Txt_Correlativo.Select()
                    Txt_Correlativo.Focus()
                    Return
                End If
            End If

            Mantenimiento()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        Try
            operacion = 2
            seleccionar()
            Mantenimiento()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub Txt_Correlativo_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles Txt_Correlativo.KeyPress
        basicas.ValidarNumeros(e)
    End Sub

    Private Sub Txt_Serie_KeyPress(sender As Object, e As Windows.Forms.KeyPressEventArgs) Handles Txt_Serie.KeyPress
        basicas.ValidarLetrasyNumeros(e)
    End Sub

    Private Sub cbxtipodoc_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxtipodoc.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 300
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub cbxsede_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxsede.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 300
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 200
                .Columns(2).Width = 300
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class