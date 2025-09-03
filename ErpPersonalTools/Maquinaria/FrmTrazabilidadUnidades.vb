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

Public Class FrmTrazabilidadUnidades
    Dim overlay As GMapOverlay
    Public valias As String = ""
    Dim actualizar_velocidades As Boolean

    Private Sub CheckedListBox1_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles CheckedListBox1.ItemCheck
        If actualizar_velocidades = False Then
            CargarMapa()
        End If
    End Sub
    Sub CargarMapa()
        Try
            Dim numexcesos As Integer = 0
            Dim obj As New CoUnidad
            Dim cn As New CnUnidadMaq
            obj.Alias = valias
            obj.Fechafiltro = dtfecha.Value
            Dim tstmp As New DataSet
            tstmp = cn.Cn_ConsultaTrazabilidad(obj).Copy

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
                    Dim evento As String = row("evento").ToString
                    If (Double.Parse(row("velocidad")) >= 15) Then
                        numexcesos = numexcesos + 1
                    End If
                    'Estacionado', 'Fin Parada', 'Inicio Parada', 'Motor Encendido'
                    Select Case evento
                        Case "Estacionado"
                            marker = New GMarkerGoogle(point, GMarkerGoogleType.blue_dot)
                            marker.IsVisible = ck1.Checked
                'Case "Fin Parada"
                '    marker = New GMarkerGoogle(point, GMarkerGoogleType.blue_dot)
                '    marker.IsVisible = ck3.Checked
                        Case "En movimiento"
                            marker = New GMarkerGoogle(point, GMarkerGoogleType.orange_dot)
                            marker.IsVisible = ck4.Checked
                        Case "Exceso Velocidad"
                            marker = New GMarkerGoogle(point, GMarkerGoogleType.red_dot)
                            marker.IsVisible = ck5.Checked
                            'Case "Inicio Parada"
                            '    marker = New GMarkerGoogle(point, GMarkerGoogleType.blue_dot)
                            '    marker.IsVisible = ck6.Checked

                            'Case Else
                            '    marker = New GMarkerGoogle(point, GMarkerGoogleType.blue) 'icono predeterminado si el tipo de desconexión no coincide con ninguno de los casos anteriores
                            '    marker.IsVisible = ck11.Checked
                    End Select

                    'If (actualizar_velocidades = False) Then
                    '    For i As Integer = 0 To CheckedListBox1.Items.Count - 1
                    '        If (row("velocidad") = CheckedListBox1.GetItemText(i).ToString) Then
                    '            marker.IsVisible = CheckedListBox1.GetItemChecked(i)
                    '        End If
                    '    Next
                    'End If

                    Select Case cbxhorario.SelectedIndex
                        Case 0
                        Case 1
                            marker.IsVisible = IIf(row("horario") = "AM", True, False)
                        Case 2
                            marker.IsVisible = IIf(row("horario") = "PM", True, False)
                    End Select

                    marker.ToolTipText = "N° Indice :" & row("indice_orden").ToString() & " " & row("evento").ToString() & " Velocidad : " & row("velocidad").ToString() & " Hora : " & row("hora").ToString()
                    marker.ToolTipMode = MarkerTooltipMode.OnMouseOver
                    marker.ToolTip.Font = New Font("Arial", 10)

                    overlay = New GMapOverlay()
                    overlay.Markers.Add(marker)


                    GMapControl1.Overlays.Add(overlay)
                Next
                Dim hp As Double = 0

                For Each row As DataRow In tstmp.Tables(2).Rows
                    hp = Double.Parse(IIf(row("total_minutos").ToString.Length = 0, 0, row("total_minutos")))

                Next
                If (hp <> 0) Then
                    lblhorasparadas.Text = "Total Horas de Paradas : " & (hp / 60).ToString
                Else
                    lblhorasparadas.Text = "Total Horas de Paradas : 0"
                End If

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



                '' Crear un marcador en el centro del círculo
                'Dim marker2 As New GMap.NET.WindowsForms.Markers.GMarkerGoogle(New GMap.NET.PointLatLng(-6.0924532, -79.9581843), GMap.NET.WindowsForms.Markers.GMarkerGoogleType.green)

                '' Crear un círculo alrededor del marcador
                'Dim polygon As New GMapPolygon(GetCirclePoints(New GMap.NET.PointLatLng(-6.0924532, -79.9581843), 0.3, 40), "radio")
                'polygon.Stroke = New Pen(Color.Red, 1)

                '' Crear una capa para el círculo
                'Dim overlay2 As New GMapOverlay("radioOverlay")
                'overlay2.Markers.Add(marker2)
                'overlay2.Polygons.Add(polygon)
                'GMapControl1.Overlays.Add(overlay2)


                '' Crear una lista de puntos
                'Dim puntos As New List(Of PointLatLng)()

                '' Agregar algunos puntos aleatorios a la lista
                'Dim random As New Random()
                'For i As Integer = 0 To 10
                '    puntos.Add(New PointLatLng(random.NextDouble() * (90 - -90) + -90, random.NextDouble() * (180 - -180) + -180))
                'Next

                '' Crear una capa de mapa de calor
                'Dim capaCalor As New GMapOverlay("Capa de calor")

                '' Crear un polígono para representar el mapa de calor
                'Dim poligonoCalor As New GMapPolygon(puntos, "Mapa de calor")
                'poligonoCalor.Fill = New SolidBrush(Color.FromArgb(50, Color.Red)) ' Establecer el color de relleno del polígono
                'poligonoCalor.Stroke = New Pen(Color.Red, 1) ' Establecer el color del borde del polígono
                'capaCalor.Polygons.Add(poligonoCalor) ' Agregar el polígono a la capa de mapa de calor

                '' Agregar la capa de mapa de calor al control de mapa
                'GMapControl1.Overlays.Add(capaCalor)
                lblnumexcesos.Text = "N° Excesos Velocidad : " & numexcesos.ToString
            End If

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cbxtipomapas.SelectedIndex = 1
        cbxhorario.SelectedIndex = 0
        actualizar_velocidades = True
        CargarMapa()
        actualizar_velocidades = False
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
        actualizar_velocidades = True
        CargarMapa()
    End Sub

    Private Sub ckagrupar_columnas_CheckedChanged(sender As Object, e As EventArgs) Handles ckruta.CheckedChanged, ckmarcador.CheckedChanged
        actualizar_velocidades = False
        CargarMapa()
    End Sub

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        GMaps.Instance.Mode = AccessMode.ServerOnly
        GMaps.Instance.UseGeocoderCache = True
        GMaps.Instance.UsePlacemarkCache = True

        ' Configuración del mapa
        GMapControl1.MapProvider = GMapProviders.GoogleSatelliteMap
        GMapControl1.Position = New PointLatLng(-6.223877, -79.734708) ' Lima, Perú
        GMapControl1.MinZoom = 15
        GMapControl1.MaxZoom = 30
        GMapControl1.Zoom = 17

        ' Creación de la zona de Lima
        Dim polyOverlay As GMapOverlay = New GMapOverlay("CHOLOQUE")
        Dim polyPoints As List(Of PointLatLng) = New List(Of PointLatLng)()
        polyPoints.Add(New PointLatLng(-6.223877, -79.734708)) ' San Isidro
        polyPoints.Add(New PointLatLng(-6.225958, -79.734752)) ' Lince
        polyPoints.Add(New PointLatLng(-6.225969, -79.733691)) ' Lima
        polyPoints.Add(New PointLatLng(-6.225752, -79.733627)) ' Santa Anita
        polyPoints.Add(New PointLatLng(-6.225822, -79.733386)) ' Miraflores
        polyPoints.Add(New PointLatLng(-6.22548, -79.73331))

        Dim polygon As GMapPolygon = New GMapPolygon(polyPoints, "M02-T03-15")
        polygon.Stroke = New Pen(Color.Red, 2)
        polygon.Fill = New SolidBrush(Color.FromArgb(50, Color.Red))
        polyOverlay.Polygons.Add(polygon)
        GMapControl1.Overlays.Add(polyOverlay)
    End Sub

    Private Sub btn_cerrar_Click(sender As Object, e As EventArgs) Handles btn_cerrar.Click
        Dispose()
    End Sub

    Private Sub Ck2_CheckedChanged(sender As Object, e As EventArgs) Handles ck1.CheckedChanged, ck4.CheckedChanged, ck5.CheckedChanged
        actualizar_velocidades = False
        CargarMapa()
    End Sub

    Private Sub Cbxhorario_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbxhorario.SelectedIndexChanged
        actualizar_velocidades = False
        CargarMapa()
    End Sub

End Class
