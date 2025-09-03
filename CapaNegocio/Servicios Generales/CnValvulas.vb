Imports CapaDatos
Imports CapaObjetos
Public Class CnValvulas
    Private cls_valvulas As New CdValvulas
    Public Function Cn_Mantenimiento(ByRef obj As CoValulas) As String
        Return cls_valvulas.Cd_Mantenimiento("pa_mant_valvulas", obj)
    End Function
    Public Function Cn_Consultar(obj As CoValulas) As DataTable
        Return cls_valvulas.Cd_ListarValvulas("pa_cons_valvula", obj)
    End Function

    Public Function Cn_ConsultarPlataforma(codigo As Integer) As DataTable
        Return cls_valvulas.Cd_ConsultaPlataforma("pa_cons_plataforma", codigo)
    End Function
    Public Function Cn_ConsultarCultivos() As DataTable
        Return cls_valvulas.Cd_ConsultarCultivos("pa_cons_cultivos")
    End Function
    Public Function Cn_ConsultarCampañas() As DataTable
        Return cls_valvulas.Cd_ListarDatatable("pa_cons_campañas_plataforma")
    End Function
    Public Function Cn_ConsultarPozos() As DataTable
        Return cls_valvulas.Cd_ListarDatatable("pa_cons_pozos")
    End Function
    Public Function Cn_ConsultarAño_semana() As DataSet
        Return cls_valvulas.Cd_ListarDataset("pa_cons_año_semanas")
    End Function
    Public Function Cn_ConsultarEncuesta(año As Integer, semana As Integer, ubicacion As String) As DataTable
        Return cls_valvulas.Cd_ConsultarEncuesta("pa_cons_encuesta", año, semana, ubicacion)
    End Function
    Public Function Cn_ConsultarRegistrosPozos(año As Integer, semana As Integer) As DataTable
        Return cls_valvulas.Cd_ConsultarRegPozos("pa_cons_regpozos", año, semana)
    End Function
    Public Function Cn_NuevaCampañaPlataforma(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_MantenimientoCampañaPlataforma("pa_mant_campaña_plataforma", obj)
    End Function
    Public Function Cn_MantenimientoPlataforma(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_MantenimientoPlataforma("pa_mant_actualizar_plataforma", obj)
    End Function
    Public Function Cn_MantenimientoConsumoSumnistro(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_MantenimientoConsumo("pa_mant_consumo_energia", obj)
    End Function
    Public Function Cn_ValidarItemPpto(codnav As String, codigo As Integer) As Integer
        Return cls_valvulas.Cd_ValidarItemPpto("[pa_v1_validar_items_ppto]", codnav, codigo)
    End Function
    Public Function Cn_ControlMantProyeccionPpto(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_RegProyeccionKilosPpto("[pa_mant_proyeccion_ppto]", obj)
    End Function
    Public Function Cn_v1_ControlMantUsuariosAprobador(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_v1RegUsuariosAprobador("[pa_v1_mant_usuarios_aprobaciones]", obj)
    End Function
    Public Function Cn_ControlEncuestas(ByRef obj As CoControlLabores, ubicacion As String) As String
        Return cls_valvulas.Cd_ControlEncuestas("pa_mant_programacion_encuesta", obj, ubicacion)
    End Function
    Public Function Cn_ControlRegPozos(ByRef obj As CoRegPozos) As String
        Return cls_valvulas.Cd_ControlRegPozos("pa_mant_regpozos", obj)
    End Function
    Public Function Cn_ActualizarEncuesta(codigo As Integer, encuesta As Integer, comite As Integer, buzon As Integer, problema As String, solucion As String, fecha As Date, responsable As String, cant_personas As Integer) As String
        Return cls_valvulas.Cd_ActualizarEncuesta("pa_actualizar_encuesta", codigo, encuesta, comite, buzon, problema, solucion, fecha, responsable, cant_personas)
    End Function
    Public Function Cn_ValidacionEncuesta(ByRef obj As CoControlLabores, ubicacion As String) As String
        Return cls_valvulas.Cd_ValidacionEncuesta("pa_mant_validacion_encuesta", obj, ubicacion)
    End Function
    Public Function Cn_EliminarEncuesta(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_EliminarEncuesta("pa_mant_eliminar_encuesta", obj)
    End Function
    Public Function Cn_AnularControlLabor(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_AnularControlLabor("pa_anular_control_labores", obj)
    End Function
    Public Function Cn_ValidarItemProyecionKilos(codvariedad As Integer, codigo As Integer) As Integer
        Return cls_valvulas.Cd_ValidarItemProyeccionKilos("[v1_pa_validar_items_proyeccion_kilos]", codigo, codvariedad)
    End Function
    Public Function Cn_ControlMantProyeccionKilosPpto(ByRef obj As CoControlLabores) As String
        Return cls_valvulas.Cd_RegProyeccionKilosPpto("[v1_pa_mant_proyeccion_kilosxcultivo]", obj)
    End Function
End Class
