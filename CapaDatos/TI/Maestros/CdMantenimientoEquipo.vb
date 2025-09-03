Imports System.Data.SqlClient
Imports CapaObjetos
Public Class CdMantenimientoEquipo
    Private con As New CdConexion

    Public Function Cd_Mantenimiento(name As String, obj As CoMantenimientoEquipo) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@tipo", SqlDbType.VarChar).Value = obj.tipo
                .AddWithValue("@detalle", SqlDbType.VarChar).Value = obj.Detalle
                .AddWithValue("@coditem", SqlDbType.Int).Value = obj.Coditem
                .AddWithValue("@dniusuario", SqlDbType.Char).Value = obj.Dniusuario
                .AddWithValue("@fecha", SqlDbType.Date).Value = obj.Fecha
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

    Public Function Cd_Listar(name As String, obj As CoMantenimientoEquipo) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@coditem", SqlDbType.Int).Value = obj.Coditem
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
End Class
