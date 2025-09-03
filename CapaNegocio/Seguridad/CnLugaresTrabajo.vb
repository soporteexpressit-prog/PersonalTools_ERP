Imports CapaDatos
Imports CapaObjetos
Public Class CnLugaresTrabajo
    Private cls_at As New CdLugaresTrabajo
    Public Function Cn_Mantenimiento(ByRef obj As CoLugaresTrabajo) As String
        Return cls_at.Cd_Mantenimiento("pa_mant_lugares_trabajo", obj)
    End Function
    Public Function Cn_Consultar(obj As CoLugaresTrabajo) As DataTable
        Return cls_at.Cd_Listar("pa_cons_lugares_trabajo", obj)
    End Function

End Class
