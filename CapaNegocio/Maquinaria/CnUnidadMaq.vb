Imports CapaDatos
Imports CapaObjetos
Public Class CnUnidadMaq
    Private cls_item As New CdUnidadMaq
    Public Function Cn_Mantenimiento(ByRef obj As CoUnidad) As String
        Return cls_item.Cd_Mantenimiento("pa_mant_unidades_maq", obj)
    End Function
    Public Function Cn_Consultar_x_codigo(obj As CoUnidad) As DataTable
        Return cls_item.Cd_Listar_x_codigo("pa_cons_unidad_x_codigo", obj)
    End Function
    Public Function Cn_ObtenerUltimoCodigoItem(obj As CoUnidad) As String
        Return cls_item.Cd_ObtenerUltimoCodigoItem("pa_obtener_ultmcodigo_unidad", obj)
    End Function
    Public Function Cn_Consultar(obj As CoUnidad) As DataTable
        Return cls_item.Cd_Listar("pa_cons_unidades_maquinaria", obj)
    End Function
    Public Function Cn_ConsultaTrazabilidad(obj As CoUnidad) As DataSet
        Return cls_item.Cd_ListarTrazabilidad("pa_cons_unidades_gps", obj)
    End Function
    Public Function Cn_ConsultaTrazabilidadAgente(obj As CoUnidad) As DataSet
        Return cls_item.Cd_ListarTrazabilidad("pa_cons_recorrido_agentes", obj)
    End Function
    Public Function Cn_ConsultaLotesGelozalizados() As DataSet
        Return cls_item.Cd_ListarLotesGeolocalizados("pa_cons_lotes_gelocalizados")
    End Function
End Class
