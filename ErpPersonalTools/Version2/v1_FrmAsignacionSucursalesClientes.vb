
Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmAsignacionSucursalesClientes
    Dim cn_modelo As New CnModelos
    Dim MensajeBgWk As String = ""
    Public dniuser As String
    Dim vista As New DataView

    Private operacion As Integer
    Private codigo As Integer

    Sub Mantenimiento()
        Try
            MensajeBgWk = ""
            Dim obj As New CoModelo
            obj.Operacion = operacion
            obj.Cod = codigo
            obj.Dniuser = dniuser
            obj.Rucempresa = cbxempresa.Value
            MensajeBgWk = cn_modelo.Cn_v1_pa_asignar_sucursal_empresa(obj)
            VP_NewCod = obj.Codreturn
            msj_ok(MensajeBgWk)
            Consultar()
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
            ListarEmpresa()
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        Dim obj As New CoModelo
        obj.Dniuser = dniuser
        dtg_Listado.DataSource = cn_modelo.Cn_v1Consultar_AsignacionEmpresas(obj)
    End Sub

    Sub ListarEmpresa()
        Dim cn As New CnTipoBien
        Dim tb As New DataTable
        tb = cn.Cn_v1_ListarEmpresasSucursales().Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione la Empresa"
        With cbxempresa
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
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
                    .Columns(0).Width = 80
                    .Columns(0).Header.Caption = "Código"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Width = 100
                    .Columns(1).Header.Caption = "Ruc"
                    .Columns(2).Width = 300
                    .Columns(2).Header.Caption = "Empresa"
                End With
            End With
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub Lnk_Close_Click(sender As Object, e As EventArgs)
        Dispose()
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub cbxtipobien_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxempresa.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        Consultar()
    End Sub

    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        operacion = 1
        Mantenimiento()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        If (dtg_Listado.Rows.Count > 0) Then
            operacion = 0
            codigo = dtg_Listado.ActiveRow.Cells(0).Value.ToString
            Mantenimiento()
        Else
            msj_advert("Seleccione un Registro")
        End If

    End Sub
End Class