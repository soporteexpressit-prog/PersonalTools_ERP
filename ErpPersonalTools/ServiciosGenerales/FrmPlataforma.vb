Imports System.Data
Imports System.Drawing
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmPlataforma
    Dim cn As New CnValvulas
    Public codigo As Integer = 0
    Private codtipolabor As Integer
    Dim tb As New DataTable
    Private array_lista As String

    Sub ConsultarDatos(codigo As Integer)
        tb = New DataTable
        tb = cn.Cn_ConsultarPlataforma(codigo).Copy
        dtg_Listado.DataSource = tb
    End Sub
    Sub listar_campañas()
        With cbxcamapaña
            .DataSource = cn.Cn_ConsultarCampañas()
            .DisplayMember = "Descripcion"
            .ValueMember = "cod"
            .Value = 1
        End With
    End Sub
    Private Sub cbxcamapaña_ValueChanged(sender As Object, e As EventArgs) Handles cbxcamapaña.ValueChanged
        Try
            ConsultarDatos(cbxcamapaña.Value)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub creacion_de_arrary()

        array_lista = ""
        For Each row As DataRow In tb.Rows

            array_lista = array_lista & "Update [dbo].[tbplataforma_carbono] SET [palto_motupe] =" & IIf(row("palto_motupe").ToString.Length = 0, "null", "'" & row("palto_motupe").ToString & "'") &
                ",[uva_motupe] =" & IIf(row("uva_motupe").ToString.Length = 0, "null", "'" & row("uva_motupe").ToString & "'") &
                ",[palto_olmos] =" & IIf(row("palto_olmos").ToString.Length = 0, "null", "'" & row("palto_olmos").ToString & "'") &
                ",[uva_olmos] = " & IIf(row("uva_olmos").ToString.Length = 0, "null", "'" & row("uva_olmos").ToString & "'") &
                ",[arandano_olmos] =" & IIf(row("arandano_olmos").ToString.Length = 0, "null", "'" & row("arandano_olmos").ToString & "'") & " WHERE cod=" & row("cod").ToString &
                ";" & "@"
        Next
        If (tb.Rows.Count = 1) Then
            array_lista = array_lista & "@"
        End If
        array_lista = array_lista.Substring(0, array_lista.Length - 1)
    End Sub

    Sub Guardar()
        Dim la As New CnValvulas
        Dim obj As New CoControlLabores
        obj.Cod = codigo
        creacion_de_arrary()
        obj.Array = array_lista
        Dim MensajeBgWk As String = ""
        MensajeBgWk = la.Cn_MantenimientoPlataforma(obj)
        VP_NewCod = obj.Codreturn
        msj_ok(MensajeBgWk)
    End Sub
    Private _dni_rp As String = ""

    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If MsgBox("¿ Desea Guardar ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                Guardar()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        WindowState = Windows.Forms.FormWindowState.Maximized
        listar_campañas()
        ConsultarDatos(cbxcamapaña.Value)
        dtg_Listado.DisplayLayout.Override.ActiveRowAppearance.BackColor = Color.Transparent
        dtg_Listado.DisplayLayout.Override.ActiveRowAppearance.BackColor2 = Color.Transparent
        dtg_Listado.DisplayLayout.Override.ActiveRowAppearance.BorderColor = Color.Green
        dtg_Listado.DisplayLayout.Override.ActiveRowAppearance.BorderColor2 = Color.Green
        dtg_Listado.DisplayLayout.Override.ActiveRowAppearance.ForeColor = Color.Black
        dtg_Listado.DisplayLayout.Override.ActiveCellAppearance.BackColor = Color.Blue
        dtg_Listado.DisplayLayout.Override.ActiveCellAppearance.BackColor2 = Color.Blue
        dtg_Listado.DisplayLayout.Override.ActiveCellAppearance.ForeColor = Color.White
        'basicas.Formato_Tablas_Grid(dtg_Listado)
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub
    Private Sub dtg_Listado_InitializeLayout_1(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                '.Override.AllowUpdate = DefaultableBoolean.True
                .Columns(0).Hidden = True
                .Columns(1).Hidden = True
                .Columns(2).Header.Caption = ""
                .Columns(2).MergedCellStyle = MergedCellStyle.Always
                '.Columns(2).CellAppearance.FontData.Bold = DefaultableBoolean.True
                .Columns(2).Width = 150
                .Columns(2).CellAppearance.BackColor = System.Drawing.SystemColors.ButtonFace
                .Columns(2).CellAppearance.ForeColor = Color.Black
                .Columns(3).Header.Caption = ""
                .Columns(3).Width = 250
                '.Columns(3).CellAppearance.FontData.Bold = DefaultableBoolean.True
                .Columns(3).MergedCellStyle = MergedCellStyle.Always
                .Columns(3).MergedCellContentArea = MergedCellContentArea.VirtualRect
                .Columns(3).MergedCellEvaluationType = MergedCellEvaluationType.MergeSameText
                .Columns(3).CellAppearance.BackColor = System.Drawing.SystemColors.ButtonFace
                .Columns(3).CellAppearance.ForeColor = Color.Black
                .Columns(4).Header.Caption = "DESCRIPCIÓN"
                .Columns(4).CellAppearance.BackColor = System.Drawing.SystemColors.ButtonFace
                .Columns(4).CellAppearance.ForeColor = Color.Black
                '.Columns(4).CellAppearance.FontData.Bold = DefaultableBoolean.True
                .Columns(4).Width = 300
                .Columns(5).Header.Caption = "PALTO MOTUPE"
                .Columns(5).Width = 200
                .Columns(5).CellAppearance.TextHAlign = HAlign.Center
                .Columns(6).Header.Caption = "UVA MOTUPE"
                .Columns(6).Width = 200
                .Columns(6).CellAppearance.TextHAlign = HAlign.Center
                .Columns(7).Header.Caption = "PALTO OLMOS"
                .Columns(7).Width = 200
                .Columns(7).CellAppearance.TextHAlign = HAlign.Center
                .Columns(8).Header.Caption = "UVA OLMOS"
                .Columns(8).Width = 200
                .Columns(8).CellAppearance.TextHAlign = HAlign.Center
                .Columns(9).Header.Caption = "ARÁNDANO OLMOS"
                .Columns(9).Width = 200
                .Columns(9).CellAppearance.TextHAlign = HAlign.Center

                Dim indice = 0
                For i = 0 To 4
                    .Columns(indice).CellClickAction = CellClickAction.RowSelect
                    .Columns(indice).CellActivation = Activation.NoEdit
                    indice = indice + 1
                Next
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub cbxcamapaña_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxcamapaña.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Seleccione Campaña"
                .Columns(1).Width = 300
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnnuevo_Click(sender As Object, e As EventArgs) Handles btnnuevo.Click
        Try
            Dim f As New FrmNuevaCampañaPlataforma
            f.ShowDialog()
            If (VP_NewRegist) Then
                listar_campañas()
                cbxcamapaña.Value = VP_NewCod
                VP_NewRegist = False
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class