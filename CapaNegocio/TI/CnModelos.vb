Imports CapaDatos
Imports CapaObjetos
Public Class CnModelos
    Private cls_modelo As New CdModelo
    Public Function Cn_Mantenimiento(ByRef obj As CoModelo) As String
        Return cls_modelo.Cd_Mantenimiento("pa_mant_modelo", obj)
    End Function
    Public Function Cn_v1_pa_asignar_sucursal_empresa(ByRef obj As CoModelo) As String
        Return cls_modelo.Cd_v1_pa_asignar_sucursal_empresa("v1_pa_asignar_sucursal_empresa", obj)
    End Function
    Public Function Cn_MantenimientoMaestroExamenes(ByRef obj As CoModelo) As String
        Return cls_modelo.Cd_MantenimientoMaestroExamenesMedicos("pa_mant_examen_medico", obj)
    End Function

    Public Function Cn_ActualizacioCosechadorReportados(ByRef obj As CoModelo) As String
        Return cls_modelo.Cd_ActualizarCosechadorReportados("v1_pa_actualizar_cosechador_reportados", obj)
    End Function

    Public Function Cn_ActualizacioncantidadGuia(ByRef obj As CoModelo) As String
        Return cls_modelo.Cd_ActualizarGuiaCantidades("v1_pa_actualizar_cantidad_guia", obj)
    End Function
    Public Function Cn_Consultar(obj As CoModelo) As DataTable
        Return cls_modelo.Cd_Listar("pa_cons_modelo", obj)
    End Function
    Public Function Cn_v1Consultar_AsignacionEmpresas(obj As CoModelo) As DataTable
        Return cls_modelo.Cd_ConsultarAsignacionEmpresas("v1_pa_cons_asignacion_empresas", obj)
    End Function
    Public Function Cn_ConsultarMaestroExamenMedicos() As DataTable
        Return cls_modelo.Cd_ListarDataTable("pa_cons_maestro_exam_medicos")
    End Function

    Public Function Cn_ConsultarCosechadoresReportados() As DataTable
        Return cls_modelo.Cd_ListarDataTable("v1_pa_cons_reporte_cosechadores_reportados")
    End Function
End Class
