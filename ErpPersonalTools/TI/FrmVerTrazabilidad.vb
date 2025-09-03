Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmVerTrazabilidad
    Private cn_item As New CnItem
    Public cod_item As Integer = 0
    Private tbtmp As New DataTable
    Sub Consultar()
        Dim set1 As New DataSet
        Dim obj As New CoItem
        obj.Codigo = cod_item
        set1 = cn_item.Cn_Ver_Trazabilidad(obj)

        dtg_lista1.DataSource = set1.Tables(0)
        tbtmp = set1.Tables(1).Copy
        tbtmp.TableName = "tmp"

    End Sub
    Sub filtrar()
        Try
            If dtg_lista1.DataSource IsNot Nothing AndAlso (dtg_lista1.Rows.Count > 0) AndAlso (dtg_lista1.ActiveRow.Cells(0).Value.ToString.Length <> 0) Then
                Dim v As New DataView
                v.Table = tbtmp
                v.RowFilter = String.Format("CodTrans={0}", dtg_lista1.ActiveRow.Cells(0).Value.ToString)
                dtglista2.DataSource = v
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub FrmVerTrazabilidad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            basicas.Formato_Tablas_Grid(dtg_lista1)
            basicas.Formato_Tablas_Grid(dtglista2)
            Consultar()
            basicas.Filtrar_Tabla(dtg_lista1, True)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtg_lista1_AfterRowActivate(sender As Object, e As EventArgs) Handles dtg_lista1.AfterRowActivate
        filtrar()
    End Sub
    Private Sub dtg_lista1_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_lista1.ClickCell
        filtrar()
    End Sub

    Private Sub dtg_lista1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_lista1.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Kardex"
                .Columns(1).Width = 90
                .Columns(2).Header.Caption = "Ubicación"
                .Columns(3).Header.Caption = "Condición"
                .Columns(4).Header.Caption = "Tipo"
                .Columns(5).Header.Caption = "Nombre-Ltp / Otros"
                .Columns(5).Width = 250
                .Columns(6).Header.Caption = "Observación"
                .Columns(6).Width = 250
                .Columns(7).Header.Caption = "Fecha"
                .Columns(8).Hidden = True
                .Columns(7).Header.VisiblePosition = 1
            End With
            basicas.Totales_Formato(dtg_lista1, e, 1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtglista2_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtglista2.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Tipo"
                .Columns(1).Width = 160
                .Columns(2).Header.Caption = "Dni"
                .Columns(3).Header.Caption = "Persona"
                .Columns(3).Width = 250
                .Columns(4).Header.Caption = "Fecha"
                .Columns(5).Hidden = True
                .Columns(6).Header.Caption = "Área"
                .Columns(6).Width = 200
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class