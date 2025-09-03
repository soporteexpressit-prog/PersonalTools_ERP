Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdMarcas
    Private con As New CdConexion
    Public Function Cd_Mantenimiento(name As String, obj As CoMarcas) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@CodTipBien", SqlDbType.Int).Value = obj.Codtipobien
                .AddWithValue("@CodMarca", SqlDbType.Int).Value = obj.Cod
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
    Public Function Cd_Listar(name As String, obj As CoMarcas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.Parameters.AddWithValue("@codtipobien", SqlDbType.Int).Value = obj.Codtipobien
            da.SelectCommand.Parameters.AddWithValue("@clasificacion", SqlDbType.VarChar).Value = obj.Clasificacion
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
End Class
