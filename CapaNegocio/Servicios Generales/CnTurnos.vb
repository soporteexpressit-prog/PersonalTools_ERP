Imports CapaDatos
Imports CapaObjetos
Public Class CnTurnos
    Private cls_turno As New CdTurno
    Public Function Cn_Mantenimiento(ByRef obj As CoTurno) As String
        Return cls_turno.Cd_Mantenimiento("pa_mant_turno", obj)
    End Function
    Public Function Cn_MantenimientoAlcance3(ByRef obj As CoTurno) As String
        Return cls_turno.Cd_MantenimientoAlcance3("v1_pa_mant_alcance3", obj)
    End Function
    Public Function Cn_Mantenimiento_Campaña(ByRef obj As CoTurno) As String
        Return cls_turno.Cd_Mantenimiento_Campaña("pa_mant_capañas", obj)
    End Function
    Public Function Cn_Consultar(obj As CoTurno) As DataTable
        Return cls_turno.Cd_Listar("pa_cons_turno", obj)
    End Function
    Public Function Cn_ConsultarAlcance3(obj As CoTurno) As DataTable
        Return cls_turno.Cd_ListarAlcance3("v1_pa_cons_alcance3", obj)
    End Function
End Class
