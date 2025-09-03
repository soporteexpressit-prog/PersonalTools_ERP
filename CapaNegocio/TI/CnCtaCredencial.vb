Imports CapaDatos
Imports CapaObjetos
Public Class CnCtaCredencial
    Private cls As New CdCtaCredencial
    Public Function Cn_Mantenimiento(ByRef obj As CoCtaCredencial) As String
        Return cls.Cd_Mantenimiento("pa_mant_cuentas_ti", obj)
    End Function
    Public Function Cn_Mantenimiento_Detalle(ByRef obj As CoCtaCredencial) As String
        Return cls.Cd_MantenimientoDetalle("[pa_mant_detalle_credapp]", obj)
    End Function
    Public Function Cn_Consultar(obj As CoCtaCredencial) As DataSet
        Return cls.Cd_Listar("[pa_cons_ctacredencial]", obj)
    End Function
    Public Function Cn_ConsultarDetalle(obj As CoCtaCredencial) As DataTable
        Return cls.Cd_ListarDetalle("[pa_cons_ctacredencial_detalle]", obj)
    End Function
End Class
