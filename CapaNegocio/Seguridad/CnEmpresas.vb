Imports CapaDatos
Imports CapaObjetos
Public Class CnEmpresas
    Private cls_em As New CdEmpresas
    Public Function Cn_Mantenimiento(ByRef obj As CoEmpresas) As String
        Return cls_em.Cd_Mantenimiento("pa_mant_empresa", obj)
    End Function
    Public Function Cn_MantenimientoV1(ByRef obj As CoEmpresas) As String
        Return cls_em.Cd_Mantenimiento("v1_pa_mant_empresa", obj)
    End Function
    Public Function Cn_Consultar(obj As CoEmpresas) As DataTable
        Return cls_em.Cd_Listar("pa_cons_empresas", obj)
    End Function
    Public Function Cn_ConsultarV1Empresas(obj As CoEmpresas) As DataTable
        Return cls_em.Cd_Listar("v1_pa_cons_empresas", obj)
    End Function
End Class
