Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class v1_FrmRegProgramacionPersonal
    Public codigo As Integer = 0
    Public Dttmp2 As New DataTable("Temp2")
    Public Dttmp3 As New DataTable("Temp3")
    Dim tb_conceptos As New DataTable
    Sub TablaTmp()
        Try
            ' Create Columns
            Dttmp2 = New DataTable("Temp2")
            Dttmp2.Columns.Add("codlote", GetType(String))
            Dttmp2.Columns.Add("Modulo", GetType(String))
            Dttmp2.Columns.Add("Turno", GetType(String))
            Dttmp2.Columns.Add("Lote", GetType(String))
            dtgtmp1.DataSource = Dttmp2
            basicas.Formato_Tablas_Grid(dtgtmp1)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub TablaTmpPersona()
        Try
            ' Create Columns
            Dttmp3 = New DataTable("Temp3")
            Dttmp3.Columns.Add("dni", GetType(String))
            Dttmp3.Columns.Add("datos", GetType(String))
            dtgpersonas.DataSource = Dttmp3
            basicas.Formato_Tablas_Grid(dtgpersonas)
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Listar_Lotes()
        Try
            Dim cn As New CnDescuentos
            tb_conceptos = cn.Cn_ConsultarLotes(VG_Cultivo)
            With cbxlotes
                .DataSource = tb_conceptos
                .DisplayMember = tb_conceptos.Columns("codlote").ColumnName
                .ValueMember = tb_conceptos.Columns(0).ColumnName
                .Value = tb_conceptos.Rows(0)(0)
            End With

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Guardar()
        Dim la As New CnDescuentos
        Dim obj As New Co_Descuentos With {
            .Fecha = dtf1.Value,
            .Fecha2 = dtf2.Value,
            .Lista_dni = _lista_dni,
            .Lista_lotes = _lista_lotes,
            .User = FI_DniUsuario,
            .Cultivo = VG_Cultivo
        }
        Dim MensajeBgWk As String = la.Cn_RegistrarProgramacionCaporal(obj)
        msj_ok(MensajeBgWk)
        VP_NewRegist = True
        Dispose()
    End Sub

    Private _lista_lotes As String = ""
    Private _lista_dni As String = ""
    Function creacion_de_arrary() As String

        Dim array_valvulas As String = ""
        If (dtgtmp1.Rows.Count = 0) Then
            array_valvulas = "0"
        Else
            For i = 0 To dtgtmp1.Rows.Count - 1
                If (dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0) Then
                    array_valvulas = array_valvulas & dtgtmp1.Rows(i).Cells(0).Value.ToString.Trim & ","
                End If
            Next
            If (dtgtmp1.Rows.Count = 1) Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Function creacion_de_arrary_dni() As String

        Dim array_valvulas As String = ""
        If (dtgpersonas.Rows.Count = 0) Then
            array_valvulas = "0"
        Else
            For i = 0 To dtgpersonas.Rows.Count - 1
                If (dtgpersonas.Rows(i).Cells(0).Value.ToString.Trim.Length <> 0) Then
                    array_valvulas = array_valvulas & dtgpersonas.Rows(i).Cells(0).Value.ToString.Trim & ","
                End If
            Next
            If (dtgpersonas.Rows.Count = 1) Then
                array_valvulas = array_valvulas & ","
            End If
            array_valvulas = array_valvulas.Substring(0, array_valvulas.Length - 1)
        End If
        Return array_valvulas
    End Function
    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click
        Try
            If (dtf1.Value > dtf2.Value) Then
                msj_advert("La fecha de inicio no es Válida (No puede ser mayor a la fecha final)")
            ElseIf (dtgtmp1.Rows.Count = 0) Then
                msj_advert("No ha agregado ningún Lote")
            Else
                _lista_lotes = creacion_de_arrary()
                _lista_dni = creacion_de_arrary_dni()
                Guardar()
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub



    Private Sub FrmSSGG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtf1.Value = Now.Date
        dtf2.Value = Now.Date
        Listar_Lotes()
        TablaTmp()
        TablaTmpPersona()
    End Sub

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click

        If (dtgtmp1.Rows.Count > 0) Then
            If MsgBox("¿Esta Seguro de Cerrar el Formulario?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
                VP_NewRegist = False
                Dispose()
            End If
        Else
            VP_NewRegist = False
            Dispose()
        End If
    End Sub



    Private Sub cbxlotes_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxlotes.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(3).Header.Caption = "Modulo"
                .Columns(3).Width = 100
                .Columns(4).Header.Caption = "Turno"
                .Columns(4).Width = 100
                .Columns(5).Header.Caption = "Lote"
                .Columns(5).Width = 100
                .Columns("CODLOTE").Hidden = True
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Function Validar_Lista(codlote As String) As Boolean
        Dim v As Boolean = False
        If (dtgtmp1.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgtmp1.Rows.Count - 1
                If (codlote = dtgtmp1.Rows(i).Cells(0).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function
    Function Validar_ListaPersonas(dni As String) As Boolean
        Dim v As Boolean = False
        If (dtgpersonas.Rows.Count = 0) Then
            v = False
        Else
            For i = 0 To dtgpersonas.Rows.Count - 1
                If (dni = dtgpersonas.Rows(i).Cells(0).Value.ToString) Then
                    v = True
                End If
            Next
        End If
        Return v
    End Function
    Sub AbrirForm_Personas()
        Dim F As New v1_FrmBuscarUsuariosyPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length <> 0) Then
            AgregarPersona()
        End If
        VP_DniResponsable = ""
    End Sub

    Sub Agregar()
        Try
            If (Validar_Lista(cbxlotes.ActiveRow.Cells(0).Value.ToString)) Then
                msj_advert("Lote ya fue agregado a la Lista")
                Return
            End If
            Dim dr As DataRow = Dttmp2.NewRow
            With cbxlotes
                dr(0) = .ActiveRow.Cells(0).Value.ToString
                dr(1) = .ActiveRow.Cells(3).Value.ToString
                dr(2) = .ActiveRow.Cells(4).Value.ToString
                dr(3) = .ActiveRow.Cells(5).Value.ToString
            End With

            Dttmp2.Rows.Add(dr)
            Dttmp2.AcceptChanges()
            dtgtmp1.DataSource = Dttmp2
            dtf2.Enabled = False
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub

    Sub AgregarPersona()
        Try
            If (Validar_ListaPersonas(VP_DniResponsable)) Then
                msj_advert("Dni ya fue agregado a la Lista")
                Return
            End If
            Dim dr As DataRow = Dttmp3.NewRow
            dr(0) = VP_DniResponsable
            dr(1) = VP_Responsable

            Dttmp3.Rows.Add(dr)
            Dttmp3.AcceptChanges()
            dtgpersonas.DataSource = Dttmp3
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        AbrirForm_Personas()
    End Sub

    Private Sub btneliminar_persona_Click(sender As Object, e As EventArgs) Handles btneliminar_selecion.Click
        If (dtgtmp1.Rows.Count > 0) Then
            Dttmp2.Rows.RemoveAt(dtgtmp1.ActiveRow.Index)
            dtgtmp1.DataSource = Dttmp2
            dtf2.Enabled = IIf(Dttmp2.Rows.Count = 0, True, False)
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub btnEliminarLista_Click(sender As Object, e As EventArgs) Handles btnEliminarLista.Click
        If MsgBox("¿Esta Seguro de Eliminar toda la Lista ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Dttmp2.Clear()
            dtgtmp1.DataSource = Nothing
            'dtfecha.Enabled = True
            dtf2.Enabled = IIf(Dttmp2.Rows.Count = 0, True, False)
        End If
    End Sub

    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        Agregar()
    End Sub

    Private Sub dtgtmp1_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgtmp1.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Header.Caption = "Modulo"
                .Columns(1).Width = 100
                .Columns(2).Header.Caption = "Turno"
                .Columns(2).Width = 100
                .Columns(3).Header.Caption = "Lote"
                .Columns(3).Width = 100
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub dtgpersonas_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgpersonas.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Header.Caption = "Dni"
                .Columns(0).Width = 100
                .Columns(1).Header.Caption = "Datos"
                .Columns(1).Width = 270
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If (dtgpersonas.Rows.Count > 0) Then
            Dttmp3.Rows.RemoveAt(dtgpersonas.ActiveRow.Index)
            dtgpersonas.DataSource = Dttmp3
        Else
            msj_advert("Seleccione un Registro")
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If MsgBox("¿Esta Seguro de Eliminar toda la Lista ?", MsgBoxStyle.OkCancel, "Aviso") = MsgBoxResult.Ok Then
            Dttmp3.Clear()
            dtgpersonas.DataSource = Nothing
        End If
    End Sub
End Class