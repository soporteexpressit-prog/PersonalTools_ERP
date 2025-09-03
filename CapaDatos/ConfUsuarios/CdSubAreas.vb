Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdSubAreas
    Private con As New CdConexion
    Public Function Cd_Mantenimiento(name As String, obj As CoSubAreas) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@CodArea", SqlDbType.Int).Value = obj.Codarea
                .AddWithValue("@CodSubArea", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@abreviatura", SqlDbType.VarChar).Value = obj.Abreviatura
                .Add("@msj", SqlDbType.VarChar, 50).Direction = 2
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
            Throw ex
        End Try
    End Function
    Public Function Cd_v1_MantenimientoComunidades(name As String, obj As CoSubAreas) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Coddistrito", SqlDbType.Int).Value = obj.Codarea
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .Add("@msj", SqlDbType.VarChar, 50).Direction = 2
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
            Throw ex
        End Try
    End Function
    Public Function Cd_v1_MantenimientoTipoCAmbio(name As String, obj As CoSubAreas) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@Codmoneda", SqlDbType.Int).Value = obj.Codmoneda
                .AddWithValue("@valor", SqlDbType.Money).Value = obj.Valor
                .AddWithValue("@iduser", SqlDbType.Char).Value = obj.Dniuser
                .Add("@msj", SqlDbType.VarChar, 50).Direction = 2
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
            Throw ex
        End Try
    End Function
    Public Function Cd_v1_MantenimientoAsignacionAreasPpto(name As String, obj As CoSubAreas) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@CodArea", SqlDbType.Int).Value = obj.Codarea
                .AddWithValue("@dniresponsable", SqlDbType.Char).Value = obj.Dniresponsable
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.Dniuser
                .Add("@msj", SqlDbType.VarChar, 50).Direction = 2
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
            Throw ex
        End Try
    End Function
    Public Function Cd_Listar(name As String, obj As CoSubAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.Parameters.AddWithValue("@codarea", SqlDbType.Int).Value = obj.Codarea
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_ListarComunidades(name As String, obj As CoSubAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@coddistrito", SqlDbType.Int).Value = obj.Codarea
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_ListarTipoCambio(name As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            'da.SelectCommand.Parameters.AddWithValue("@coddistrito", SqlDbType.Int).Value = obj.Codarea
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_ListarPptos(name As String, obj As CoSubAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codarea", SqlDbType.Int).Value = obj.Codarea
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ListarAsignacionAreasPpto(name As String, obj As CoSubAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
End Class
