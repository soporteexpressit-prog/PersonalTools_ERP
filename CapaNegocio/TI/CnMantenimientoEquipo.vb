Imports CapaDatos
Imports CapaObjetos
Public Class CnMantenimientoEquipo
    Private cls_mant As New CdMantenimientoEquipo
    Public Function Cn_Mantenimiento(ByRef obj As CoMantenimientoEquipo) As String
        Return cls_mant.Cd_Mantenimiento("[pa_mant_mantenimiento_equipos]", obj)
    End Function
    Public Function Cn_Consultar(obj As CoMantenimientoEquipo) As DataTable
        Return cls_mant.Cd_Listar("[pa_cons_mantenimiento_equipo]", obj)
    End Function
End Class
