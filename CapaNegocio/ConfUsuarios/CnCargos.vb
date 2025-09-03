Imports CapaDatos
Imports CapaObjetos
Public Class CnCargos
    Private cls_cargos As New CdCargos
    Public Function Cn_Mantenimiento(ByRef obj As CoCargos) As String
        Return cls_cargos.Cd_Mantenimiento("pa_mant_cargos", obj)
    End Function
    Public Function Cn_MantenimientoBancos(ByRef obj As CoCargos) As String
        Return cls_cargos.Cd_MantenimientoBancos("[v1_pa_mant_bancos]", obj)
    End Function
    Public Function Cn_Consultar(obj As CoCargos) As DataTable
        Return cls_cargos.Cd_Listar("pa_cons_cargos", obj)
    End Function
    Public Function Cn_ConsultarBancos(obj As CoCargos) As DataTable
        Return cls_cargos.Cd_Listar("[v1_pa_cons_bancos]", obj)
    End Function
End Class
