Imports System.Data
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win.UltraWinGrid

Public Class FrmNuevoCtaCredencial
    Public _codcr As Integer = 0
    Public _dni_rp, _datos, _user1, _clave1, _email, _clave2, _grupo As String
    Public _fecha As Date = Nothing
    Public _edit As Boolean = False
    Public Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Dispose()
    End Sub
    Sub mostrar_clave()
        txtclave_dominio.UseSystemPasswordChar = IIf(ckmostrar2.Checked, False, True)
    End Sub
    Sub mostrar_clav2()
        txtclave_email.UseSystemPasswordChar = IIf(ckmostrar.Checked, False, True)
    End Sub
    Private Sub ckmostrar_CheckedChanged(sender As Object, e As EventArgs) Handles ckmostrar.CheckedChanged
        mostrar_clav2()
    End Sub

    Private Sub ckmostrar2_CheckedChanged(sender As Object, e As EventArgs) Handles ckmostrar2.CheckedChanged
        mostrar_clave()
    End Sub

    Private Sub FrmNuevoCtaCredencial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ListarGrupos()
            dtfecha_apertura.Value = Now.Date
            If (_edit = True) Then
                ckmostrar.Visible = False
                ckmostrar2.Visible = False
                txtresponsable.Text = _datos
                txtuser_dominio.Text = _user1
                'txtclave_dominio.Text = _clave1
                dtfecha_apertura.Value = _fecha
                txtemail.Text = _email
                If Strings.Right(_email, 3) = ".pe" Then
                    txtemail.Text = Strings.Left(_email, _email.Length - 11)
                ElseIf Strings.Right(_email, 4) = ".com" Then
                    txtemail.Text = Strings.Left(_email, _email.Length - 17)
                Else
                    txtemail.Text = _email
                End If
                'txtclave_email.Text = _clave2

                cbxgrupo.Text = _grupo
            End If
            cbxopcion.SelectedIndex = 0
            mostrar_clave()
            mostrar_clav2()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try

    End Sub

    Sub ListarGrupos()
        'Listamos todas las categorias'
        Dim obj As New CoCategorias
        Dim cn As New CnCategorias
        obj.Descripcion = ""
        Dim tb As New DataTable
        tb = cn.Cn_ConsultarGrupoCredc(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione un Grupo"
        With cbxgrupo
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub
    Private Sub btnguardar_Click(sender As Object, e As EventArgs) Handles btnguardar.Click

        If (txtresponsable.Text.Length = 0) Then
            msj_advert("Ingrese el Usuario")
            txtresponsable.Focus()
        Else
            Guardar()
        End If

    End Sub
    Sub Guardar()
        Try
            Dim MensajeBgWk As String = ""
            Dim obj As New CoCtaCredencial
            Dim cn_item As New CnCtaCredencial
            obj.Operacion = IIf(_edit = True, 1, 0)
            obj.Codcre = _codcr
            obj.Dni = _dni_rp
            obj.Codgc = cbxgrupo.Value
            obj.User_dominio = txtuser_dominio.Text
            obj.Clave_dominio = "x"
            obj.User_email = txtemail.Text & cbxopcion.Text
            obj.Clave_email = "x"
            obj.Fechaapertura = dtfecha_apertura.Value.ToShortDateString
            obj.Fechabaja = Now.Date
            obj.Iduser = FI_DniUsuario
            obj.Nombre = txtresponsable.Text
            MensajeBgWk = cn_item.Cn_Mantenimiento(obj)

            If (obj.Coderror = 1) Then
                msj_advert(MensajeBgWk)
            Else
                msj_ok(MensajeBgWk)
                Dispose()
                VP_Consular = True
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub


    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        Dim F As New v1_FrmBusquedaPersonas
        F.ShowDialog()
        If (VP_DniResponsable.Length = 0) Then
            msj_advert("No ha Seleccionado Ningún Registro")
        Else
            'If (_dni_rpa = VP_DniResponsable) Then
            '    msj_advert("Seleccione otro Responsable")
            '    txtresponsable.Text = ""
            '    _dni_rp = ""
            'Else
            txtresponsable.Text = VP_Responsable
            txtuser_dominio.Text = "INGLEBY\" & VP_Responsable
            _dni_rp = VP_DniResponsable
            'End If
        End If
        VP_DniResponsable = ""
    End Sub

    Private Sub cbxgrupo_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles cbxgrupo.InitializeLayout
        Try
            With e.Layout.Bands(0)
                .Columns(0).Hidden = True
                .Columns(1).Width = 250
            End With
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
End Class