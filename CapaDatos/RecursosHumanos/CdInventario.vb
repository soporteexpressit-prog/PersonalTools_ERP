Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdInventario
    Private con As New CdConexion
    Public Function Cd_ListarDataSet(name As String) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            'da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_Listar_x_codigo(name As String, codigo As Integer) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@cod", SqlDbType.VarChar).Value = codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Registrar(name As String, obj As Co_Inventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@numdias", SqlDbType.Int).Value = obj.NumDias
                .AddWithValue("@lista_item", SqlDbType.VarChar).Value = obj.Lista_item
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
    Public Function Cd_RegistrarPuntosGeograficos(name As String, codigo As Integer, lat As String, longi As String, lista_item As String) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigolote", SqlDbType.Int).Value = codigo
                .AddWithValue("@latitud_cent", SqlDbType.VarChar).Value = lat
                .AddWithValue("@longitud_cent", SqlDbType.VarChar).Value = longi
                .AddWithValue("@lista_item", SqlDbType.VarChar).Value = lista_item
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

    Public Function Cd_Guardar_Ajuste(name As String, tipo As String, codprod As String, ubicacion As String, dniuser As String, comentario As String, dnis As String, items As String, f1 As Date, f2 As Date, codmotivo As Integer) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@tipo", SqlDbType.Char).Value = tipo
                .AddWithValue("@codprod", SqlDbType.VarChar).Value = codprod
                .AddWithValue("@ubicacion", SqlDbType.VarChar).Value = ubicacion
                .AddWithValue("@dniuser", SqlDbType.VarChar).Value = dniuser
                .AddWithValue("@comentario", SqlDbType.VarChar).Value = comentario
                .AddWithValue("@lista_dnis", SqlDbType.VarChar).Value = dnis
                .AddWithValue("@lista_item", SqlDbType.VarChar).Value = items
                .AddWithValue("@codmotivo", SqlDbType.Int).Value = codmotivo
                .AddWithValue("@fecha1", SqlDbType.Date).Value = f1
                .AddWithValue("@fecha2", SqlDbType.Date).Value = f2
                .Add("@msj", SqlDbType.VarChar, 50).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString

            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_Listar_Control_Kardex(name As String, codprod As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 600 '10 MINUTOS'
            da.SelectCommand.Parameters.AddWithValue("@codprod", SqlDbType.Int).Value = codprod
            'da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            'da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            'da.SelectCommand.Parameters.AddWithValue("@codci", SqlDbType.Int).Value = obj.Codcatincidencia
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_Motivos(name As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 600 '10 MINUTOS'
            'da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            'da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            'da.SelectCommand.Parameters.AddWithValue("@codci", SqlDbType.Int).Value = obj.Codcatincidencia
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
End Class
