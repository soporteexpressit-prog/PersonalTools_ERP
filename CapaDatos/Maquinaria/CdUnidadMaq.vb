Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdUnidadMaq
    Private con As New CdConexion

    Public Function Cd_Mantenimiento(name As String, obj As CoUnidad) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@CodModelo", SqlDbType.Int).Value = obj.Codmodelo
                .AddWithValue("@alias", SqlDbType.VarChar).Value = obj.Alias
                .AddWithValue("@chasis", SqlDbType.VarChar).Value = obj.Chasis
                .AddWithValue("@placa", SqlDbType.VarChar).Value = obj.Placa
                .AddWithValue("@motor", SqlDbType.VarChar).Value = obj.Motor
                .AddWithValue("@serie", SqlDbType.VarChar).Value = obj.Serie
                .AddWithValue("@codigobarras", SqlDbType.VarChar).Value = obj.Codbarras
                .AddWithValue("@fundo", SqlDbType.VarChar).Value = obj.Fundo
                .AddWithValue("@cultivo", SqlDbType.VarChar).Value = obj.Cultivo
                .AddWithValue("@hminmensuales", SqlDbType.Int).Value = obj.Horasminimas
                .AddWithValue("@costoporhoradolar", SqlDbType.Decimal).Value = obj.Costoxhora
                .AddWithValue("@fechainiciocontrato", SqlDbType.Date).Value = obj.Fechainiciocontrato
                .AddWithValue("@fechafincontrato", SqlDbType.Date).Value = obj.Fechafincontrato
                .AddWithValue("@numordencompra", SqlDbType.VarChar).Value = obj.Numordencompra
                .AddWithValue("@caracteristicas", SqlDbType.Decimal).Value = obj.Caracteristia
                .AddWithValue("@urlfoto", SqlDbType.VarChar).Value = obj.Urlfoto
                .AddWithValue("@tracklink", SqlDbType.VarChar).Value = obj.Tracklink
                .AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
                .AddWithValue("@userreg", SqlDbType.VarChar).Value = obj.Dni_usuario
                .AddWithValue("@costoexceso", SqlDbType.Money).Value = obj.Costoxexceso
                .AddWithValue("@codconsumidor", SqlDbType.VarChar).Value = obj.Codconsumidor
                .AddWithValue("@categoria", SqlDbType.VarChar).Value = obj.Categoria
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Codigo = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_Listar(name As String, obj As CoUnidad) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codmodelo", SqlDbType.Int).Value = obj.Codmodelo
            da.SelectCommand.Parameters.AddWithValue("@codmarca", SqlDbType.Int).Value = obj.Codmarca
            da.SelectCommand.Parameters.AddWithValue("@codtipobien", SqlDbType.Int).Value = obj.Codtipobien
            da.SelectCommand.Parameters.AddWithValue("@sede", SqlDbType.VarChar).Value = obj.Fundo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_ListarTrazabilidad(name As String, obj As CoUnidad) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@alias", SqlDbType.VarChar).Value = obj.Alias
            da.SelectCommand.Parameters.AddWithValue("@fecha", SqlDbType.Date).Value = obj.Fechafiltro
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_ListarLotesGeolocalizados(name As String) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            'da.SelectCommand.Parameters.AddWithValue("@alias", SqlDbType.VarChar).Value = obj.Alias
            'da.SelectCommand.Parameters.AddWithValue("@fecha", SqlDbType.Date).Value = obj.Fechafiltro
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_Listar_x_codigo(name As String, obj As CoUnidad) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codigo", SqlDbType.Int).Value = obj.Codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function


    Public Function Cd_ObtenerUltimoCodigoItem(name As String, obj As CoUnidad) As String
        Dim mensaje As String = ""
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            obj.Codigo = cmd.Parameters("@codreturn").Value
            mensaje = obj.Codigo.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function


End Class
