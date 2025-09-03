Imports CapaDatos
Imports CapaObjetos
Public Class CnCapacitacion
    Private cls_data As New CdCapacitacion
    Public Function Cn_Cons_Mano_de_Obra() As DataSet
        Return cls_data.Cd_Cons_tablas_maestras()
    End Function
    Public Function Cn_Cons_Capacitadores() As DataTable
        Return cls_data.Cd_Cons_capacitadores("[pa_cons_capacitadores]")
    End Function
    Public Function Cn_Registrar(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_Registrar("[pa_reg_capacitacion]", obj)
    End Function
    Public Function Cn_v1_RegistrarQueja(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegistrarQueja("[v1_pa_reg_queja]", obj)
    End Function
    Public Function Cn_v1_RegistrarEjecPpto(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegistrarEjecucionPpto("[v1_pa_reg_ejecucion_ppto]", obj)
    End Function
    Public Function Cn_v1_EliminarDatosQueja(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_EliminarDatosQueja("[v1_pa_eliminar_testigos_queja]", obj)
    End Function
    Public Function Cn_v1_EliminarDatosMovCta(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_EliminarDatosMovCta("[v1_pa_eliminar_archivos_movimiento_cta]", obj)
    End Function
    Public Function Cn_v1_EliminarUsuariosDescargaDocumentos(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_EliminarUsuariosDescarga("[v1_pa_eliminar_usuarios_documentos]", obj)
    End Function
    Public Function Cn_v1_EliminarDatosEjecucionPpto(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_EliminarDatosEjecucionPpto("[v1_pa_eliminar_datos_ejecucion_ppto]", obj)
    End Function
    Public Function Cn_v1_RegTestigoQueja(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegTestigoQueja("[v1_pa_reg_testigos_queja]", obj)
    End Function
    Public Function Cn_v1_RegUsuarioDescarga(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegUserDescargaDocumental("[v1_pa_reg_user_descarga_documento]", obj)
    End Function
    Public Function Cn_v1_RegOtrosIndividuosQueja(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegTestigoQueja("[v1_pa_reg_otros_individuos_queja]", obj)
    End Function
    Public Function Cn_v1_RegEvidenciaQueja(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegEvidenciaQueja("[v1_pa_reg_evidencias_queja]", obj)
    End Function
    Public Function Cn_v1_RegArchivosEjecucionPpto(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegArchivosEjecucionPpto("[v1_pa_reg_archivos_ejecucion_ppto]", obj)
    End Function
    Public Function Cn_v1_RegArchivosQueja(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegArchivosQueja("[v1_pa_reg_archivos_queja]", obj)
    End Function
    Public Function Cn_v1_RegArchivosMovCta(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_v1_RegArchivosMovCta("[v1_pa_reg_archivos_mov_cta]", obj)
    End Function
    Public Function Cn_ConsultarCapacitacion(obj As Co_Capacitacion) As DataTable
        Return cls_data.Cd_Listar_Capacitaciones("[pa_cons_capacitaciones]", obj)
    End Function
    Public Function Cn_v1_ConsultarQuejas(obj As Co_Capacitacion) As DataSet
        Return cls_data.Cd_v1_Listar_Quejas("[pa_v1_cons_quejas]", obj)
    End Function
    Public Function Cn_v1_ConsultarEjecucionPpto(obj As Co_Capacitacion) As DataSet
        Return cls_data.Cd_v1_Listar_Quejas("[pa_v1_cons_ejecucion_ppto]", obj)
    End Function
    Public Function Cn_EliminarCapacitaciones(ByRef obj As Co_Capacitacion) As String
        Return cls_data.Cd_EliminarCapaciaciones("[pa_eliminar_capacitaciones]", obj)
    End Function
End Class
