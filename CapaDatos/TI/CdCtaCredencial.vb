Imports System.Data.SqlClient
Imports CapaObjetos
Public Class CdCtaCredencial
    Private con As New CdConexion
    Public Function Cd_Mantenimiento(name As String, obj As CoCtaCredencial) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codcre", SqlDbType.Int).Value = obj.Codcre
                .AddWithValue("@dni", SqlDbType.VarChar).Value = obj.Dni
                .AddWithValue("@codgc", SqlDbType.Int).Value = obj.Codgc
                .AddWithValue("@user_dominio", SqlDbType.VarChar).Value = obj.User_dominio
                .AddWithValue("@clave_dominio", SqlDbType.VarChar).Value = obj.Clave_dominio
                .AddWithValue("@user_email", SqlDbType.VarChar).Value = obj.User_email
                .AddWithValue("@clave_email", SqlDbType.VarChar).Value = obj.Clave_email
                .AddWithValue("@fecha_apertura", SqlDbType.Date).Value = obj.Fechaapertura
                .AddWithValue("@fecha_baja", SqlDbType.DateTime).Value = obj.Fechabaja
                .AddWithValue("@iduser", SqlDbType.VarChar).Value = obj.Iduser
                .AddWithValue("@nombrecta", SqlDbType.VarChar).Value = obj.Nombre
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Codreturn = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            con.Salir()
            Throw ex
        End Try
    End Function

    Public Function Cd_MantenimientoDetalle(name As String, obj As CoCtaCredencial) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@codca", SqlDbType.Int).Value = obj.Codca
                .AddWithValue("@Codcre", SqlDbType.Int).Value = obj.Codcre
                .AddWithValue("@nombre_app", SqlDbType.VarChar).Value = obj.Nombreapp
                .AddWithValue("@usuario", SqlDbType.Int).Value = obj.Usuario
                .AddWithValue("@clave", SqlDbType.VarChar).Value = obj.Clave
                .AddWithValue("@fecha_apertura", SqlDbType.Date).Value = obj.Fechaapertura
                .AddWithValue("@fecha_baja", SqlDbType.DateTime).Value = obj.Fechabaja
                .AddWithValue("@link", SqlDbType.VarChar).Value = obj.Link
                .AddWithValue("@ip", SqlDbType.VarChar).Value = obj.Ip
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Codreturn = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            con.Salir()
            Throw ex
        End Try
    End Function

    Public Function Cd_Listar(name As String, obj As CoCtaCredencial) As DataSet
        Dim ds As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            'da.SelectCommand.Parameters.AddWithValue("@codcre", SqlDbType.Int).Value = obj.Codcre
            'da.SelectCommand.Parameters.AddWithValue("@codcategoria", SqlDbType.Int).Value = obj.Codcategorias
            'da.SelectCommand.Parameters.AddWithValue("@codmodelo", SqlDbType.Int).Value = obj.Codmodelo
            'da.SelectCommand.Parameters.AddWithValue("@codmarca", SqlDbType.Int).Value = obj.Codmarca
            'da.SelectCommand.Parameters.AddWithValue("@codtipobien", SqlDbType.Int).Value = obj.Codtipbien
            'da.SelectCommand.Parameters.AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
            'da.SelectCommand.Parameters.AddWithValue("@garantia", SqlDbType.VarChar).Value = obj.Garantia_vencidad
            'da.SelectCommand.Parameters.AddWithValue("@licencia_antivirus", SqlDbType.VarChar).Value = obj.Licantivirus_vencido
            'da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechaman1
            'da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechaman2
            'da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Filttodos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(ds)
        Catch ex As Exception
            con.Salir()
            Throw ex
        End Try
        con.Salir()
        Return ds
    End Function
    Public Function Cd_ListarDetalle(name As String, obj As CoCtaCredencial) As DataTable
        Dim ds As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codcre", SqlDbType.Int).Value = obj.Codcre
            'da.SelectCommand.Parameters.AddWithValue("@codcategoria", SqlDbType.Int).Value = obj.Codcategorias
            'da.SelectCommand.Parameters.AddWithValue("@codmodelo", SqlDbType.Int).Value = obj.Codmodelo
            'da.SelectCommand.Parameters.AddWithValue("@codmarca", SqlDbType.Int).Value = obj.Codmarca
            'da.SelectCommand.Parameters.AddWithValue("@codtipobien", SqlDbType.Int).Value = obj.Codtipbien
            'da.SelectCommand.Parameters.AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
            'da.SelectCommand.Parameters.AddWithValue("@garantia", SqlDbType.VarChar).Value = obj.Garantia_vencidad
            'da.SelectCommand.Parameters.AddWithValue("@licencia_antivirus", SqlDbType.VarChar).Value = obj.Licantivirus_vencido
            'da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechaman1
            'da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechaman2
            'da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Filttodos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(ds)
        Catch ex As Exception
            con.Salir()
            Throw ex
        End Try
        con.Salir()
        Return ds
    End Function
End Class
