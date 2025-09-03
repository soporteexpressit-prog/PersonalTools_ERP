Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdDescuentos
    Private con As New CdConexion
    Public Function Cd_MantenimientoPersonalAutorizadoDescuento(name As String, obj As Co_Descuentos) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@codpad", SqlDbType.Int).Value = obj.Codapd
                .AddWithValue("@codcatitems", SqlDbType.Int).Value = obj.Codcatitems
                .AddWithValue("@dni", SqlDbType.Int).Value = obj.Dni
                .AddWithValue("@datos", SqlDbType.VarChar).Value = obj.Datos
                .Add("@msj", SqlDbType.VarChar, 300).Direction = 2
                .Add("@clave", SqlDbType.VarChar, 20).Direction = 2
                .Add("@email", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Clave = cmd.Parameters("@clave").Value.ToString
            obj.Email = cmd.Parameters("@email").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_MantenimientoPersonalAutorizadoGruposInventario(name As String, obj As Co_Descuentos) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@codpad", SqlDbType.Int).Value = obj.Codapd
                .AddWithValue("@codgrupo", SqlDbType.Int).Value = obj.Codcatitems
                .AddWithValue("@dni", SqlDbType.Int).Value = obj.Dni
                .AddWithValue("@datos", SqlDbType.VarChar).Value = obj.Datos
                .Add("@msj", SqlDbType.VarChar, 300).Direction = 2
                .Add("@clave", SqlDbType.VarChar, 20).Direction = 2
                .Add("@email", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Clave = cmd.Parameters("@clave").Value.ToString
            obj.Email = cmd.Parameters("@email").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_ListarUsuariosAutorizadosDescuentos(name As String, obj As Co_Descuentos) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codcatitems", SqlDbType.VarChar).Value = obj.Codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ListarUsuarios_GruposInventario(name As String, codgrupo As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codgrupo", SqlDbType.Int).Value = codgrupo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_ListarLotesNav(name As String, cultivo As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 300
            da.SelectCommand.Parameters.AddWithValue("@cultivo", SqlDbType.VarChar).Value = cultivo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_RegistrarProgramacionCaporal(name As String, obj As Co_Descuentos) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            cmd.CommandTimeout = 3600
            With cmd.Parameters
                .AddWithValue("@user", SqlDbType.VarChar).Value = obj.User
                .AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha
                .AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
                .AddWithValue("@lista_dnis", SqlDbType.VarChar).Value = obj.Lista_dni
                .AddWithValue("@lista_lotes", SqlDbType.VarChar).Value = obj.Lista_lotes
                .AddWithValue("@cultivo", SqlDbType.VarChar).Value = obj.Cultivo
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
End Class
