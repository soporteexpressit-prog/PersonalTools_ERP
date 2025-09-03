Imports CapaDatos
Imports CapaObjetos
Public Class CnDescuentos
    Private cls_data As New CdDescuentos


    Public Function Cn_MantenimientoPersonalAutorizadoDescuento(ByRef obj As Co_Descuentos) As String
        Return cls_data.Cd_MantenimientoPersonalAutorizadoDescuento("[pa_mant_personalautorizado_descuentos]", obj)
    End Function
    Public Function Cn_MantenimientoPersonalAutorizado_GruposInventario(ByRef obj As Co_Descuentos) As String
        Return cls_data.Cd_MantenimientoPersonalAutorizadoGruposInventario("[pa_mant_personalautorizado_grupos_inventario]", obj)
    End Function

    Public Function Cn_ConsultarPersonalAutorizadoDescuento(obj As Co_Descuentos) As DataTable
        Return cls_data.Cd_ListarUsuariosAutorizadosDescuentos("[pa_cons_personalautorizado_descuento]", obj)
    End Function
    Public Function Cn_ConsultarPersonal_GruposInventario(codigo As Integer) As DataTable
        Return cls_data.Cd_ListarUsuarios_GruposInventario("[pa_cons_personalautorizado_grupos_inventario]", codigo)
    End Function

    Public Function Cn_ConsultarLotes(cultivo As String) As DataTable
        Return cls_data.Cd_ListarLotesNav("[v1_pa_cons_lotes_nav]", cultivo)
    End Function
    Public Function Cn_RegistrarProgramacionCaporal(ByRef obj As Co_Descuentos) As String
        Return cls_data.Cd_RegistrarProgramacionCaporal("[v1_pa_reg_programacion_caporal]", obj)
    End Function
End Class
