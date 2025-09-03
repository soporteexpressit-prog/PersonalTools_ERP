Imports CapaDatos
Imports CapaObjetos

Public Class CnVale
    Private cls As New CdVale

    Public Function Cn_Consultar_ControlGuias(obj As Co_Vale) As DataSet
        Return cls.Cd_ListarDataset("[v1_pa_cons_control_guias_cosecha]", obj)
    End Function

    Public Function Cn_ListarPallets_Guias(obj As Co_Vale) As DataTable
        Return cls.Cd_ListarPalletsGuiasCosecha("[pa_cons_ver_pallets_guias]", obj)
    End Function
    Public Function Cn_Consultar_ControllProgramacionCultivo(obj As Co_Vale) As DataSet
        Return cls.Cd_ListarControlProgramacionCaporal("[v1_pa_cons_control_programacion_caporal]", obj)
    End Function
    Public Function Cn_Consultar_ControllAvanceCosecha(obj As Co_Vale) As DataSet
        Return cls.Cd_ListarDataset("[v1_pa_cons_control_avance_cosecha]", obj)
    End Function

    Public Function Cn_UpdatePallet(ByRef obj As Co_Pallet) As String
        Return cls.Cd_UpdatePalletGuia("[pa_update_pallet_guia]", obj)
    End Function
    Public Function Cn_CerrarGuiaSegunPeso(ByRef obj As Co_Pallet) As String
        Return cls.Cd_CerrarGuiaSegunPeso("[pa_cerrar_guia_segun_peso]", obj)
    End Function
    Public Function Cn_EliminarProgramacionLote(ByRef obj As Co_Pallet) As String
        Return cls.Cd_EliminarProgramacionLote("[v1_pa_eliminar_progra_lote]", obj)
    End Function
End Class
