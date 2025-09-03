Imports CapaDatos
Imports CapaObjetos
Public Class CnUsuarios
    Private cls_usuarios As New CdUsuarios
    Public Function Cn_Mantenimiento(ByRef obj As CoUsuarios) As String
        Return cls_usuarios.Cd_Mantenimiento("pa_mant_usuarios", obj)
    End Function
    Public Function Cn_v1_MantenimientoPersona(ByRef obj As CoUsuarios) As String
        Return cls_usuarios.Cd_v1_MantenimientoPersona("v1_pa_mant_personas", obj)
    End Function
    Public Function Cn_RegSeguimientoUser(ByRef obj As CoUsuarios) As String
        Return cls_usuarios.Cd_RegSeguimientoUser("pa_reg_seguimiento_user", obj)
    End Function
    Public Function Cn_Consultar(obj As CoUsuarios) As DataTable
        Return cls_usuarios.Cd_Listar("pa_cons_usuario", obj)
    End Function
    Public Function Cn_ConsultarAgentes(obj As CoUsuarios) As DataTable
        Return cls_usuarios.Cd_Listar("v1_pa_cons_agentes", obj)
    End Function
    Public Function Cn_Consultar_Permisos_x_Usuario(obj As CoUsuarios) As DataSet
        Return cls_usuarios.Cd_Consultar_Permisos("pa_consular_permisos_asignados", obj)
    End Function
    Public Function Cn_Consultar_Permisos_x_Usuario_Login(obj As CoUsuarios) As DataTable
        Return cls_usuarios.Cd_Consultar_Permisos_Login("pa_consular_permisos_asignados_login", obj)
    End Function
    Public Function Cn_MantenimientoPermisos(ByRef obj As CoUsuarios) As String
        Return cls_usuarios.Cd_MantenimientoPemisos("pa_mant_permisos", obj)
    End Function
    Public Function Cn_Login(ByRef obj As CoUsuarios) As String
        Return cls_usuarios.Cd_Login("pa_login", obj)
    End Function
    Public Function Cn_Login_Usuario_Remoto(ByRef obj As CoUsuarios) As String
        Return cls_usuarios.Cd_Login_Usuario_Remoto("pa_login_usuario_remoto", obj)
    End Function
    Public Function Cn_v1_ConsultarUsuarios(obj As CoUsuarios) As DataTable
        Return cls_usuarios.Cd_v1_ConsultarUsuarios("[pa_v1_cons_usuarios]", obj)
    End Function
    Public Function Cn_v1_ConsultarUsuariosyPersonas() As DataTable
        Return cls_usuarios.Cd_v1_ListarTatable("[pa_v1_cons_usuarios_y_personas]")
    End Function
    Public Function Cn_v1_ConsultarPersonas() As DataTable
        Return cls_usuarios.Cd_v1_ListarTatable("pa_v1_cons_persona")
    End Function
End Class
