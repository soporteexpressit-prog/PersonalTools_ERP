Imports CapaDatos
Imports CapaObjetos
Public Class CnInventario
    Private cls_data As New CdInventario
    Public Function Cn_Registrar(ByRef obj As Co_Inventario) As String
        Return cls_data.Cd_Registrar("[pa_reg_inventario_rrhh]", obj)
    End Function
    Public Function Cn_RegistrarPuntosGeograficos(codigo As Integer, lat As String, longi As String, lista_item As String) As String
        Return cls_data.Cd_RegistrarPuntosGeograficos("[pa_reg_geolocalizacion]", codigo, lat, longi, lista_item)
    End Function
    Public Function Cn_Consultar() As DataSet
        Return cls_data.Cd_ListarDataSet("[pa_cons_grupos_inventario_rrh]")
    End Function
    Public Function Cn_v1_ConsultarGrupoAprobador() As DataSet
        Return cls_data.Cd_ListarDataSet("[v1_pa_cons_grupo_aprobador]")
    End Function
    Public Function Cn_Consultar_Kardex() As DataSet
        Return cls_data.Cd_ListarDataSet("[pa_cons_kardex]")
    End Function
    Public Function Cn_Consultar_x_Codigo(codigo As Integer) As DataSet
        Return cls_data.Cd_Listar_x_codigo("[pa_cons_grupos_inventario_rrh_x_codigo]", codigo)
    End Function
    Public Function Cn_Consultar_x_Codigo_PuntosGeograficos(codigo As Integer) As DataSet
        Return cls_data.Cd_Listar_x_codigo("[pa_cons_detalle_puntos_geograficos]", codigo)
    End Function
    Public Function Cn_GuardarAjuste(tipo As String, codprod As String, ubicacion As String, dniuser As String, comentario As String, dnis As String, items As String, f1 As Date, f2 As Date, codmotivo As Integer) As String
        Return cls_data.Cd_Guardar_Ajuste("[pa_regularizar_kardex]", tipo, codprod, ubicacion, dniuser, comentario, dnis, items, f1, f2, codmotivo)
    End Function
    Public Function Cn_ConsultarKardex_x_producto(codprod As Integer) As DataTable
        Return cls_data.Cd_Listar_Control_Kardex("[pa_cons_kardex_x_producto]", codprod)
    End Function
    Public Function Cn_ConsultarMotivos() As DataTable
        Return cls_data.Cd_Listar_Motivos("[pa_cons_motivos_inventario]")
    End Function
End Class
