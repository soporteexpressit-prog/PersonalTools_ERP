Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdValvulas
    Private con As New CdConexion
    Public Function Cd_Mantenimiento(name As String, obj As CoValulas) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@CodValvula", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@CodLote", SqlDbType.Int).Value = obj.Codlote
                .AddWithValue("@numero", SqlDbType.Int).Value = obj.Numero
                .AddWithValue("@ha", SqlDbType.Decimal).Value = obj.Ha
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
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
    Public Function Cd_ConsultaPlataforma(name As String, codigo As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@cod_campaña", SqlDbType.Int).Value = codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarCultivos(name As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            'da.SelectCommand.Parameters.AddWithValue("@codigo", SqlDbType.Int).Value = codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarEncuesta(name As String, año As Integer, semana As Integer, ubicacion As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@anio", SqlDbType.Date).Value = año
            da.SelectCommand.Parameters.AddWithValue("@semana", SqlDbType.Date).Value = semana
            da.SelectCommand.Parameters.AddWithValue("@ubicacion", SqlDbType.VarChar).Value = ubicacion
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarRegPozos(name As String, año As Integer, semana As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@anio", SqlDbType.Date).Value = año
            da.SelectCommand.Parameters.AddWithValue("@semana", SqlDbType.Date).Value = semana
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_MantenimientoPlataforma(name As String, obj As CoControlLabores) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@id", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@lista", SqlDbType.VarChar).Value = obj.Array
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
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
    Public Function Cd_MantenimientoCampañaPlataforma(name As String, obj As CoControlLabores) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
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
    Public Function Cd_MantenimientoConsumo(name As String, obj As CoControlLabores) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@CodSum", SqlDbType.Int).Value = obj.Codsumin
                .AddWithValue("@codubi", SqlDbType.Int).Value = obj.Codubi
                .AddWithValue("@Dni", SqlDbType.VarChar).Value = obj.Dnijornal
                .AddWithValue("@numero_recibo", SqlDbType.VarChar).Value = obj.Numero_recibo
                .AddWithValue("@importe", SqlDbType.Decimal).Value = obj.Importe
                .AddWithValue("@kq", SqlDbType.Decimal).Value = obj.Kq
                .AddWithValue("@fecha_consumo", SqlDbType.Date).Value = obj.Fecha_consumo
                .AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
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
    Public Function Cd_v1RegUsuariosAprobador(name As String, obj As CoControlLabores) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            cmd.CommandTimeout = 3600
            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@relcaionareas", SqlDbType.VarChar).Value = obj.Relacionareas
                .AddWithValue("@relacionuser", SqlDbType.VarChar).Value = obj.Relacionuser
                .AddWithValue("@data", SqlDbType.VarChar).Value = obj.Array
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.Dniuser
                .Add("@msj", SqlDbType.VarChar, 500).Direction = 2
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
    Public Function Cd_ValidarItemPpto(name As String, codnav As String, codigo As Integer) As Integer
        Dim coderror As Integer
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            cmd.CommandTimeout = 5
            With cmd.Parameters
                .AddWithValue("@codnav", SqlDbType.VarChar).Value = codnav
                .AddWithValue("@codigopptoarea", SqlDbType.Int).Value = codigo
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            ' mensaje = cmd.Parameters("@msj").Value.ToString
            coderror = cmd.Parameters("@coderror").Value.ToString
            ' obj.Codreturn = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return coderror
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_ControlEncuestas(name As String, obj As CoControlLabores, ubicacion As String) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@CodFundo", SqlDbType.Int).Value = obj.Codfundo
                .AddWithValue("@detalle_encuesta", SqlDbType.VarChar).Value = obj.Array
                .AddWithValue("@anio", SqlDbType.Int).Value = obj.Año
                .AddWithValue("@semanas", SqlDbType.Int).Value = obj.Semanas
                .AddWithValue("@ubicacion", SqlDbType.VarChar).Value = ubicacion
                .AddWithValue("@cultivo", SqlDbType.VarChar).Value = obj.Cultivo
                .AddWithValue("@cant_personas", SqlDbType.Int).Value = obj.Cant_personas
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
    Public Function Cd_ControlRegPozos(name As String, obj As CoRegPozos) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@Cod", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@v2", SqlDbType.Decimal).Value = obj.V2
                .AddWithValue("@v3", SqlDbType.Decimal).Value = obj.V3
                .AddWithValue("@v4", SqlDbType.Decimal).Value = obj.V4
                .AddWithValue("@v5", SqlDbType.Decimal).Value = obj.V5
                .AddWithValue("@v6", SqlDbType.Decimal).Value = obj.V6
                .AddWithValue("@v7", SqlDbType.Decimal).Value = obj.V7
                .AddWithValue("@v8", SqlDbType.Decimal).Value = obj.V8
                .AddWithValue("@v9", SqlDbType.Decimal).Value = obj.V9
                .AddWithValue("@v10", SqlDbType.Decimal).Value = obj.V10
                .AddWithValue("@v11", SqlDbType.Decimal).Value = obj.V11
                .AddWithValue("@codpozo", SqlDbType.Int).Value = obj.Codpozo
                .AddWithValue("@semana", SqlDbType.Int).Value = obj.Semana
                .AddWithValue("@anio", SqlDbType.Int).Value = obj.Anio
                .AddWithValue("@eliminar", SqlDbType.Int).Value = obj.Eliminar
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
    Public Function Cd_ActualizarEncuesta(name As String, codigo As Integer, encuesta As Integer, comite As Integer, buzon As Integer, problema As String, solucion As String, fecha As Date, responsable As String, cant_personas As Integer) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@Codigo", SqlDbType.Int).Value = codigo
                .AddWithValue("@encuesta", SqlDbType.Int).Value = encuesta
                .AddWithValue("@comite", SqlDbType.Int).Value = comite
                .AddWithValue("@buzon", SqlDbType.VarChar).Value = buzon
                .AddWithValue("@problema", SqlDbType.VarChar).Value = problema
                .AddWithValue("@solucion", SqlDbType.VarChar).Value = solucion
                .AddWithValue("@fecha", SqlDbType.Date).Value = fecha
                .AddWithValue("@resonsale", SqlDbType.VarChar).Value = responsable
                .AddWithValue("@cant_personas", SqlDbType.Int).Value = cant_personas
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_ValidacionEncuesta(name As String, obj As CoControlLabores, ubicacion As String) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@CodFundo", SqlDbType.Int).Value = obj.Codfundo
                .AddWithValue("@anio", SqlDbType.Int).Value = obj.Año
                .AddWithValue("@semanas", SqlDbType.Int).Value = obj.Semanas
                .AddWithValue("@ubicacion", SqlDbType.VarChar).Value = ubicacion
                .AddWithValue("@coddetalle", SqlDbType.Int).Value = obj.Cod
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
    Public Function Cd_EliminarEncuesta(name As String, obj As CoControlLabores) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Cod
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
    Public Function Cd_AnularControlLabor(name As String, obj As CoControlLabores) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Cod
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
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

    Public Function Cd_ListarDatatable(name As String) As DataTable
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
    Public Function Cd_ListarDataset(name As String) As DataSet
        Dim dt As New DataSet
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
    Public Function Cd_ListarValvulas(name As String, obj As CoValulas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codlote", SqlDbType.Int).Value = obj.Codlote
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ValidarItemProyeccionKilos(name As String, codigo As Integer, codvariedad As Integer) As Integer
        Dim coderror As Integer
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            cmd.CommandTimeout = 5
            With cmd.Parameters
                .AddWithValue("@codigopptoarea", SqlDbType.Int).Value = codigo
                .AddWithValue("@codvariedad", SqlDbType.Int).Value = codvariedad
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            coderror = cmd.Parameters("@coderror").Value.ToString
            con.Salir()
            Return coderror
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_RegProyeccionKilosPpto(name As String, obj As CoControlLabores) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            cmd.CommandTimeout = 3600
            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@data", SqlDbType.VarChar).Value = obj.Array
                .Add("@msj", SqlDbType.VarChar, 150).Direction = 2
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
