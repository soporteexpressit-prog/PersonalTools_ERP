Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdMovInventario
    Private con As New CdConexion
    Public Function Cd_Registrar(name As String, obj As CoMovInventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codtipodoc", SqlDbType.Int).Value = obj.CodTipoDoc
                .AddWithValue("@nrodocidentidad", SqlDbType.VarChar).Value = obj.Numdocidentidad
                .AddWithValue("@datos", SqlDbType.VarChar).Value = obj.Proveedor
                .AddWithValue("@codmm", SqlDbType.Int).Value = obj.CodMM
                .AddWithValue("@codcp", SqlDbType.Int).Value = obj.CodCP
                .AddWithValue("@codtipcamb", SqlDbType.Int).Value = obj.CodTipoCambio
                .AddWithValue("@tipomovimiento", SqlDbType.VarChar).Value = obj.TipoMovimiento
                .AddWithValue("@nrodoc", SqlDbType.VarChar).Value = obj.NumeroDocumento
                .AddWithValue("@codalm", SqlDbType.Int).Value = obj.CodAlmacen
                .AddWithValue("@codalmdestino", SqlDbType.Int).Value = obj.Codalm_destino
                .AddWithValue("@dniuser", SqlDbType.VarChar).Value = obj.DNIUsuario
                .AddWithValue("@fdocumento", SqlDbType.Date).Value = obj.FechaDocumento
                .AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
                .AddWithValue("@igv", SqlDbType.Int).Value = obj.IGV
                .AddWithValue("@lista", SqlDbType.VarChar).Value = obj.Lista
                .AddWithValue("@total", SqlDbType.Money).Value = obj.Total
                .AddWithValue("@subtotal", SqlDbType.Money).Value = obj.Subtotal
                .AddWithValue("@observacion", SqlDbType.VarChar).Value = obj.Observacion
                .Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function


    Public Function Cd_RegistrarMovimientoCta(name As String, obj As CoMovInventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@id", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@fdocumento", SqlDbType.Int).Value = obj.FechaDocumento
                .AddWithValue("@codtipodoc", SqlDbType.VarChar).Value = obj.CodTipoDoc
                .AddWithValue("@nrodoc", SqlDbType.VarChar).Value = obj.NumeroDocumento
                .AddWithValue("@responsable", SqlDbType.VarChar).Value = obj.Dniresponsable
                .AddWithValue("@ruc", SqlDbType.Char).Value = obj.Ruc
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.DNIUsuario
                .AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
                .AddWithValue("@codps", SqlDbType.Int).Value = obj.Codps
                .AddWithValue("@observacion", SqlDbType.VarChar).Value = obj.Observacion
                .AddWithValue("@codcp", SqlDbType.Int).Value = obj.CodCP
                .AddWithValue("@codtipcamb", SqlDbType.Int).Value = obj.CodTipoCambio
                .AddWithValue("@total", SqlDbType.Money).Value = obj.Total
                .AddWithValue("@lista", SqlDbType.VarChar).Value = obj.Lista
                .AddWithValue("@tipocta", SqlDbType.Char).Value = obj.Tipocta
                .AddWithValue("@liquidado", SqlDbType.Char).Value = obj.Liquidado
                .AddWithValue("@codfp", SqlDbType.Int).Value = obj.Codfp
                .AddWithValue("@nrodoc_referencia", SqlDbType.VarChar).Value = obj.Nrodocreferencia
                .AddWithValue("@codcm", SqlDbType.Int).Value = obj.Codcm
                .AddWithValue("@codbanco", SqlDbType.Int).Value = obj.Codbanco
                .AddWithValue("@codcta_ingreso", SqlDbType.Int).Value = obj.Codcta_ingreso
                .AddWithValue("@igv", SqlDbType.Char).Value = obj.Igv_condicion
                .AddWithValue("@inversion", SqlDbType.Char).Value = obj.Inversion
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Codreturn = cmd.Parameters("@codreturn").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_RegistrarAbonoCaja(name As String, obj As CoMovInventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codcta", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@fdocumento", SqlDbType.Date).Value = obj.FechaDocumento
                .AddWithValue("@fpago", SqlDbType.Date).Value = obj.Fpago
                .AddWithValue("@codtipodoc", SqlDbType.Int).Value = obj.CodTipoDoc
                .AddWithValue("@nrodoc", SqlDbType.VarChar).Value = obj.NumeroDocumento
                .AddWithValue("@responsable", SqlDbType.Char).Value = obj.Dniresponsable
                .AddWithValue("@ruc", SqlDbType.Char).Value = obj.Ruc
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.DNIUsuario
                .AddWithValue("@codcm", SqlDbType.Int).Value = obj.Codcm
                .AddWithValue("@codfp", SqlDbType.Int).Value = obj.Codfp
                .AddWithValue("@nrodoc_referencia", SqlDbType.VarChar).Value = obj.Nrodocreferencia
                .AddWithValue("@observacion", SqlDbType.VarChar).Value = obj.Observacion
                .AddWithValue("@codtipcamb", SqlDbType.Int).Value = obj.CodTipoCambio
                .AddWithValue("@importe", SqlDbType.Money).Value = obj.Total
                .AddWithValue("@liquidado", SqlDbType.Char).Value = obj.Liquidado
                .AddWithValue("@codbanco", SqlDbType.Int).Value = obj.Codbanco
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Codreturn = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_RegistrarCerrarCaja(name As String, obj As CoMovInventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codcm", SqlDbType.Int).Value = obj.Codcm
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.DNIUsuario
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Codreturn = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_MantTransferencia(name As String, obj As CoMovInventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@codmov", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@dniuser", SqlDbType.VarChar).Value = obj.DNIUsuario
                .AddWithValue("@observacion", SqlDbType.VarChar).Value = obj.Observacion
                .Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_AnexarGastoOrdenesServicio(name As String, obj As CoMovInventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@codgasto", SqlDbType.Int).Value = obj.Codgasto
                .AddWithValue("@codos", SqlDbType.Int).Value = obj.Codingreso
                .Add("@msj", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

    Public Function Cd_Consultar(name As String, obj As CoMovInventario) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@producto", SqlDbType.VarChar).Value = obj.Producto
            da.SelectCommand.Parameters.AddWithValue("@proveedor", SqlDbType.VarChar).Value = obj.Proveedor
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.VarChar).Value = obj.TipoMovimiento
            da.SelectCommand.Parameters.AddWithValue("@f1", SqlDbType.Date).Value = obj.F1
            da.SelectCommand.Parameters.AddWithValue("@f2", SqlDbType.Date).Value = obj.F2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarCaja(name As String, obj As CoMovInventario) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@f1", SqlDbType.Date).Value = obj.F1
            da.SelectCommand.Parameters.AddWithValue("@f2", SqlDbType.Date).Value = obj.F2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarCajaPendientes(name As String) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            'da.SelectCommand.Parameters.AddWithValue("@f1", SqlDbType.Date).Value = obj.F1
            'da.SelectCommand.Parameters.AddWithValue("@f2", SqlDbType.Date).Value = obj.F2
            'da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarOrdenesServicios(name As String, obj As CoMovInventario) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@proyecto", SqlDbType.VarChar).Value = obj.Proyecto
            da.SelectCommand.Parameters.AddWithValue("@concepto", SqlDbType.VarChar).Value = obj.Concepto
            da.SelectCommand.Parameters.AddWithValue("@proveedor", SqlDbType.VarChar).Value = obj.Proveedor
            da.SelectCommand.Parameters.AddWithValue("@f1", SqlDbType.Date).Value = obj.F1
            da.SelectCommand.Parameters.AddWithValue("@f2", SqlDbType.Date).Value = obj.F2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.Parameters.AddWithValue("@tipocta", SqlDbType.VarChar).Value = obj.Tipocta
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarCtasAnexadasxCodigo(name As String, obj As CoMovInventario) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codanexado", SqlDbType.Int).Value = obj.Codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarAbonos(name As String, obj As CoMovInventario) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codcta", SqlDbType.Int).Value = obj.Codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarMovimientoCtaxCodigo(name As String, obj As CoMovInventario) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@cod", SqlDbType.Int).Value = obj.Codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function


    Public Function Cd_AperturaCaja(name As String, obj As CoMovInventario) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.DNIUsuario
                .AddWithValue("@mi", SqlDbType.Money).Value = obj.Total
                .AddWithValue("@observacion", SqlDbType.VarChar).Value = obj.Observacion
                .AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
                .AddWithValue("@codtc", SqlDbType.Int).Value = obj.CodTipoCambio
                .AddWithValue("@saldoanterior", SqlDbType.Money).Value = obj.Saldoanterior
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Codreturn = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function

End Class
