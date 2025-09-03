Imports System.Data.SqlClient
Imports CapaObjetos
Public Class CdVale
    Private con As New CdConexion


    Public Function Cd_ListarPalletsGuiasCosecha(name As String, obj As Co_Vale) As DataTable
        Dim ds As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 300
            da.SelectCommand.Parameters.AddWithValue("@codguia", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(ds)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return ds
    End Function
    Public Function Cd_ListarControlProgramacionCaporal(name As String, obj As Co_Vale) As DataSet
        Dim ds As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 300
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha1
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.Parameters.AddWithValue("@cultivo", SqlDbType.VarChar).Value = obj.Cultivo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(ds)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return ds
    End Function

    Public Function Cd_ListarDataset(name As String, obj As Co_Vale) As DataSet
        Dim ds As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 300
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha1
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(ds)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return ds
    End Function

    Public Function Cd_UpdatePalletGuia(name As String, obj As Co_Pallet) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@idpallet", SqlDbType.Int).Value = obj.Idpallet
                .AddWithValue("@peso_balanza", SqlDbType.Money).Value = obj.Pesobruto
                .AddWithValue("@numbalanza", SqlDbType.Int).Value = obj.Numbalanza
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
    Public Function Cd_CerrarGuiaSegunPeso(name As String, obj As Co_Pallet) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@relacion", SqlDbType.VarChar).Value = obj.Relacion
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
    Public Function Cd_EliminarProgramacionLote(name As String, ByRef obj As Co_Pallet) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Codigo
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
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
End Class

