Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdUsuarios
    Private con As New CdConexion
    Public Function Cd_Mantenimiento(name As String, obj As CoUsuarios) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Dni", SqlDbType.Char).Value = obj.Dni
                .AddWithValue("@CodSubArea", SqlDbType.Int).Value = obj.Codsubarea
                .AddWithValue("@CodCargo", SqlDbType.Int).Value = obj.Codcargo
                .AddWithValue("@Nombre", SqlDbType.VarChar).Value = obj.Nombre
                .AddWithValue("@ApePaterno", SqlDbType.VarChar).Value = obj.Ape_pat
                .AddWithValue("@ApeMaterno", SqlDbType.VarChar).Value = obj.Ape_mat
                .AddWithValue("@Clave", SqlDbType.VarChar).Value = obj.Clave
                .AddWithValue("@Tipo", SqlDbType.VarChar).Value = obj.Tipo
                .AddWithValue("@Estado", SqlDbType.VarChar).Value = obj.Estado
                .AddWithValue("@Sede", SqlDbType.VarChar).Value = obj.Sede
                .AddWithValue("@correo", SqlDbType.VarChar).Value = obj.Correo
                .Add("@msj", SqlDbType.VarChar, 300).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_v1_MantenimientoPersona(name As String, obj As CoUsuarios) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Dni", SqlDbType.Char).Value = obj.Dni
                .AddWithValue("@Nombre", SqlDbType.VarChar).Value = obj.Nombre
                .AddWithValue("@ApePaterno", SqlDbType.VarChar).Value = obj.Ape_pat
                .AddWithValue("@ApeMaterno", SqlDbType.VarChar).Value = obj.Ape_mat
                .AddWithValue("@Estado", SqlDbType.VarChar).Value = obj.Estado
                .AddWithValue("@correo", SqlDbType.VarChar).Value = obj.Correo
                .AddWithValue("@telefono", SqlDbType.VarChar).Value = obj.Telefono
                .Add("@msj", SqlDbType.VarChar, 300).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_RegSeguimientoUser(name As String, obj As CoUsuarios) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@dni", SqlDbType.Char).Value = obj.Dni
                .AddWithValue("@formulario", SqlDbType.VarChar).Value = obj.Formulario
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


    Public Function Cd_Listar(name As String, obj As CoUsuarios) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Nombre & obj.Ape_pat & obj.Ape_mat
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.VarChar).Value = obj.Tipo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function


    Public Function Cd_Consultar_Permisos(name As String, obj As CoUsuarios) As DataSet
        Dim ds As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@dni", SqlDbType.VarChar).Value = obj.Dni
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.VarChar).Value = obj.Tipo_permisos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(ds)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return ds
    End Function

    Public Function Cd_Consultar_Permisos_Login(name As String, obj As CoUsuarios) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@usuario", SqlDbType.VarChar).Value = obj.Dni
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_MantenimientoPemisos(name As String, obj As CoUsuarios) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@dni", SqlDbType.Char).Value = obj.Dni
                .AddWithValue("@permisos", SqlDbType.VarChar).Value = obj.Permisos
                .AddWithValue("@tipo_permiso", SqlDbType.VarChar).Value = obj.Tipo_permisos
                .Add("@msj", SqlDbType.VarChar, 300).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_Login(name As String, obj As CoUsuarios) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@dni", SqlDbType.Char).Value = obj.Dni
                .AddWithValue("@clave", SqlDbType.VarChar).Value = obj.Clave
                .Add("@msj", SqlDbType.VarChar, 300).Direction = 2
                .Add("@usuario", SqlDbType.VarChar, 250).Direction = 2
                .Add("@sede", SqlDbType.VarChar, 20).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2

            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Nombre = cmd.Parameters("@usuario").Value.ToString
            obj.Sede = cmd.Parameters("@sede").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_Login_Usuario_Remoto(name As String, obj As CoUsuarios) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@usuario_remoto", SqlDbType.VarChar).Value = obj.Usuarioremoto
                .Add("@msj", SqlDbType.VarChar, 300).Direction = 2
                .Add("@usuario", SqlDbType.VarChar, 250).Direction = 2
                .Add("@dni", SqlDbType.VarChar, 8).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Dni = cmd.Parameters("@dni").Value.ToString
            obj.Nombre = cmd.Parameters("@usuario").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_v1_ConsultarUsuarios(name As String, obj As CoUsuarios) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@ruc", SqlDbType.Char).Value = obj.Ruc
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_ListarTatable(name As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

End Class
