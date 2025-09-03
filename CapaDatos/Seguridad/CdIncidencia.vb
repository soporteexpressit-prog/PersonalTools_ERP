Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdIncidencia
    Private con As New CdConexion
    Public Function Cd_Mantenimiento(name As String, obj As CoIncidencia) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@CodTipo", SqlDbType.Int).Value = obj.Codtipo
                .AddWithValue("@CodLugar", SqlDbType.Int).Value = obj.Codlugar
                .AddWithValue("@CodCamp", SqlDbType.Int).Value = obj.Codcampaña
                .AddWithValue("@RucEmpresa", SqlDbType.VarChar).Value = obj.Ruc_emmpresa
                .AddWithValue("@Item", SqlDbType.VarChar).Value = obj.Item
                .AddWithValue("@Cantidad", SqlDbType.Int).Value = obj.Cantidad
                .AddWithValue("@CostoUnitDolar", SqlDbType.Decimal).Value = obj.Costounitdolar
                .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@AccionAdoptada", SqlDbType.VarChar).Value = obj.Accionadoptada
                .AddWithValue("@FechaInicio", SqlDbType.Date).Value = obj.Fecha_inicio
                .AddWithValue("@HoraIncio", SqlDbType.DateTime).Value = obj.Hora_inicio
                .AddWithValue("@UrlFoto", SqlDbType.VarChar).Value = obj.Urlfoto
                .AddWithValue("@dni_usuario", SqlDbType.VarChar).Value = obj.Dniusuario
                .AddWithValue("@dni_responsable", SqlDbType.VarChar).Value = obj.Dni_responsable
                .AddWithValue("@dni_reportar", SqlDbType.VarChar).Value = obj.Dni_reportar
                .AddWithValue("@codubicacion", SqlDbType.Int).Value = obj.Codubicacion
                .AddWithValue("@dni_pnatural", SqlDbType.VarChar).Value = obj.Dni
                .AddWithValue("@datos_pnatural", SqlDbType.VarChar).Value = obj.Datos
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
    Public Function Cd_Anular(name As String, obj As CoIncidencia) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Codigo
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
    Public Function Cd_Listar(name As String, obj As CoIncidencia) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@estado", SqlDbType.Int).Value = obj.Estado
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha_inicio
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            'da.SelectCommand.Parameters.AddWithValue("@codci", SqlDbType.Int).Value = obj.Codcatincidencia
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_ConsumoEnergia(name As String, obj As CoIncidencia) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@estado", SqlDbType.VarChar).Value = IIf(obj.Estado = 0, "A", "I")
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha_inicio
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            'da.SelectCommand.Parameters.AddWithValue("@codci", SqlDbType.Int).Value = obj.Codcatincidencia
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_ControlDream(name As String, obj As CoIncidencia) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha_inicio
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            'da.SelectCommand.Parameters.AddWithValue("@codci", SqlDbType.Int).Value = obj.Codcatincidencia
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_Datatable_con_filtros(name As String, obj As CoIncidencia) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 600
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha_inicio
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_DataSet(name As String) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 600 '10 MINUTOS'
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_Control_Movimiento_Lotes_Productos(name As String, codlote As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 600 '10 MINUTOS'
            da.SelectCommand.Parameters.AddWithValue("@codlote", SqlDbType.Int).Value = codlote
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_Reporte_Control_Movimiento_Lotes(name As String, fecha As Date, tipo As String, nrodoc As String, ubicacion As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 600 '10 MINUTOS'
            da.SelectCommand.Parameters.AddWithValue("@fecha", SqlDbType.Date).Value = fecha
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.Char).Value = tipo
            da.SelectCommand.Parameters.AddWithValue("@nrodoc", SqlDbType.VarChar).Value = nrodoc
            da.SelectCommand.Parameters.AddWithValue("@ubicacion", SqlDbType.Int).Value = ubicacion
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_DataTable(name As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 600 '10 MINUTOS'
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_x_codigo(name As String, obj As CoIncidencia) As DataTable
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
    Public Function Cd_Guardar_Ajuste_Lote(name As String, tipo As String, codprod As String, codlote As Integer, cant As Decimal, undmedida As String, ubicacion As String, dniuser As String, categoria As String) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@tipo", SqlDbType.Char).Value = tipo
                .AddWithValue("@codprod", SqlDbType.VarChar).Value = codprod
                .AddWithValue("@codlote", SqlDbType.Int).Value = codlote
                .AddWithValue("@cant_", SqlDbType.Money).Value = cant
                .AddWithValue("@undmedida_", SqlDbType.VarChar).Value = undmedida
                .AddWithValue("@ubicacion", SqlDbType.VarChar).Value = ubicacion
                .AddWithValue("@dniuser", SqlDbType.VarChar).Value = dniuser
                .AddWithValue("@categoria", SqlDbType.VarChar).Value = categoria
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
    Public Function Cd_Guardar_Fecha_Lote(name As String, codlote As Integer, fecha As Date) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@codlote", SqlDbType.Int).Value = codlote
                .AddWithValue("@fecha_vencimiento", SqlDbType.Date).Value = fecha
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
    Public Function Cd_Guardar_QRCosecha(name As String, campaña As String, cultivo As String, dni As String, codigo As Integer, cantidad As Integer) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@campaña", SqlDbType.VarChar).Value = campaña
                .AddWithValue("@cultivo", SqlDbType.VarChar).Value = cultivo
                .AddWithValue("@dni", SqlDbType.VarChar).Value = dni
                .AddWithValue("@codigo", SqlDbType.Int).Value = codigo
                .AddWithValue("@cantidad", SqlDbType.Int).Value = cantidad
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
End Class
