
Imports System.Data
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos

Module VariablesGlobales
    'DESARROLLADO POR IRVIN RAMOS QUIROZ

    Sub Guardar_Seguimiento(formulario As String)
        Try
            'Llenamos el Objeto'
            Dim cn_usuarios As New CnUsuarios
            Dim obj As New CoUsuarios
            obj.Dni = FI_DniUsuario
            obj.Formulario = formulario
            Dim msj As String = ""
            msj = cn_usuarios.Cn_RegSeguimientoUser(obj)
        Catch ex As Exception

        End Try
    End Sub
    'VG Valores Globales'
    Public VG_Cultivo As String = "ARÁNDANO"



    Public VP_CodReferencia As String = ""
    Public VP_Referencia As String = ""
    Public VP_ReferenciaValor As Decimal = 0
    Public VP_ReferenciaUnidad As String = ""
    Public VP_Ppuerto_balanza As String = "COM3"


    Public v_correo_automat_usuario As String = "reportesoperaciones@ingleby.pe"
    Public v_correo_automat_clave As String = "Operrep22$"
    Public v_clasificacion As String = ""
    Public VersionSistema As String = "v.1.0"

    Public ds As New DataSet
    Public da As OleDbDataAdapter
    'Permitir conectarnos con nuestro archivo de excel'
    Public conn As OleDbConnection

    'Permitir conectarnos a nuestra base de datos sqlserver'
    Public cnn As SqlConnection
    Public sqlBC As SqlBulkCopy

    Public DtTmpPermisos As New DataTable("TmpPermisos")
    Public DtTmpGrupoPermiso As New DataTable("TmpGrupoPermisos")
    Public DtPersonalActivo As New DataTable("TmpPersonalActivo")

    Public F_FormatoDecimales As String = "###,###,##0.00"
    Public F_Redondeo_Decimal As Integer = 2
    Public FI_Usuario As String = ""
    Public FI_DniUsuario As String = ""
    Public FI_Empresa As String = ""
    Public FI_RucEmpresa As String = ""

    Public FI_Sede As String = ""
    Public Puedo_Abrir_Formulario As Integer = 0


    'Variables de Interaccion Formularios y Nuevo Registro'
    Public VP_NewRegist As Boolean = False
    Public VP_NewCod As Integer = 0
    Public VP_NewSecund As Integer = 0

    Public VP_Imprimir As Boolean = False
    Public VP_Consular As Boolean = False
    Public VP_IdTipobien As Integer = 0
    Public VP_Tipobien As String = ""
    Public VP_Idmodelo As Integer = 0
    Public VP_Modelo As String = ""
    Public VP_Idmarca As Integer = 0
    Public VP_Marca As String = ""


    'Seguridad
    Public VP_Idtipo_incidente As Integer = 0
    Public VP_tipo_incidente As String = ""
    Public VP_IdCategoria As Integer = 0
    Public VP_CategoriaSeguridad As String = ""
    Public VP_RucEmpresa As String = ""
    Public VP_Empresa As String = ""
    Public VP_IdLugar As Integer
    Public VP_LugarTrabajo As String = ""
    Public VP_IdActividad As String = ""
    Public VP_Actividad As String = ""
    Public VP_IdtipolaborRRHH As String = ""
    Public VP_Idtipolabor As Integer
    Public VP_TipoLabor As String = ""
    Public VP_Idvalvula As Integer
    Public VP_IdLote As Integer
    Public VP_valvula As String = ""
    Public VP_lote As String = ""
    Public VP_fundo As String = ""
    Public VP_modulo As String = ""
    Public VP_turno As String = ""
    Public VP_DniResponsable As String = ""
    Public VP_CorreoResponsable As String = ""
    Public VP_CodAreaUsuario As Integer = 0
    Public VP_Responsable As String = ""
    Public VP_ResponsableAbrevSubArea As String = ""
    Public VP_ResponsableAbrev As String = ""
    Public VP_CodNav As String = ""
    Public VP_CodItem As Integer = 0
    Public VP_ProductoNav As String = ""
    Public VP_CategoriaNav As String = ""
    Public VP_ProductoNavCostoSoles As String = ""
    Public VP_ProductoNavCostoDolares As String = ""
    Public VP_UnidadMedida As String = ""
    Public VP_CodUnidadMedida As String = ""
    Public VP_CodProdFertirriego As String = ""
    Public VP_ProductoFertirriego As String = ""

    Public VP_Placa As String = ""
    Public VP_CodNavLabor As String = ""
    Public VP_LaborNav As String = ""
    Public VP_ActividadNav As String = ""
    Public VP_CodMaestroExam As Integer = 0
    Public VP_Area As String = ""
    Public VP_TipoExamen As String = ""
    Public VP_ExamNumDias As Integer = 0

    Public VP_Concepto_Id As String = ""
    Public VP_Concepto As String = ""
    Public VP_Concepto_LineaAccion As String = ""
    Public VP_Concepto_AccionEstratejica As String = ""
    Public VP_Concepto_Indicadores As String = ""

    Public VP_CodAprobador As Integer = 0
    Public VP_Relacion1Aprobador As String = ""
    Public VP_Relacion2Aprobador As String = ""

    Public VP_CodSubArea As Integer = 0
    Public VP_Subarea As String = ""

    Public VP_Color_rojo As System.Drawing.Color = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))

    Public VP_Color_verde As System.Drawing.Color = System.Drawing.Color.FromArgb(CType(CType(22, Byte), Integer), CType(CType(160, Byte), Integer), CType(CType(133, Byte), Integer))

    Public VP_CodProd As Integer
    Public VP_CodProdPres As Integer
    Public VP_Producto As String
    Public VP_StockProducto As Decimal

    'Conceptos
    Public VP_TipoConceptoOS As String
    'Proyectos
    Public VP_TipoProyectosOS As String
    'Cuentas
    Public VP_TipoCta As String

    'Caja
    Public VP_CodCm As Integer
    Sub Formato_Combo_lila(nombre As Infragistics.Win.UltraWinGrid.UltraCombo)
        'Le damos el estilo o formato  de las celdas y columnas a nuestro ultracombo'

        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        With nombre.DisplayLayout
            .Override.RowAppearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(232, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(247, Byte), Integer))
            .Appearance.BackColor = Color.PaleTurquoise
            .Override.CardAreaAppearance.BackColor = Color.Transparent
            Appearance62.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
            Appearance62.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
            Appearance62.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance62.FontData.BoldAsString = "true"
            Appearance62.FontData.Name = "Calibri"
            Appearance62.FontData.SizeInPoints = 10.0!
            Appearance62.ForeColor = System.Drawing.Color.White
            Appearance62.BorderColor = System.Drawing.Color.Navy
            Appearance62.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
            .Override.HeaderAppearance = Appearance62
            Appearance63.BackColor = System.Drawing.Color.Navy
            Appearance63.ForeColor = Color.White
            Appearance63.FontData.Bold = Infragistics.Win.DefaultableBoolean.True
            .Override.ActiveRowAppearance = Appearance63
            .Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortSingle
            Appearance64.BackColor = System.Drawing.Color.White
            Appearance64.BackColor2 = System.Drawing.Color.White
            Appearance64.ForeColor = Color.White
            Appearance64.FontData.BoldAsString = "True"
            .Override.RowPreviewAppearance = Appearance64
            .Override.SelectedRowAppearance = Appearance64
            .RowConnectorColor = System.Drawing.Color.Red
            .RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
            nombre.Font = New System.Drawing.Font("Calibri", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            .Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        End With
    End Sub
    Sub Formato_Grid_lila(nombre As Infragistics.Win.UltraWinGrid.UltraGrid)
        'Le damos el estilo o formato  de las celdas y columnas a nuestra grilla'

        Dim Appearance62 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance63 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        Dim Appearance64 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance
        With nombre.DisplayLayout
            .Appearance.BackColor = Color.White
            .Override.CardAreaAppearance.BackColor = Color.Transparent
            Appearance62.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(167, Byte), Integer), CType(CType(191, Byte), Integer))
            Appearance62.BackColor2 = System.Drawing.Color.FromArgb(CType(CType(112, Byte), Integer), CType(CType(111, Byte), Integer), CType(CType(145, Byte), Integer))
            Appearance62.BackGradientStyle = Infragistics.Win.GradientStyle.Vertical
            Appearance62.FontData.BoldAsString = "true"
            Appearance62.FontData.Name = "Calibri"
            Appearance62.FontData.SizeInPoints = 11.0!
            Appearance62.ForeColor = System.Drawing.Color.White
            Appearance62.BorderColor = System.Drawing.Color.Navy
            Appearance62.ThemedElementAlpha = Infragistics.Win.Alpha.Transparent
            .Override.HeaderAppearance = Appearance62
            Appearance63.BackColor = System.Drawing.Color.Moccasin
            Appearance63.ForeColor = Color.Navy
            Appearance63.FontData.Bold = Infragistics.Win.DefaultableBoolean.True
            .Override.ActiveRowAppearance = Appearance63
            .Override.HeaderClickAction = Infragistics.Win.UltraWinGrid.HeaderClickAction.SortSingle
            Appearance64.BackColor = System.Drawing.Color.White
            Appearance64.BackColor2 = System.Drawing.Color.White
            Appearance64.ForeColor = Color.White
            Appearance64.FontData.BoldAsString = "True"
            .Override.RowPreviewAppearance = Appearance64
            .Override.SelectedRowAppearance = Appearance64
            .RowConnectorColor = System.Drawing.Color.Red
            .RowConnectorStyle = Infragistics.Win.UltraWinGrid.RowConnectorStyle.Dashed
            nombre.Font = New System.Drawing.Font("Calibri", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            .Override.SelectTypeRow = Infragistics.Win.UltraWinGrid.SelectType.[Single]
        End With
    End Sub

    Public Sub msj_error(msj As [String])
        'Configuramos un estilo de mensaje de error estandar'
        Try
            MessageBox.Show(msj.ToUpper, "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
        End Try
    End Sub
    Public Sub msj_advert(msj As [String])
        'Configuramos un estilo de mensaje de advertencia estandar'
        Try
            MessageBox.Show(msj.ToUpper, "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
        End Try
    End Sub
    Public Sub msj_ok(msj As [String])
        'Configuramos un estilo de mensaje de ok estandar'
        Try
            MessageBox.Show(msj.ToUpper, "AVISO", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Finally
        End Try
    End Sub

End Module
