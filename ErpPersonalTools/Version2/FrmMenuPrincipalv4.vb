Imports System.Data
Imports System.Drawing
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports DevComponents.DotNetBar
Imports DevComponents.DotNetBar.Controls

Public Class FrmMenuPrincipalv4
    Dim MensajeBG As String = ""
    Dim ConError As Integer = 0
    Dim tipocierre As Boolean = False
    Dim Salir As Boolean = False
    Dim ctlMDI As MdiClient


    <DllImport("User32", CharSet:=CharSet.Auto, ExactSpelling:=True)>
    Public Shared Function SetParent(hWndChild As IntPtr, hWndParent As IntPtr) As IntPtr
    End Function
    Function buscar_presente(FPROC As Form) As Boolean
        'Validamos si el formulario indicado se encuentra abierto
        Dim bole As Boolean = False
        For i As Integer = 0 To Application.OpenForms.Count - 1
            If Application.OpenForms.Item(i).Name = FPROC.Name AndAlso Application.OpenForms.Item(i).Text = FPROC.Text Then
                Application.OpenForms.Item(i).Focus()
                bole = True
            End If
        Next
        Return bole
    End Function

    Private _RunningAlertId As Long = 0
    Sub CargarPermisosLogin()
        'Obtenemos todos los permisos del ususario
        Try
            Dim obj As New CoUsuarios
            Dim cn_user As New CnUsuarios

            If (FI_DniUsuario.Length = 0) Then
                obj.Dni = System.Security.Principal.WindowsIdentity.GetCurrent().Name
            Else
                obj.Dni = FI_DniUsuario
            End If
            DtTmpPermisos = cn_user.Cn_Consultar_Permisos_x_Usuario_Login(obj).Copy
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub Click_Alerta2(alertId As Long)
        ' MessageBox.Show(alertId.ToString)

        Dim documento_iden As New v1_FrmControlDocumentos
        Dim bole As Boolean = False
        bole = buscar_presente(documento_iden)
        If bole = False Then
            Dim documento_identidad As v1_FrmControlDocumentos = documento_iden
            documento_identidad.MdiParent = Me
            'documento_identidad.WindowState = FormWindowState.Maximized
            documento_identidad.Show()
            documento_identidad = Nothing
        End If

    End Sub
    Private Sub FrmMenuPrincipalv4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblempresa.Text = FI_Empresa
        lblusuario.Text = FI_Usuario
        lblversion.Text = VersionSistema

        RibbonControl1.TitleText = "<h1>PERSONALTools</h1>"
        RibbonControl1.Text = "PERSONALTools"

        'RibbonControl1.TitleText = "<h1></h1>"
        'RibbonControl1.Text = ""

        ' Configuración inicial del formulario
        IsMdiContainer = True

        ' Carga de permisos y menú
        Try
            CargarPermisosLogin()
            Cargar_Menu()
        Catch ex As Exception
            basicas.controlException(Name, ex)
            MsgBox(ex.Message)
            Return
        End Try

        ' Configuración adicional del formulario
        For Each ctl As Control In Me.Controls
            If TypeOf ctl Is MdiClient Then
                'ctl.BackColor = Color.White

            End If
        Next
        ConsultarPendientesAprobacion()
    End Sub

    Sub ConsultarPendientesAprobacion()
        Try
            Dim cn As New CnAreas
            Dim co As New CoAreas
            co.Dni = FI_DniUsuario
            Dim msj As String = cn.Cn_v1_ConsultarAprobacionPendiente(co)
            If msj <> "OK" Then
                Dim colores As eDesktopAlertColor = eDesktopAlertColor.Red
                Dim position As eAlertPosition = eAlertPosition.BottomRight
                DesktopAlert.Show("Existen Aprobaciones Pendientes de Documentos", "", eSymbolSet.Awesome, Color.Empty, colores, position, 6, _RunningAlertId, AddressOf Click_Alerta2)
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub f_principal_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyData
            Case Keys.F7
                Puedo_Abrir_Formulario = 0
        End Select
    End Sub

    Dim msm As String = ""
    Private Function dynamicallyLoadedObject(objectname As String) As Form
        'Creamos virtualmente la estructura de nuestro Formulario'
        Dim returnobject As New Object
        Dim asm As Assembly = Nothing
        Try
            asm = Assembly.GetExecutingAssembly()
            For Each item As Type In asm.GetTypes
                If item.Name.Trim.Equals(objectname) Then
                    objectname = item.Namespace & "." & objectname
                    Exit For
                End If
            Next
            returnobject = DirectCast(asm.CreateInstance(objectname), Object)

        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
        Return returnobject
    End Function
    Sub AbrirFormulario(nombre As String)
        'Indicamos que nombre tiene el formulario que queremos abri
        Try
            Dim oformulario As New Form()
            oformulario = dynamicallyLoadedObject(nombre)
            Dim bole As Boolean = False
            bole = buscar_presente(oformulario)
            If bole = False Then
                Dim oformulario2 As New Form()
                oformulario2 = dynamicallyLoadedObject(nombre)
                oformulario2 = oformulario
                oformulario2.MdiParent = Me
                oformulario2.WindowState = FormWindowState.Maximized
                oformulario2.Show()
                oformulario2 = Nothing
            End If
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Sub Cargar_Menu()
        'Cargamos de forma automatica los modulos segun los permisos asignados'
        Try


            RibbonBar1.Items.Clear()
            Dim vista1 As DataView
            Dim vista3 As DataView
            ' Crear un DataView con los Nodos que dependen del Nodo padre pasado como parámetro.
            vista1 = New DataView(DtTmpPermisos)
            vista1.Sort = "orden ASC"
            vista3 = New DataView(DtTmpPermisos)
            vista1.RowFilter = ("grupo=0")
            'vista3.RowFilter = String.Format("nombre like '%{0}%'", txtbusqueda.Text)
            For Each row As DataRow In vista1.ToTable.Rows
                Dim buttonItem As New DevComponents.DotNetBar.ButtonItem()

                buttonItem.Cursor = System.Windows.Forms.Cursors.Hand
                Select Case CStr(row("nombre"))
                    Case "TECNOLOGÍA DE LA INFORMACIÓN"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.tecnologia32
                    Case "SUSTENTABILIDAD"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.Sustentabilidad
                    Case "SEGURIDAD"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.oficial_de_policia
                    Case "CONFIGURACIÓN SOFTWARE"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.configuracion
                    Case "RECURSOS HUMANOS"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.recursohumano32
                    Case "ALMACEN"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.almacen
                    Case "MAQUINARIA"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.tractor
                    Case "LOGÍSTICA"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.logistica
                    Case "PRESUPUESTOS"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.presupuesto32
                    Case "PACKING"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.icono_packing
                    Case "PRODUCCIÓN"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.produccion32
                    Case "R. SOCIAL"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.responsabilidad32
                    Case "DATOS GENERALES"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.datos_generales
                    Case "MOVIMIENTO DE CUENTAS"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.ico_facturacion
                    Case "CAJA"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.ico_caja_v2
                    Case "CULTIVO ARÁNDANO"
                        buttonItem.Image = Global.PersonalTools.My.Resources.Resources.ico_arandano_v2
                End Select

                buttonItem.ImagePaddingHorizontal = 30
                buttonItem.ImagePosition = DevComponents.DotNetBar.eImagePosition.Top
                buttonItem.Name = CStr(row("nombre"))
                buttonItem.Text = CStr(row("nombre"))
                'buttonItem.SubItemsExpandWidth = 14

                'buttonItem.Tag = CStr(row("nombre_formulario")) ' Puedes usar el Tag para almacenar información adicional si es necesario

                ' Agregar subítems a cada ButtonItem
                Dim vista2 As New DataView
                Dim tbtmp As New DataTable
                tbtmp = vista3.ToTable
                tbtmp.TableName = "tmptb"
                vista2.Table = tbtmp
                vista2.RowFilter = DtTmpPermisos.Columns("idprincipal").ColumnName & " = " & CStr(row("id"))

                For Each dataRowCurrent2 As DataRowView In vista2
                    Dim subItem As New DevComponents.DotNetBar.ButtonItem()
                    subItem.Text = dataRowCurrent2("nombre").ToString()
                    subItem.Tag = dataRowCurrent2("nombre_formulario").ToString()
                    buttonItem.SubItems.Add(subItem)
                    AddHandler subItem.Click, AddressOf ButtonItem_Click ' Manejador de clic para el botón
                Next
                RibbonBar1.Items.AddRange(New DevComponents.DotNetBar.BaseItem() {buttonItem})
            Next
            RibbonBar1.Dock = DockStyle.Fill

            RibbonControl1.ResumeLayout(False)
            RibbonControl1.PerformLayout()
            RibbonPanel1.ResumeLayout(False)
            RibbonTabItem1.Select()
        Catch ex As Exception
            basicas.controlException(Name, ex)
        End Try
    End Sub
    Private Sub ButtonItem_Click(sender As Object, e As EventArgs)
        Dim button As ButtonItem = DirectCast(sender, ButtonItem)

        ' Aquí puedes acceder a la información almacenada en el Tag del botón si es necesario.
        Dim formulario As String = CStr(button.Tag)

        Try

            If (formulario <> "0") Then
                Guardar_Seguimiento(formulario)

                v_clasificacion = button.Name
                Select Case formulario
                    Case "v1_FrmConceptosOrdenesServicio"
                        VP_TipoConceptoOS = "TODOS"
                    Case "v1_FrmProyectosOrdenesServicios"
                        VP_TipoProyectosOS = "TODOS"
                    Case "v1_FrmCuentasxPagar"
                        VP_TipoCta = "POR PAGAR"
                    Case "v1_FrmCuentasxCobrar"
                        VP_TipoCta = "POR COBRAR"
                    Case "v1_FrmConsOrdenesServicio"
                        VP_TipoCta = "TODOS"
                End Select
                AbrirFormulario(formulario)
                'UltraStatusBar1.Panels.Item("lblmoduloactual").Text = e.Node.Text + "    "

            End If
        Catch ex As Exception
            'basicas.controlException(Name, ex)
        End Try

        ' Luego, puedes realizar la acción correspondiente según el botón clicado y la información almacenada en el Tag.
    End Sub

    Private Sub ButtonItem14_Click(sender As Object, e As EventArgs)
        'Detectamos todos los formularios abiertos y los cerramos
        Me.IsMdiContainer = False
        Me.IsMdiContainer = True
        Dim ctl As Control
        Dim x As Integer = 0
        Dim y As Integer = 0
        Dim x1 As Integer = 0
        Dim y1 As Integer = 0
        For Each ctl In Me.Controls
            Try
                If ctl.Name = "" Then
                    ctlMDI = CType(ctl, MdiClient)
                    ctlMDI.BackColor = Color.White

                    x = ctlMDI.Location.X
                    y = ctlMDI.Location.Y
                    x1 = ctl.Width
                    y1 = ctl.Height

                End If
            Catch ex As InvalidCastException
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1)
            End Try
        Next
        'UltraStatusBar1.Panels.Item("lblmoduloactual").Text = "NINGÚNO"
    End Sub
End Class