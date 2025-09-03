Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports GMap.NET
Imports GMap.NET.MapProviders
Imports GMap.NET.WindowsForms
Imports GMap.NET.WindowsForms.Markers

Public Class v1_FrmRecorridoAgentes
    Dim overlay As GMapOverlay
    Public dniagente As String


    Sub CargarMapa()
        Try
            Dim obj As New CoUnidad
            Dim cn As New CnUnidadMaq
            obj.Alias = dniagente
            obj.Fechafiltro = dtfecha.Value
            Dim tstmp As New DataSet
            tstmp = cn.Cn_ConsultaTrazabilidadAgente(obj).Copy

            If (tstmp.Tables(0).Rows.Count = 0) Then
                GMapControl1.Visible = False
            Else
                GMapControl1.Visible = True

                GMaps.Instance.Mode = AccessMode.ServerAndCache
                GMapControl1.Overlays.Clear()

                Dim lat_indice As Double = 0
                Dim lng_indice As Double = 0

                Dim points As New List(Of PointLatLng)

                For Each row As DataRow In tstmp.Tables(0).Rows

                    Dim lat As Double = Double.Parse(row("Latitud").ToString(), CultureInfo.InvariantCulture)
                    Dim lng As Double = Double.Parse(row("Longitud").ToString(), CultureInfo.InvariantCulture)
                    If (lat_indice = 0) Then
                        lat_indice = lat
                        lng_indice = lng
                    End If
                    Dim point As New PointLatLng(lat, lng)
                    points.Add(point)


                    Dim marker As GMarkerGoogle

                    marker = New GMarkerGoogle(point, GMarkerGoogleType.blue_dot)

                    Select Case cbxhorario.SelectedIndex
                        Case 0
                        Case 1
                            marker.IsVisible = IIf(row("horario") = "AM", True, False)
                        Case 2
                            marker.IsVisible = IIf(row("horario") = "PM", True, False)
                    End Select

                    marker.ToolTipText = "N° Indice :" & row("indice_orden").ToString() & " " & " Hora : " & row("hora").ToString()
                    marker.ToolTipMode = MarkerTooltipMode.OnMouseOver
                    marker.ToolTip.Font = New Font("Arial", 10)

                    overlay = New GMapOverlay()
                    overlay.Markers.Add(marker)


                    GMapControl1.Overlays.Add(overlay)
                Next



                GMapControl1.MinZoom = 15
                GMapControl1.MaxZoom = 30
                GMapControl1.Zoom = 17
                GMapControl1.Position = New PointLatLng(lat_indice, lng_indice)
                GMapControl1.CanDragMap = True
                GMapControl1.DragButton = MouseButtons.Left
                GMapControl1.MapProvider = IIf(cbxtipomapas.SelectedIndex = 0, GMapProviders.GoogleMap, GMapProviders.GoogleSatelliteMap)
                ' Crear la ruta y agregarla al control GMapControl
                Dim route As New GMapRoute(points, "ruta")
                route.Stroke = New Pen(Color.Blue, 2)

                ' Crear una capa para la ruta
                Dim routeOverlay As New GMapOverlay("rutaOverlay")
                routeOverlay.Routes.Add(route)
                routeOverlay.IsVisibile = ckruta.Checked
                GMapControl1.Overlays.Add(routeOverlay)


            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbxtipomapas.SelectedIndex = 1
        cbxhorario.SelectedIndex = 0
        CargarMapa()
    End Sub
    Private Function GetCirclePoints(center As GMap.NET.PointLatLng, radius As Double, segments As Integer) As List(Of GMap.NET.PointLatLng)
        Dim points As New List(Of GMap.NET.PointLatLng)()
        Dim d As Double = radius * Math.PI / 180.0
        For i As Integer = 0 To segments - 1
            Dim angle As Double = 2 * Math.PI / segments * i
            Dim lat As Double = center.Lat + (d * Math.Sin(angle))
            Dim lng As Double = center.Lng + (d * Math.Cos(angle))
            points.Add(New GMap.NET.PointLatLng(lat, lng))
        Next
        Return points
    End Function

    Private Sub cbxtipomapas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxtipomapas.SelectedIndexChanged
        GMapControl1.MapProvider = IIf(cbxtipomapas.SelectedIndex = 0, GMapProviders.GoogleMap, GMapProviders.GoogleSatelliteMap)
    End Sub


    Private Sub btn_buscar_Click(sender As Object, e As EventArgs) Handles btn_buscar.Click

        CargarMapa()
    End Sub

    Private Sub ckagrupar_columnas_CheckedChanged(sender As Object, e As EventArgs) Handles ckruta.CheckedChanged, ckmarcador.CheckedChanged

        CargarMapa()
    End Sub



    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Dispose()
    End Sub


    Private Sub cbxhorario_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxhorario.SelectedIndexChanged

        CargarMapa()
    End Sub
End Class
