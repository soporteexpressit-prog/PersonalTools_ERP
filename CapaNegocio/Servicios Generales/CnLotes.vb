Imports CapaDatos
Imports CapaObjetos
Public Class CnLotes
    Private cls_lote As New CdLote
    Public Function Cn_Mantenimiento(ByRef obj As CoLotes) As String
        Return cls_lote.Cd_Mantenimiento("pa_mant_lotes", obj)
    End Function

    Public Function Cn_Consultar(obj As CoLotes) As DataTable
        Return cls_lote.Cd_Listar("pa_cons_lote", obj)
    End Function

    Public Function Cn_Consultar_Lote_y_Valvula(obj As CoLotes) As DataTable
        Return cls_lote.Cd_Listar("pa_cons_lote_y_valvula", obj)
    End Function
End Class
