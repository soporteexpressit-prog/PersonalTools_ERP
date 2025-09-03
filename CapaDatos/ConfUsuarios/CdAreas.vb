Imports System.Data.SqlClient
Imports System.Net
Imports CapaObjetos

Public Class CdAreas
    Private con As New CdConexion
    Public Function Cd_Mantenimiento(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4
                With cmd.Parameters
                    .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                    .AddWithValue("@CodArea", SqlDbType.Int).Value = obj.Cod
                    .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                    .AddWithValue("@abrev", SqlDbType.VarChar).Value = obj.Abrev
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
        End Using
    End Function
    Public Function Cd_v1_MantenimientoDistrito(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                    .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                    .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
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
        End Using
    End Function

    Public Function Cd_v1_Mantenimiento(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                    .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                    .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                    .AddWithValue("@Ruc", SqlDbType.Char).Value = obj.Ruc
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
        End Using
    End Function
    Public Function Cd_ListarCampañasxRuc(name As String, obj As CoAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@ruc", SqlDbType.Char).Value = obj.Ruc
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar(name As String, obj As CoAreas) As DataTable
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
    Public Function Cd_v1_ListarDistritos(name As String, obj As CoAreas) As DataTable
        Dim dt As New DataTable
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
    Public Function Cd_v1_ConsultarSedes(name As String, obj As CoAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@ruc", SqlDbType.VarChar).Value = obj.Ruc
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_v1_ConsultarDataTable(name As String) As DataTable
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
    Public Function Cd_v1_ConsultarBancosxMoneda(name As String, codmoneda As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codmoneda", SqlDbType.Int).Value = codmoneda
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_ConsultarCodigoInternoDocumento(name As String, obj As CoAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codsubarea", SqlDbType.Int).Value = obj.Cod
            da.SelectCommand.Parameters.AddWithValue("@tipodocumento", SqlDbType.VarChar).Value = obj.Tipo
            da.SelectCommand.Parameters.AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

    Public Function Cd_v1_ConsultarCuentasContablesxCodigo(name As String, obj As CoAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_ConsultarSaldoCaja(name As String, obj As CoAreas) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
            da.SelectCommand.Parameters.AddWithValue("@codtipocambio", SqlDbType.Int).Value = obj.Codtipocambio
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function


    Public Function Cd_v1_MantenimientPptoxarea(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                    .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                    .AddWithValue("@codarea", SqlDbType.Int).Value = obj.Codarea
                    .AddWithValue("@periodo_inicio", SqlDbType.Date).Value = obj.Pinicio
                    .AddWithValue("@periodo_fin", SqlDbType.Date).Value = obj.Pfin
                    .AddWithValue("@user", SqlDbType.VarChar).Value = obj.User
                    .AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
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
        End Using
    End Function
    Public Function Cd_v1_ConsultarAprobacianesPendientes(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@dni", SqlDbType.Char).Value = obj.Dni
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
        End Using
    End Function
    Public Function Cd_MantenimientInventarioCorporativo(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@año", SqlDbType.Int).Value = obj.Año
                    .AddWithValue("@sede", SqlDbType.Int).Value = obj.Idlimite
                    .AddWithValue("@user", SqlDbType.Char).Value = obj.User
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
        End Using
    End Function
    Public Function Cd_UpdateInventarioCorporativo(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                    .AddWithValue("@valor", SqlDbType.Money).Value = obj.Valor
                    .AddWithValue("@co2", SqlDbType.Money).Value = obj.Tear_co2
                    .AddWithValue("@ch4", SqlDbType.Money).Value = obj.Tear_ch4
                    .AddWithValue("@n2o", SqlDbType.Money).Value = obj.Tear_n2o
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
        End Using
    End Function

    Public Function Cd_MantenimientAguasResiduales(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                    .AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
                    .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                    .AddWithValue("@fecha", SqlDbType.Date).Value = obj.Fecha
                    .AddWithValue("@tipo", SqlDbType.VarChar).Value = obj.Tipo
                    .AddWithValue("@cantidad", SqlDbType.Money).Value = obj.Cantidad
                    .AddWithValue("@unidadmedida", SqlDbType.VarChar).Value = obj.Unidadmedida
                    .AddWithValue("@pesokg", SqlDbType.Money).Value = obj.Pesokg

                    .AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                    .AddWithValue("@numguia_remision", SqlDbType.VarChar).Value = obj.Guiaremision
                    .AddWithValue("@numguia_transportista", SqlDbType.VarChar).Value = obj.Guiatransportista
                    .AddWithValue("@placa", SqlDbType.VarChar).Value = obj.Placa
                    .AddWithValue("@conductor", SqlDbType.VarChar).Value = obj.Conductor

                    .AddWithValue("@transporte", SqlDbType.VarChar).Value = obj.Transporte
                    .AddWithValue("@codarea_lugar", SqlDbType.Int).Value = obj.Codarealugar
                    .AddWithValue("@destino", SqlDbType.VarChar).Value = obj.Destino
                    .AddWithValue("@numconstancia", SqlDbType.VarChar).Value = obj.Constancia
                    .AddWithValue("@user_responsable", SqlDbType.VarChar).Value = obj.Userresponsable
                    .AddWithValue("@user_realizado", SqlDbType.VarChar).Value = obj.Userrealizado
                    .AddWithValue("@nombrearchivo", SqlDbType.VarChar).Value = obj.Nombrearchivo

                    If obj.GetArchivo() IsNot Nothing Then
                        .AddWithValue("@archivo", SqlDbType.VarBinary).Value = obj.GetArchivo()
                    Else
                        .Add("@archivo", SqlDbType.VarBinary).Value = DBNull.Value
                    End If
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
        End Using
    End Function
    Public Function Cd_MantenimientDocumentos(name As String, obj As CoDocumentos) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                    .AddWithValue("@coddoc", SqlDbType.Int).Value = obj.Id
                    .AddWithValue("@dniresponsable", SqlDbType.Char).Value = obj.DniResponsable
                    .AddWithValue("@fcreacion", SqlDbType.Date).Value = obj.FechaCreacion
                    .AddWithValue("@codsubarea", SqlDbType.VarChar).Value = obj.CodSubarea
                    .AddWithValue("@codgaprobador", SqlDbType.Money).Value = obj.CodGaprobador
                    .AddWithValue("@tipodocumento", SqlDbType.VarChar).Value = obj.TipoDocumento
                    .AddWithValue("@titulo", SqlDbType.VarChar).Value = obj.Titulo
                    .AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                    .AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
                    .AddWithValue("@palabraclave", SqlDbType.VarChar).Value = obj.PalabraClave
                    .AddWithValue("@tamaño", SqlDbType.VarChar).Value = obj.Tamaño
                    .AddWithValue("@extension", SqlDbType.VarChar).Value = obj.Extension
                    If obj.GetArchivo() IsNot Nothing Then
                        .AddWithValue("@archivo", SqlDbType.VarBinary).Value = obj.GetArchivo()
                    Else
                        .Add("@archivo", SqlDbType.VarBinary).Value = DBNull.Value
                    End If
                    .AddWithValue("@codsede", SqlDbType.Int).Value = obj.CodSede
                    .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.DniUser
                    .AddWithValue("@ruta", SqlDbType.VarChar).Value = obj.RutaArchivo
                    .AddWithValue("@tipoacceso", SqlDbType.VarChar).Value = obj.TipoAcceso
                    .AddWithValue("@numversion", SqlDbType.Int).Value = obj.Numversion
                    .AddWithValue("@coddocprincipal", SqlDbType.Int).Value = obj.CodDocPrincipal
                    .AddWithValue("@codigo_interno", SqlDbType.VarChar).Value = obj.CodigoInterno
                    .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                    .Add("@coderror", SqlDbType.Int).Direction = 2
                    .Add("@codreturn", SqlDbType.Int).Direction = 2
                End With
                cmd.ExecuteNonQuery()
                mensaje = cmd.Parameters("@msj").Value.ToString
                obj.CodigoError = cmd.Parameters("@coderror").Value.ToString
                obj.CodigoRetorno = cmd.Parameters("@codreturn").Value.ToString
                con.Salir()
                Return mensaje
            Catch ex As Exception
                Throw ex
            End Try
        End Using
    End Function
    Public Function Cd_MantenimientAprobacion(name As String, obj As CoDocumentos) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@coddoc", SqlDbType.Int).Value = obj.Id
                    .AddWithValue("@dniresponsable", SqlDbType.Char).Value = obj.DniResponsable
                    .AddWithValue("@comentario", SqlDbType.VarChar).Value = obj.Descripcion
                    .AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
                    .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                    .Add("@coderror", SqlDbType.Int).Direction = 2
                    .Add("@codreturn", SqlDbType.Int).Direction = 2
                End With
                cmd.ExecuteNonQuery()
                mensaje = cmd.Parameters("@msj").Value.ToString
                obj.CodigoError = cmd.Parameters("@coderror").Value.ToString
                obj.CodigoRetorno = cmd.Parameters("@codreturn").Value.ToString
                con.Salir()
                Return mensaje
            Catch ex As Exception
                Throw ex
            End Try
        End Using
    End Function
    Public Function Cd_Obtener_ultima_fecha_52_semanas(name As String, fecha As Date) As Date
        Dim mensaje As Date

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@fechainicio", SqlDbType.Date).Value = fecha
                    .Add("@fecha_fin", SqlDbType.DateTime).Direction = 2
                End With
                cmd.ExecuteNonQuery()
                mensaje = cmd.Parameters("@fecha_fin").Value.ToString
                con.Salir()
                Return mensaje
            Catch ex As Exception
                Throw ex
            End Try
        End Using
    End Function
    Public Function Cd_MtoProyeccionKilos(name As String, obj As CoAreas) As String
        Dim mensaje As String

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                    .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Cod
                    .AddWithValue("@codarea", SqlDbType.Int).Value = obj.Codarea
                    .AddWithValue("@codcampaña", SqlDbType.VarChar).Value = obj.Codcampaña
                    .AddWithValue("@periodo_inicio", SqlDbType.Date).Value = obj.Pinicio
                    .AddWithValue("@periodo_fin", SqlDbType.Date).Value = obj.Pfin
                    .AddWithValue("@user", SqlDbType.VarChar).Value = obj.User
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
        End Using
    End Function


    Public Function Cd_ObtenerSaldoCajaAnterior(name As String, obj As CoAreas) As Decimal
        Dim mensaje As Decimal

        Using cmd As New SqlCommand(name, con.con)

            Try
                con.Abrir()
                cmd.CommandType = 4

                With cmd.Parameters
                    .AddWithValue("@codmoneda", SqlDbType.Int).Value = obj.Cod
                    .Add("@saldo", SqlDbType.Money).Direction = 2
                End With
                cmd.ExecuteNonQuery()
                mensaje = cmd.Parameters("@saldo").Value.ToString
                con.Salir()
                Return mensaje
            Catch ex As Exception
                Throw ex
            End Try
        End Using
    End Function
End Class
