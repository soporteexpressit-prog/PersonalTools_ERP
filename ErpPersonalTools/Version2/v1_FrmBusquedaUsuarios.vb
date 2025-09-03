Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmBusquedaUsuarios
    Dim cn_usu As New CnUsuarios
    Private Sub FrmModelo_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub

    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_Listado)
            Consultar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        ToolStrip1.Enabled = True
        Dim obj As New CoUsuarios
        obj.Ruc = FI_RucEmpresa
        dtg_Listado.DataSource = cn_usu.Cn_v1_ConsultarUsuarios(obj)
        basicas.Filtrar_Tabla(dtg_Listado, True)
    End Sub

    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Damos el Formato a nuestra Grilla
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
                    .Columns(0).Width = 120
                    .Columns(0).Header.Caption = "Dni"
                    .Columns(0).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Right
                    .Columns(1).Hidden = True
                    .Columns(2).Width = 180
                    .Columns(2).Header.Caption = "Área"
                    .Columns(3).Hidden = True
                    .Columns(4).Width = 180
                    .Columns(4).Header.Caption = "SubÁrea"
                    .Columns(5).Width = 300
                    .Columns(5).Header.Caption = "Datos"
                    .Columns(6).Header.Caption = "Cargos"
                    .Columns(6).Width = 180
                    .Columns(7).Header.Caption = "Correo"
                    .Columns(7).Width = 180
                    .Columns(8).Hidden = True
                    .Columns(9).Hidden = True
                    .Columns(10).Hidden = True
                    .Columns(2).Header.VisiblePosition = 0
                    .Columns(4).Header.VisiblePosition = 1
                    .Columns(6).Header.VisiblePosition = 2
                    .Columns(0).Header.VisiblePosition = 3
                    .Columns(5).Header.VisiblePosition = 4
                End With
            End With
            basicas.Totales_Formato(dtg_Listado, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub

    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_DniResponsable = ""
        VP_Responsable = ""
        Close()
    End Sub
    Private Sub FBus_ProdIng_KeyPress(sender As Object, e As KeyPressEventArgs) Handles MyBase.KeyPress
        If e.KeyChar = Chr(Keys.Enter) Then
            SendKeys.Send("{tab}")
        End If
    End Sub
    Private Sub dtg_Listado_KeyDown(sender As Object, e As KeyEventArgs) Handles dtg_Listado.KeyDown
        If e.KeyData = Keys.Enter Then
            seleccionar()
        End If
    End Sub
    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_DniResponsable = dtg_Listado.ActiveRow.Cells(0).Value.ToString
                VP_Responsable = dtg_Listado.ActiveRow.Cells(5).Value.ToString
                VP_CorreoResponsable = dtg_Listado.ActiveRow.Cells(7).Value.ToString
                VP_CodAreaUsuario = dtg_Listado.ActiveRow.Cells(8).Value.ToString
                VP_ResponsableAbrevSubArea = dtg_Listado.ActiveRow.Cells(9).Value.ToString
                VP_ResponsableAbrev = dtg_Listado.ActiveRow.Cells(10).Value.ToString
                Close()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        seleccionar()
    End Sub

    Private Sub btnnuevo_modelo_Click(sender As Object, e As EventArgs) Handles btnnuevo_modelo.Click
        Dim f As New FrmUsuarios
        f.Text = "PERSONAS"
        f.TitleText = "<b>PERSONAS</b>"
        f.tipo = "COLABORADOR"
        VP_NewRegist = True
        f.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            Consultar()
        Else
            Close()
        End If
        VP_NewRegist = False
    End Sub

    Private Sub btn_buscar_Click(sender As Object, e As EventArgs)
        Consultar()
    End Sub

    Private Sub txtdatos_KeyDown(sender As Object, e As KeyEventArgs)
        If (e.KeyData = Keys.Enter) Then
            Consultar()
        End If
    End Sub
End Class