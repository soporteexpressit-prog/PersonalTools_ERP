Imports System.Data
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmRegCapacitacion
    Public codigo As Integer = 0
    Dim ds As New DataSet
    Sub Listar_Tablas_Maestras()
        Try
            Dim cn As New CnCapacitacion
            ds = cn.Cn_Cons_Mano_de_Obra()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Listar_Capacitadores()
        Try
            Dim cn As New CnCapacitacion
            Dim tb As New DataTable
            tb = cn.Cn_Cons_Capacitadores().Copy

            With cbxexpositor
                .DataSource = tb
                .DisplayMember = tb.Columns(0).ColumnName
                .ValueMember = tb.Columns(0).ColumnName
                .Value = tb.Rows(0)(0)
            End With

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub FrmSSGG_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SendKeys.Send("{tab}")
            Case Keys.F12
                btnguardar.PerformClick()
            Case Keys.Escape
                btncerrar.PerformClick()
        End Select
    End Sub

    Sub Guardar()
        Dim la As New CnCapacitacion
        Dim obj As New Co_Capacitacion
        obj.Ubicacion = IIf(rbtmotupe.Checked, "SEDE TRUJILLO", "SEDE OLMOS")
        obj.Idcentrocapacitacion = cbxcentro.Value
        obj.Centrocapacitacion = cbxcentro.Text
        obj.Idtipocurso = cbxtipo_curso.Value
        obj.Tipocurso = cbxtipo_curso.Text
        obj.Curso = txtcurso.Text
        obj.Detalle = txtdetallecurso.Text
        obj.Expositor = cbxexpositor.Text
        obj.Duracion_horas = CDec(txtduracion.Text)
        obj.Fechainicio = dt1.Value
        obj.Fechafin = dt2.Value
        obj.Lista_dni = _lista_dnis
        obj.Costo = txtcosto.Text
        obj.Presupuesto = txtpresupuesto.Text
        obj.Sexo = IIf(cbxsexo.SelectedIndex = 0, "M", "F")
        If (rbtindividual.Checked) Then
            obj.Cantidad = 0
            obj.Dni_generico = ""
        Else
            obj.Cantidad = txtcantidad.Text
            obj.Dni_generico = txtdni.Text
        End If
        Dim MensajeBgWk As String = la.Cn_Registrar(obj)
        msj_ok(MensajeBgWk)
        VP_NewRegist = True
        dgv01.DataSource = Nothing
        dgv01.Rows.Clear()
    End Sub


    Private _lista_dnis As String = ""
    Function creacion_de_arrary() As String

        Dim array_valvulas As String = ""
        If (dgv01.Rows.Count = 0) Then
            array_valvulas = "0"
        Else
            For i = 0 To dgv01.Rows.Count - 1
                If (dgv01.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0) Then
                    array_valvulas = array_valvulas & dgv01.Rows(i).Cells(0).Value.ToString.Trim & ","
                End If
            Next
            If (dgv01.Rows.Count = 1) Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try

            If (txtcurso.Text.Length = 0) Then
                msj_advert("Ingrese el Curso")
            ElseIf (txtdetallecurso.Text.Length = 0) Then
                msj_advert("Ingrese el Detalle del Curso")

            ElseIf (txtduracion.Text.Length = 0) Then
                msj_advert("Ingrese la Duración")
            ElseIf (txtcosto.Text.Length = 0) Then
                msj_advert("Costo no Válido")
            ElseIf (txtpresupuesto.Text.Length = 0) Then
                msj_advert("Presupuesto no Válido")
            Else
                If (rbtindividual.Checked) Then
                    If (dgv01.Rows.Count = 0) Then
                        msj_advert("La lista de DNIs esta vacía")
                        Return
                    End If
                Else
                    If (txtcantidad.Text.Length = 0) Then
                        msj_advert("Cantidad de Registros no Válido")
                        txtcantidad.Focus()
                        Return
                    ElseIf (CInt(txtcantidad.Text) = 0) Then
                        msj_advert("Cantidad de Registros no Válido")
                        txtcantidad.Focus()
                        Return
                    ElseIf (txtdni.Text.Length = 0 OrElse txtdni.Text.Length < 8) Then
                        txtdni.Focus()
                        msj_advert("Dni no Válido")
                        Return
                    End If
                End If
                If MsgBox("¿Esta Seguro de Guardar la Información ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                    _lista_dnis = creacion_de_arrary()
                    Guardar()
                End If


            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Listar_Tablas_Maestras()
        Consultar_CentroCapacitacion()
        Consultar_TipoCurso()
        Listar_Capacitadores()
        cbxsexo.SelectedIndex = 0
    End Sub


    Sub Consultar_CentroCapacitacion()
        With cbxcentro
            .DataSource = ds.Tables(0)
            .DisplayMember = "descripcion"
            .ValueMember = "idcentro_capacitacion"
            .Value = ds.Tables(0).Rows(0)(0)
        End With
    End Sub
    Sub Consultar_TipoCurso()
        With cbxtipo_curso
            .DataSource = ds.Tables(1)
            .DisplayMember = "DESCRIPCION"
            .ValueMember = "IDTIPOCURSO"
            .Value = ds.Tables(1).Rows(0)(0)
        End With
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        VP_NewRegist = False
        Dispose()
    End Sub


    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles btnpegar.Click
        Dim s As String = Clipboard.GetText()                   'Get clipboard data as a string
        Dim rows As String() = s.Split(ControlChars.NewLine)    'Split into rows
        Dim i, j As Integer                                     'Counters
        'Delete current grid
        If (dgv01.Rows.Count > 0) Then
            dgv01.Rows.Clear()
            'For i = 0 To dgv01.Rows.Count - 1
            '    dgv01.Rows.Remove(dgv01.Rows(i))
            'Next
        End If
        Dim r As Integer = 0
        If (rows.Length = 1) Then
            r = 1
        Else
            r = 2
        End If
        Try
            For i = 0 To rows.Length - r
                'Add new row
                If dgv01.Rows.Count < rows.Length Then
                    dgv01.Rows.Add()
                End If
                'Split row into cells
                Dim bufferCell As String() = rows(i).Split(ControlChars.Tab)
                'Copy to grid, cell by cell
                For j = 0 To bufferCell.Length - 1
                    'Remove line feed characters 
                    If bufferCell(j).ToString.Contains(ControlChars.Lf) Then
                        bufferCell(j) = bufferCell(j).ToString.Replace(ControlChars.Lf, "")
                    End If
                    dgv01.Item(j, i).Value = bufferCell(j)
                Next
            Next

            lblnumregistros.Text = "N° Items : " & (dgv01.Rows.Count).ToString
        Catch
            MessageBox.Show("Error al copiar los datos " & ControlChars.NewLine &
            "El número de columnas será máx. " & dgv01.ColumnCount)
        End Try
    End Sub

    Private Sub btneliminar_Click_1(sender As Object, e As EventArgs) Handles btneliminar.Click
        dgv01.Rows.Clear()
        lblnumregistros.Text = "N° Items a Filtrar : N° 0"
    End Sub

    Private Sub txtduracion_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtduracion.KeyPress, txtcosto.KeyPress, txtpresupuesto.KeyPress
        basicas.ValidarNumerosDecimales(e)
    End Sub

    Private Sub cbxcentro_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxcentro.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Descripción"
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub cbxtipo_curso_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxtipo_curso.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Código"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Descripción"
                .Columns(1).Width = 350
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub txtdni_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtdni.KeyPress, txtcantidad.KeyPress
        basicas.ValidarNumeros(e)
    End Sub
    Sub validar()
        If (rbtindividual.Checked) Then
            grupo_dnis.Visible = True
        Else
            grupo_dnis.Visible = False
        End If
    End Sub
    Private Sub rbtindividual_CheckedChanged(sender As Object, e As EventArgs) Handles rbtindividual.CheckedChanged
        validar()
    End Sub

    Private Sub rbtmasivo_CheckedChanged(sender As Object, e As EventArgs) Handles rbtmasivo.CheckedChanged
        validar()
    End Sub

    Private Sub cbxexpositor_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxexpositor.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Descripción"
                .Columns(0).Width = 350
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class