Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdProductosFertirriego
    Private con As New CdConexion


    Public Function Cd_Listar(name As String, obj As CoProductosFertirriego) As DataTable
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
