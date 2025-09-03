Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports CapaNegocio
Imports GMap.NET
Imports GMap.NET.MapProviders
Imports GMap.NET.WindowsForms
Imports GMap.NET.WindowsForms.Markers
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmZonificacionLotes

    Dim tbtmp1 As New DataTable
    Dim tbtmp2 As New DataTable

    Sub Consultar()
        Dim cn As New CnUnidadMaq
        Dim tstmp As New DataSet

        tstmp = cn.Cn_ConsultaLotesGelozalizados().Copy
        tbtmp1 = tstmp.Tables(0).Copy
        tbtmp2 = tstmp.Tables(1).Copy

        dtg_Listado.DataSource = tstmp.Tables(0)
    End Sub

    Private Sub FrmZonificacionLotes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        num_zoom.Minimum = 10
        num_zoom.Maximum = 20
        basicas.Formato_Tablas_Grid(dtg_Listado)
        cbxtipomapas.SelectedIndex = 1
        Consultar()
    End Sub

    Private Sub cbxtipomapas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxtipomapas.SelectedIndexChanged
        GMapControl1.MapProvider = If(cbxtipomapas.SelectedIndex = 0, GMapProviders.GoogleMap, GMapProviders.GoogleSatelliteMap)
    End Sub

    Private Sub dtg_Listado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtg_Listado.ClickCell
        Try
            With dtg_Listado.ActiveRow
                If (.Cells("codigo").Value.ToString().Length <> 0) Then
                    Selecionar(.Cells("codigo").Value.ToString())
                    CargarMapa()
                    Pintar()
                End If
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Selecionar(codlote As String)
        Try
            For Each row As DataRow In tbtmp1.Rows
                If (row("codigo") = codlote AndAlso row("seleccion") = 0) Then
                    row("seleccion") = 1
                ElseIf (row("codigo") = codlote AndAlso row("seleccion") = 1) Then
                    row("seleccion") = 0
                End If
            Next
            tbtmp1.AcceptChanges()
            dtg_Listado.DataSource = tbtmp1
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Pintar()
        For i = 0 To dtg_Listado.Rows.Count - 1
            If (dtg_Listado.Rows(i).Cells("seleccion").Value = 1) Then
                For ii = 0 To 0
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor2 = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor2 = Drawing.Color.GreenYellow
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.ForeColor = Drawing.Color.Black
                    dtg_Listado.Rows(i).Cells(ii).Appearance.ForeColor = Drawing.Color.Black
                Next
            Else
                For ii = 0 To 0
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.BackColor2 = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).Appearance.BackColor2 = Drawing.Color.Transparent
                    dtg_Listado.Rows(i).Cells(ii).ActiveAppearance.ForeColor = Drawing.Color.White
                Next
            End If
        Next
    End Sub

    Sub CargarMapa()
        GMapControl1.Overlays.Clear()
        GMaps.Instance.Mode = AccessMode.ServerOnly
        GMaps.Instance.UseGeocoderCache = True
        GMaps.Instance.UsePlacemarkCache = True
        ' Configuración del mapa

        GMapControl1.MinZoom = 10
        GMapControl1.MaxZoom = 30
        GMapControl1.Zoom = num_zoom.Value
        GMapControl1.CanDragMap = True
        GMapControl1.DragButton = MouseButtons.Left
        GMapControl1.MapProvider = GMapProviders.GoogleSatelliteMap
        Dim lat_indice As Double = 0
        Dim lng_indice As Double = 0
        ' Creación de la zona de Lima
        Dim v_seleccionados As New DataView
        tbtmp1.TableName = "tb1"
        v_seleccionados.Table = tbtmp1
        v_seleccionados.RowFilter = "seleccion=1"
        For Each row As DataRow In v_seleccionados.ToTable().Rows
            Dim v_codigo As New DataView
            tbtmp2.TableName = "tb2"
            v_codigo.Table = tbtmp2
            v_codigo.RowFilter = String.Format("codigo='{0}'", row("codigo"))
            Dim polyOverlay As GMapOverlay = New GMapOverlay(row("codigo").ToString())
            Dim polyPoints As List(Of PointLatLng) = New List(Of PointLatLng)()
            Dim markerOverlay As GMapOverlay = New GMapOverlay(row("codigo").ToString())
            For Each row2 As DataRow In v_codigo.ToTable().Rows
                Dim lat As Double = Double.Parse(row2("Latitud").ToString(), CultureInfo.InvariantCulture)
                Dim lng As Double = Double.Parse(row2("Longitud").ToString(), CultureInfo.InvariantCulture)
                If (row2("etiqueta").ToString() = "S") Then
                    lat_indice = lat
                    lng_indice = lng
                    Dim marker As GMarkerGoogle
                    If (row2("cultivo").ToString().Equals("PALTO")) Then
                        marker = New GMarkerGoogle(New PointLatLng(lat, lng), New Bitmap(Global.PersonalTools.My.Resources.Resources.ico_palta))
                    ElseIf (row2("cultivo").ToString().Equals("ARÁNDANO")) Then
                        marker = New GMarkerGoogle(New PointLatLng(lat, lng), New Bitmap(Global.PersonalTools.My.Resources.Resources.icon_arandano))
                    Else
                        marker = New GMarkerGoogle(New PointLatLng(lat, lng), New Bitmap(Global.PersonalTools.My.Resources.Resources.ico_uva_verde_mediano))
                    End If
                    marker.Tag = row("cod").ToString()
                    marker.ToolTipText = "Lote : " & row("codigo").ToString() & Environment.NewLine & "Cultivo: " & row("Cultivo").ToString()
                    marker.ToolTip.Font = New Font(marker.ToolTip.Font.FontFamily, 10) ' Establecer el tamaño de fuente a 16 puntos
                    marker.ToolTipMode = MarkerTooltipMode.OnMouseOver
                    marker.ToolTip.Fill = New SolidBrush(Color.White)
                    marker.ToolTip.Foreground = Brushes.Black
                    marker.ToolTip.Stroke = New Pen(Color.Lime)
                    marker.ToolTip.TextPadding = New Size(20, 10)
                    marker.IsVisible = ckvermarcador.Checked
                    markerOverlay.Markers.Add(marker)
                Else
                    polyPoints.Add(New PointLatLng(lat, lng))
                End If
            Next
            Dim polygon As GMapPolygon = New GMapPolygon(polyPoints, row("codigo").ToString())

            If (row("cultivo").ToString().Equals("PALTO")) Then
                polygon.Stroke = New Pen(Color.Green, 2)
                polygon.Fill = New SolidBrush(Color.FromArgb(100, Color.DarkGreen))
            ElseIf (row("cultivo").ToString().Equals("ARÁNDANO")) Then
                polygon.Stroke = New Pen(Color.BlueViolet, 2)
                polygon.Fill = New SolidBrush(Color.FromArgb(100, Color.BlueViolet))
            Else

                polygon.Stroke = New Pen(Color.LimeGreen, 2)
                polygon.Fill = New SolidBrush(Color.FromArgb(50, Color.LimeGreen))
            End If
            polyOverlay.Polygons.Add(polygon)
            GMapControl1.Overlays.Add(markerOverlay)
            GMapControl1.Overlays.Add(polyOverlay)
        Next
        GMapControl1.Position = New PointLatLng(lat_indice, lng_indice)
    End Sub

    Private Sub Dtg_Listado_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtg_Listado.ClickCellButton
        Try
            With dtg_Listado
                If (e.Cell.Column.Key = "btneditar") Then
                    Try
                        Dim f As New FrmRegGeolocalizacion
                        f.codigo = .ActiveRow.Cells("cod").Value.ToString
                        f.ShowDialog()
                        Consultar()
                        CargarMapa()
                    Catch ex As Exception
                        basicas.controlException(Name, ex)
                    End Try
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub dtg_Listado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtg_Listado.InitializeLayout
        Try
            With e.Layout.Bands(0)
                Dim vl As ValueList = New ValueList()
                vl.ValueListItems.Add(True, "1")
                vl.ValueListItems.Add(False, "0")
                .Columns(0).ValueList = vl
                .Columns(0).Style = UltraWinGrid.ColumnStyle.CheckBox
                .Columns(0).CellClickAction = CellClickAction.Edit
                .Columns("codigo").Hidden = True
                .Columns("cod").Hidden = True

                .Columns("btneditar").Header.Caption = ""
                .Columns("btneditar").Width = 100
                .Columns("btneditar").Style = UltraWinGrid.ColumnStyle.Button
                .Columns("btneditar").CellButtonAppearance.Image = My.Resources.modificar
                .Columns("btneditar").ButtonDisplayStyle = UltraWinGrid.ButtonDisplayStyle.Always
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    'Private Sub dtg_Listado_BeforeSelectChange(sender As Object, e As BeforeSelectChangeEventArgs) Handles dtg_Listado.BeforeSelectChange
    '    Try

    '        With dtg_Listado.ActiveRow
    '            If (.Cells("codigo").Value.ToString().Length <> 0) Then
    '                Selecionar(.Cells("codigo").Value.ToString())
    '                CargarMapa()
    '                Pintar()
    '            End If
    '        End With
    '    Catch ex As Exception
    '        basicas.controlException(Name, ex)
    '    End Try
    'End Sub

    Private Sub num_zoom_ValueChanged(sender As Object, e As EventArgs) Handles num_zoom.ValueChanged
        GMapControl1.Zoom = num_zoom.Value
    End Sub

    Private Sub SeleccionarTodosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SeleccionarTodosToolStripMenuItem.Click
        If (dtg_Listado.Rows.Count > 0) Then

            For Each row In dtg_Listado.Rows.GetFilteredInNonGroupByRows()
                Selecionar(row.Cells("codigo").Value.ToString())
            Next
            CargarMapa()
            Pintar()
            dtg_Listado.DataSource = tbtmp1
        Else
            MessageBox.Show("No existe ningún Registro", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub
    Sub Opcion(seleccionar As Integer)
        Try
            For Each row As DataRow In tbtmp1.Rows
                row("seleccion") = seleccionar
            Next
            tbtmp1.AcceptChanges()
            dtg_Listado.DataSource = tbtmp1
            CargarMapa()
            Pintar()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub GMapControl1_OnMarkerClick(marker As GMapMarker, e As MouseEventArgs) Handles GMapControl1.OnMarkerClick
        Dim codigoLote As String = (marker.Tag.ToString)
        'msj_ok(codigoLote)
        Dim f As New FrmRegGeolocalizacion
        f.codigo = codigoLote
        f.ShowDialog()
        Consultar()
        CargarMapa()
    End Sub
    Private Sub BorrarSelecciónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BorrarSelecciónToolStripMenuItem.Click
        If (dtg_Listado.Rows.Count > 0) Then
            Opcion(0)
        Else
            MessageBox.Show("No existe ningún Registro", "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub


    Private Sub ckvermarcador_CheckStateChanged(sender As Object, e As EventArgs) Handles ckvermarcador.CheckStateChanged
        CargarMapa()
    End Sub
End Class


