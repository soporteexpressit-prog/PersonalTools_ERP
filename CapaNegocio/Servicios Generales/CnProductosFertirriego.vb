Imports CapaDatos
Imports CapaObjetos
Public Class CnProductosFertirriego
    Private cls As New CdProductosFertirriego

    Public Function Cn_Consultar(obj As CoProductosFertirriego) As DataTable
        Return cls.Cd_Listar("pa_cons_productos_dream", obj)
    End Function
End Class
