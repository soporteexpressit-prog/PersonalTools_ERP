Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdCapacitacion
    Private con As New CdConexion
    Public Function Cd_Registrar(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@ubicacion", SqlDbType.VarChar).Value = obj.Ubicacion
                .AddWithValue("@idcentro_capacitacion", SqlDbType.VarChar).Value = obj.Idcentrocapacitacion
                .AddWithValue("@centro_capacitacion", SqlDbType.VarChar).Value = obj.Centrocapacitacion
                .AddWithValue("@idtipo_curso", SqlDbType.VarChar).Value = obj.Idtipocurso
                .AddWithValue("@tipo_curso", SqlDbType.VarChar).Value = obj.Tipocurso
                .AddWithValue("@curso", SqlDbType.VarChar).Value = obj.Curso
                .AddWithValue("@detalle_curso", SqlDbType.VarChar).Value = obj.Detalle
                .AddWithValue("@expositor", SqlDbType.VarChar).Value = obj.Expositor
                .AddWithValue("@duracion_horas", SqlDbType.Decimal).Value = obj.Duracion_horas
                .AddWithValue("@fecha_inicio", SqlDbType.DateTime).Value = obj.Fechainicio
                .AddWithValue("@fecha_fin", SqlDbType.DateTime).Value = obj.Fechafin
                .AddWithValue("@lista_dni", SqlDbType.VarChar).Value = obj.Lista_dni
                .AddWithValue("@costo", SqlDbType.Decimal).Value = obj.Costo
                .AddWithValue("@presupuesto", SqlDbType.Decimal).Value = obj.Presupuesto
                .AddWithValue("@cantidad", SqlDbType.Int).Value = obj.Cantidad
                .AddWithValue("@dni_generico", SqlDbType.VarChar).Value = obj.Dni_generico
                .AddWithValue("@sexo", SqlDbType.VarChar).Value = obj.Sexo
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
    Public Function Cd_v1_RegistrarQueja(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@dniemisor", SqlDbType.Char).Value = obj.Dniemisor
                .AddWithValue("@dnisolicitante", SqlDbType.Char).Value = obj.Dnisolicitante
                .AddWithValue("@codsede", SqlDbType.Int).Value = obj.Codsede
                .AddWithValue("@codcomunidad", SqlDbType.Int).Value = obj.Codcomunidad
                .AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@medio_recepcion", SqlDbType.VarChar).Value = obj.Mediorecepcion
                .AddWithValue("@tipo_queja1", SqlDbType.VarChar).Value = obj.Tipoqueja1
                .AddWithValue("@tipo_queja2", SqlDbType.VarChar).Value = obj.Tipoqueja2
                .AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fecha1
                .AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fecha2
                .AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
                .AddWithValue("@derivado", SqlDbType.VarChar).Value = obj.Derivado
                .AddWithValue("@respuesta", SqlDbType.VarChar).Value = obj.Respuesta
                .AddWithValue("@comentario", SqlDbType.VarChar).Value = obj.Comentario
                .AddWithValue("@fecha3", SqlDbType.Date).Value = obj.Fecha3
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.Dniuser
                .AddWithValue("@rucempresa", SqlDbType.Char).Value = obj.Rucempresa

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
    Public Function Cd_v1_RegistrarEjecucionPpto(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@fecha", SqlDbType.Date).Value = obj.Fecha1
                .AddWithValue("@codpa", SqlDbType.Int).Value = obj.Codpa
                .AddWithValue("@programaid", SqlDbType.Int).Value = obj.Programaid
                .AddWithValue("@dniemisor", SqlDbType.Char).Value = obj.Dniemisor
                .AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@tipodoc", SqlDbType.VarChar).Value = obj.Tipodocumento
                .AddWithValue("@documento", SqlDbType.VarChar).Value = obj.Documento
                .AddWithValue("@importe", SqlDbType.Money).Value = obj.Importe
                .AddWithValue("@numpersonas", SqlDbType.Int).Value = obj.Numpersonas
                .AddWithValue("@dniuser", SqlDbType.Char).Value = obj.Dniuser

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
    Public Function Cd_v1_EliminarDatosQueja(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codqueja", SqlDbType.Int).Value = obj.Codigo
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
    Public Function Cd_v1_EliminarDatosMovCta(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codos", SqlDbType.Int).Value = obj.Codigo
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
    Public Function Cd_v1_EliminarUsuariosDescarga(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@coddoc", SqlDbType.Int).Value = obj.Codigo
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
    Public Function Cd_v1_EliminarDatosEjecucionPpto(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Codigo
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
    Public Function Cd_v1_RegUserDescargaDocumental(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String = ""
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@coddoc", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@dniemisor", SqlDbType.Char).Value = obj.Dniuser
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
    Public Function Cd_v1_RegTestigoQueja(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codqueja", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@dniemisor", SqlDbType.Char).Value = obj.Dniuser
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
    Public Function Cd_v1_RegEvidenciaQueja(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codqueja", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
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
    Public Function Cd_v1_RegArchivosQueja(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codqueja", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@nombre", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@extencion", SqlDbType.VarChar).Value = obj.Extension
                .AddWithValue("@archivo", SqlDbType.VarBinary).Value = obj.GetArchivo()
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
    Public Function Cd_v1_RegArchivosMovCta(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codos", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@tipo", SqlDbType.VarChar).Value = obj.Tipo_archivo
                .AddWithValue("@nombre", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@extencion", SqlDbType.VarChar).Value = obj.Extension
                .AddWithValue("@archivo", SqlDbType.VarBinary).Value = obj.GetArchivo()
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
    Public Function Cd_v1_RegArchivosEjecucionPpto(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@nombre", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@extencion", SqlDbType.VarChar).Value = obj.Extension
                .AddWithValue("@archivo", SqlDbType.VarBinary).Value = obj.GetArchivo()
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
    Public Function Cd_Cons_tablas_maestras() As DataSet

        Try
            con.Abrir()
            Dim query As String = String.Format("
            select CodArea as idcentro_capacitacion,Descripcion from tbAreas;
            select codcurso as IDTIPOCURSO,DESCRIPCION from v1_tbcursos")
            Dim da As New SqlDataAdapter(query, con.con)
            Dim ds As DataSet = New DataSet()
            da.Fill(ds)
            Return ds
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
    End Function
    Public Function Cd_Cons_capacitadores(name As String) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 300
            'da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechainicio
            'da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechafin
            'da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_Capacitaciones(name As String, obj As Co_Capacitacion) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 300
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechainicio
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechafin
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.Int).Value = obj.Todos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_Listar_Quejas(name As String, obj As Co_Capacitacion) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.CommandTimeout = 300
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechainicio
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechafin
            da.SelectCommand.Parameters.AddWithValue("@rucempresa", SqlDbType.Char).Value = obj.Rucempresa
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_EliminarCapaciaciones(name As String, obj As Co_Capacitacion) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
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

End Class
