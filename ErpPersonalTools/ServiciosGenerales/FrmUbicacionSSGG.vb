Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmUbicacionSSGG
    Dim cn_tl As New CnTiposLabores
    Dim cod As Integer = 0

    Private Sub FrmFundos_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F5
                btn_buscar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub


    Private Sub FMant_Linea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid_TablasMaestrasSSGG(dtg_Listado)
            Consultar()
            basicas.Filtrar_Tabla(dtg_Listado, True)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Sub Consultar()
        'Consultamos los datos'
        ToolStrip1.Enabled = True
        Dim obj As New CoTiposLabores
        obj.Descripcion = txtdescripcion.Text
        dtg_Listado.DataSource = cn_tl.Cn_ConsultarUbicacionSsGg(obj)
        dtg_Listado.DisplayLayout.Bands(0).Groups.Clear()
        Dim band As UltraGridBand = dtg_Listado.DisplayLayout.Bands(0)
        band.RowLayoutStyle = RowLayoutStyle.GroupLayout
        Dim group1 As UltraGridGroup = band.Groups.Add("MyGroup1", "")
        band.Columns(1).RowLayoutColumnInfo.ParentGroup = group1
        Dim group As UltraGridGroup = band.Groups.Add("MyGroup", "Módulo")
        band.Columns(3).RowLayoutColumnInfo.ParentGroup = group
        band.Columns(4).RowLayoutColumnInfo.ParentGroup = group
        Dim group2 As UltraGridGroup = band.Groups.Add("MyGroup2", "Turno")
        band.Columns(6).RowLayoutColumnInfo.ParentGroup = group2
        band.Columns(7).RowLayoutColumnInfo.ParentGroup = group2
        Dim group4 As UltraGridGroup = band.Groups.Add("MyGroup4", "")
        band.Columns(9).RowLayoutColumnInfo.ParentGroup = group4
        Dim group3 As UltraGridGroup = band.Groups.Add("MyGroup3", "Válvula")
        band.Columns(11).RowLayoutColumnInfo.ParentGroup = group3
        band.Columns(12).RowLayoutColumnInfo.ParentGroup = group3
        Dim group5 As UltraGridGroup = band.Groups.Add("MyGroup5", "")
        band.Columns(13).RowLayoutColumnInfo.ParentGroup = group5
    End Sub



    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        'Establecemos el formato que queremos
        Try
            With e.Layout
                .GroupByBox.Hidden = True
                With .Override
                    .AllowAddNew = AllowAddNew.No
                    .AllowDelete = Infragistics.Win.DefaultableBoolean.False
                    .AllowUpdate = Infragistics.Win.DefaultableBoolean.True
                    .ActiveRowAppearance.TextTrimming = Infragistics.Win.TextTrimming.EllipsisCharacter
                End With
                With .Bands(0)
                    .Columns(0).Hidden = True
                    .Columns(1).Width = 130
                    .Columns(1).Header.Caption = "Fundo"
                    .Columns(1).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(2).Hidden = True
                    .Columns(3).Width = 100
                    .Columns(3).Header.Caption = "Módulo"
                    .Columns(3).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(4).Width = 90
                    .Columns(4).Header.Caption = "N° Dream"
                    .Columns(4).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(5).Hidden = True
                    .Columns(6).Width = 90
                    .Columns(6).Header.Caption = "N° Turno"
                    .Columns(6).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(7).Width = 100
                    .Columns(7).Header.Caption = "Turno"
                    .Columns(7).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(8).Hidden = True
                    .Columns(9).Width = 80
                    .Columns(9).Header.Caption = "Lote"
                    .Columns(9).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(10).Hidden = True
                    .Columns(11).Width = 80
                    .Columns(11).Header.Caption = "Ha"
                    .Columns(11).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(12).Width = 80
                    .Columns(12).Header.Caption = "N° Válvula"
                    .Columns(12).CellAppearance.TextHAlign = Infragistics.Win.HAlign.Center
                    .Columns(12).Header.VisiblePosition = 11
                    .Columns(11).Header.VisiblePosition = 12
                    .Columns(13).Header.Caption = "Seleccione"
                End With
            End With
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(1).MergedCellStyle = MergedCellStyle.Always
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(1).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(3).MergedCellStyle = MergedCellStyle.Always
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(3).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(4).MergedCellStyle = MergedCellStyle.Always
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(4).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(6).MergedCellStyle = MergedCellStyle.Always
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(6).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(7).MergedCellStyle = MergedCellStyle.Always
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(7).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(9).MergedCellStyle = MergedCellStyle.Always
            Me.dtg_Listado.DisplayLayout.Bands(0).Columns(9).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
            Me.dtg_Listado.DisplayLayout.Override.MergedCellAppearance.BackColor = Color.LightYellow
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Dtg_Listado_BeforeRowsDeleted(sender As Object, e As BeforeRowsDeletedEventArgs) Handles dtg_Listado.BeforeRowsDeleted
        e.DisplayPromptMsg = False
    End Sub


    Private Sub bcerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Close()
    End Sub

    Private Sub txtdescripcion_KeyPress(sender As Object, e As KeyPressEventArgs)
        basicas.ValidarLetrasyNumeros(e)
    End Sub

    Sub seleccionar()
        Try
            If dtg_Listado.Rows.Count > 0 AndAlso (dtg_Listado.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                VP_fundo = dtg_Listado.DisplayLayout.ActiveRow.Cells(1).Value.ToString
                VP_modulo = dtg_Listado.DisplayLayout.ActiveRow.Cells(3).Value.ToString
                VP_turno = dtg_Listado.DisplayLayout.ActiveRow.Cells(6).Value.ToString

                VP_Idvalvula = dtg_Listado.DisplayLayout.ActiveRow.Cells(10).Value.ToString
                VP_IdLote = dtg_Listado.DisplayLayout.ActiveRow.Cells(8).Value.ToString
                VP_lote = "N° Lote : " & dtg_Listado.DisplayLayout.ActiveRow.Cells(9).Value.ToString
                VP_valvula = "N° Válvula : " & dtg_Listado.DisplayLayout.ActiveRow.Cells(12).Value.ToString & "  --   Ha : " & dtg_Listado.DisplayLayout.ActiveRow.Cells(11).Value.ToString
                Close()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub txtdescripcion_KeyDown(sender As Object, e As KeyEventArgs) Handles txtdescripcion.KeyDown
        If (e.KeyData = Keys.Enter) Then
            Consultar()
        End If
    End Sub

    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click
        Consultar()
    End Sub

    Private Sub dtg_Listado_DoubleClickCell(sender As Object, e As DoubleClickCellEventArgs) Handles dtg_Listado.DoubleClickCell
        seleccionar()
    End Sub
End Class