Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdSeriesDocumento
    Private con As New CdConexion
    Public Function Cd_MantmSeriesDoc(name As String, obj As CoSeriesDocumento) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@codtipodoc", SqlDbType.Int).Value = obj.Codtipodoc
                .AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
                .AddWithValue("@serie", SqlDbType.VarChar).Value = obj.Serie
                .AddWithValue("@correlativo", SqlDbType.Int).Value = obj.Correlativo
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
            Throw ex
        End Try
    End Function
End Class
