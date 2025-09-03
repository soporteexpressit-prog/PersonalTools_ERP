Imports System.Data.SqlClient
Imports CapaObjetos

Public Class CdItem
    Private con As New CdConexion

    Public Function Cd_v1_Listar_SeguimientoAprobaciones(name As String, coddoc As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@coddoc", SqlDbType.Int).Value = coddoc
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_v1_Listar_Conceptos_x_Ppto(name As String, codppto As Integer) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codppto", SqlDbType.Int).Value = codppto
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Mantenimiento(name As String, obj As CoItem) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@CodCategoria", SqlDbType.Int).Value = obj.Codcategorias
                .AddWithValue("@CodModelo", SqlDbType.Int).Value = obj.Codmodelo
                .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@Caracteristicas", SqlDbType.VarChar).Value = obj.Caracteristia
                .AddWithValue("@Color", SqlDbType.VarChar).Value = obj.Color
                .AddWithValue("@Serie", SqlDbType.VarChar).Value = obj.Serie
                .AddWithValue("@CodigoBarrasFabrica", SqlDbType.VarChar).Value = obj.Codigobarra_fabrica
                .AddWithValue("@CodigoBarrasInventario", SqlDbType.VarChar).Value = obj.Codigobarra_inventario
                .AddWithValue("@FechaAdquisicion", SqlDbType.Date).Value = obj.Fechaadquisicion
                .AddWithValue("@FechaGarantia", SqlDbType.Date).Value = obj.Fechagarantia
                .AddWithValue("@FechaRegistro", SqlDbType.Date).Value = obj.Fecharegistro
                .AddWithValue("@UrlFoto", SqlDbType.VarChar).Value = obj.Urlfoto
                .AddWithValue("@NumOrdenCompra", SqlDbType.VarChar).Value = obj.Numordencompra
                .AddWithValue("@Observacion", SqlDbType.VarChar).Value = obj.Observacion
                .AddWithValue("@Estado", SqlDbType.VarChar).Value = obj.Estado
                .AddWithValue("@CostoCompraDolar", SqlDbType.Decimal).Value = obj.Costocompradolar
                .AddWithValue("@dni_usuario", SqlDbType.VarChar).Value = obj.Dni_usuario
                .AddWithValue("@num_factura", SqlDbType.VarChar).Value = obj.Numfactura
                .AddWithValue("@rucproveedor", SqlDbType.VarChar).Value = obj.Rucproveedor_facturacion
                .AddWithValue("@proveedor", SqlDbType.VarChar).Value = obj.Proveedor_facturacion
                .AddWithValue("@fecha_facturacion", SqlDbType.Date).Value = obj.Fecha_facturacion
                .AddWithValue("@fecha_orden", SqlDbType.Date).Value = obj.FechaOrden
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Codigo = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_MantenimientoInventario(name As String, obj As CoItem) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@CodCategoria", SqlDbType.Int).Value = obj.Codcategorias
                .AddWithValue("@CodModelo", SqlDbType.Int).Value = obj.Codmodelo
                .AddWithValue("@Descripcion", SqlDbType.VarChar).Value = obj.Descripcion
                .AddWithValue("@Caracteristicas", SqlDbType.VarChar).Value = obj.Caracteristia
                .AddWithValue("@Color", SqlDbType.VarChar).Value = obj.Color
                .AddWithValue("@Serie", SqlDbType.VarChar).Value = obj.Serie
                .AddWithValue("@CodigoBarrasFabrica", SqlDbType.VarChar).Value = obj.Codigobarra_fabrica
                .AddWithValue("@CodigoBarrasInventario", SqlDbType.VarChar).Value = obj.Codigobarra_inventario
                .AddWithValue("@FechaAdquisicion", SqlDbType.Date).Value = obj.Fechaadquisicion
                .AddWithValue("@FechaGarantia", SqlDbType.Date).Value = obj.Fechagarantia
                .AddWithValue("@FechaRegistro", SqlDbType.Date).Value = obj.Fecharegistro
                .AddWithValue("@UrlFoto", SqlDbType.VarChar).Value = obj.Urlfoto
                .AddWithValue("@NumOrdenCompra", SqlDbType.VarChar).Value = obj.Numordencompra
                .AddWithValue("@Observacion", SqlDbType.VarChar).Value = obj.Observacion
                .AddWithValue("@Estado", SqlDbType.VarChar).Value = obj.Estado
                .AddWithValue("@CostoCompraDolar", SqlDbType.Decimal).Value = obj.Costocompradolar
                .AddWithValue("@dni_usuario", SqlDbType.VarChar).Value = obj.Dni_usuario
                .AddWithValue("@num_factura", SqlDbType.VarChar).Value = obj.Numfactura
                .AddWithValue("@rucproveedor", SqlDbType.VarChar).Value = obj.Rucproveedor_facturacion
                .AddWithValue("@proveedor", SqlDbType.VarChar).Value = obj.Proveedor_facturacion
                .AddWithValue("@fecha_facturacion", SqlDbType.Date).Value = obj.Fecha_facturacion
                .AddWithValue("@fecha_orden", SqlDbType.Date).Value = obj.FechaOrden
                .AddWithValue("@codpresentacion", SqlDbType.Int).Value = obj.Codpresentacion
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Codigo = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_ModificacionItem(name As String, codigo As Integer, codcondicion As Integer, codfundo As Integer, codubicacion As Integer, nombreequipo As String, fechaultmovimiento As Date) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .AddWithValue("@codigo", SqlDbType.Int).Value = codigo
                .AddWithValue("@codcondicion", SqlDbType.Int).Value = codcondicion
                .AddWithValue("@codfundo", SqlDbType.Int).Value = codfundo
                .AddWithValue("@codubicacion", SqlDbType.Int).Value = codubicacion
                .AddWithValue("@nombre_equipo", SqlDbType.VarChar).Value = nombreequipo
                .AddWithValue("@fecha_ult_movimiento", SqlDbType.VarChar).Value = fechaultmovimiento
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
    Public Function Cd_ObtenerUltimoCodigoItem(name As String, obj As CoItem) As String
        Dim mensaje As String = ""
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4

            With cmd.Parameters
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            obj.Codigo = cmd.Parameters("@codreturn").Value
            mensaje = obj.Codigo.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_ListarProductoStock(name As String, obj As CoItem) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.Parameters.AddWithValue("@codcategoria", SqlDbType.Int).Value = obj.Codcategorias
            da.SelectCommand.Parameters.AddWithValue("@codmodelo", SqlDbType.Int).Value = obj.Codmodelo
            da.SelectCommand.Parameters.AddWithValue("@codmarca", SqlDbType.Int).Value = obj.Codmarca
            da.SelectCommand.Parameters.AddWithValue("@codtipobien", SqlDbType.Int).Value = obj.Codtipbien
            da.SelectCommand.Parameters.AddWithValue("@codalm", SqlDbType.Int).Value = obj.Codalmacen
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ListarConceptosOrdenServicios(name As String, obj As CoItem) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.Parameters.AddWithValue("@tipo", SqlDbType.VarChar).Value = obj.Tipo

            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ObtenerPresentacionProducto(name As String, obj As CoItem) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@codprod", SqlDbType.Int).Value = obj.Codigo
            da.SelectCommand.Parameters.AddWithValue("@codalm", SqlDbType.Int).Value = obj.Codalmacen
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ListarItem(name As String, obj As CoItem) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.Parameters.AddWithValue("@codcategoria", SqlDbType.Int).Value = obj.Codcategorias
            da.SelectCommand.Parameters.AddWithValue("@codmodelo", SqlDbType.Int).Value = obj.Codmodelo
            da.SelectCommand.Parameters.AddWithValue("@codmarca", SqlDbType.Int).Value = obj.Codmarca
            da.SelectCommand.Parameters.AddWithValue("@codtipobien", SqlDbType.Int).Value = obj.Codtipbien
            da.SelectCommand.Parameters.AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
            da.SelectCommand.Parameters.AddWithValue("@garantia", SqlDbType.VarChar).Value = obj.Garantia_vencidad
            da.SelectCommand.Parameters.AddWithValue("@licencia_antivirus", SqlDbType.VarChar).Value = obj.Licantivirus_vencido
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechaman1
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechaman2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Filttodos
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar(name As String, obj As CoItem) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@valor", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.Parameters.AddWithValue("@codcategoria", SqlDbType.Int).Value = obj.Codcategorias
            da.SelectCommand.Parameters.AddWithValue("@codmodelo", SqlDbType.Int).Value = obj.Codmodelo
            da.SelectCommand.Parameters.AddWithValue("@codmarca", SqlDbType.Int).Value = obj.Codmarca
            da.SelectCommand.Parameters.AddWithValue("@codtipobien", SqlDbType.Int).Value = obj.Codtipbien
            da.SelectCommand.Parameters.AddWithValue("@estado", SqlDbType.VarChar).Value = obj.Estado
            da.SelectCommand.Parameters.AddWithValue("@garantia", SqlDbType.VarChar).Value = obj.Garantia_vencidad
            da.SelectCommand.Parameters.AddWithValue("@licencia_antivirus", SqlDbType.VarChar).Value = obj.Licantivirus_vencido
            da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechaman1
            da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechaman2
            da.SelectCommand.Parameters.AddWithValue("@todos", SqlDbType.Int).Value = obj.Filttodos
            da.SelectCommand.Parameters.AddWithValue("@codalmacen", SqlDbType.Int).Value = obj.Codalmacen
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_ConsultarKardexProducto(name As String, obj As CoItem) As DataSet
        Dim dt As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@fecha", SqlDbType.Date).Value = obj.Fechaman1
            da.SelectCommand.Parameters.AddWithValue("@idprodpres", SqlDbType.Int).Value = obj.Codigo
            da.SelectCommand.Parameters.AddWithValue("@codalmacen", SqlDbType.Int).Value = obj.Codalmacen
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_ControlIS(name As String, obj As CoItem) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            'da.SelectCommand.Parameters.AddWithValue("@fecha1", SqlDbType.Date).Value = obj.Fechaman1
            'da.SelectCommand.Parameters.AddWithValue("@fecha2", SqlDbType.Date).Value = obj.Fechaman2
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function
    Public Function Cd_Listar_x_codigo(name As String, obj As CoItem) As DataTable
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
    Public Function Cd_v1_Listar_DataSet(name As String, obj As CoItem) As DataSet
        Dim dt As New DataSet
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
    Public Function Cd_Mantenimiento_OtrosDatos(name As String, obj As CoOtrosDatos) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Codigo
                .AddWithValue("@CodItem", SqlDbType.Int).Value = obj.Coditem
                .AddWithValue("@sistoperativo_original", SqlDbType.VarChar).Value = obj.Sistoperativo_original
                .AddWithValue("@sistoperativo_migrado", SqlDbType.VarChar).Value = obj.Sistoperativo_migrado
                .AddWithValue("@sistoperativo_serie", SqlDbType.VarChar).Value = obj.Sistoperativo_serie
                .AddWithValue("@version_licencia_office", SqlDbType.VarChar).Value = obj.Version_licencia_office
                .AddWithValue("@serie_licencia_office", SqlDbType.VarChar).Value = obj.Serie_licencia_office
                .AddWithValue("@proveedor_licencia_office", SqlDbType.VarChar).Value = obj.Proveedor_licencia_office
                .AddWithValue("@ruc_proveedor_licencia_office", SqlDbType.VarChar).Value = obj.Ruc_proveedor_licencia_office
                .AddWithValue("@factura_licencia_office", SqlDbType.VarChar).Value = obj.Factura_licencia_office
                .AddWithValue("@fecha_licencia_office", SqlDbType.Date).Value = obj.Fecha_licencia_office
                .AddWithValue("@numero_licencia_office", SqlDbType.VarChar).Value = obj.Numero_licencia_office
                .AddWithValue("@fecha_expiracion_licencia_antivirus", SqlDbType.Date).Value = obj.Fecha_expiracion_licencia_antivirus
                .AddWithValue("@proveedor_licencia_antivirus", SqlDbType.VarChar).Value = obj.Proveedor_licencia_antivirus
                .AddWithValue("@ruc_licencia_antivirus", SqlDbType.VarChar).Value = obj.Ruc_licencia_antivirus
                .AddWithValue("@factura_licencia_antivirus", SqlDbType.VarChar).Value = obj.Factura_licencia_antivirus
                .AddWithValue("@fecha_licencia_antiirus", SqlDbType.Date).Value = obj.Fecha_licencia_antiirus
                .AddWithValue("@numero", SqlDbType.VarChar).Value = obj.Numero
                .AddWithValue("@imei", SqlDbType.VarChar).Value = obj.Imei
                .AddWithValue("@plan", SqlDbType.VarChar).Value = obj.Plan
                .AddWithValue("@costo_plan", SqlDbType.Decimal).Value = obj.Costo_plan
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Codigo = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_Mantenimiento_Trazabilidad(name As String, obj As CoItem) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = 0
                .AddWithValue("@CodigoItem", SqlDbType.VarChar).Value = obj.Codigo
                .AddWithValue("@Tipo", SqlDbType.VarChar).Value = obj.Atipo
                .AddWithValue("@Motivo", SqlDbType.VarChar).Value = obj.Amotivo
                .AddWithValue("@Observacion", SqlDbType.VarChar).Value = obj.Aobservacion
                .AddWithValue("@Fecha", SqlDbType.VarChar).Value = obj.Afecha
                .AddWithValue("@dni_usuario", SqlDbType.VarChar).Value = obj.Adni_usuario
                .AddWithValue("@dni_rp", SqlDbType.VarChar).Value = obj.Adni_rp
                .AddWithValue("@dni_rpa", SqlDbType.VarChar).Value = obj.Adni_rpa
                .AddWithValue("@CodigoCondicion", SqlDbType.Date).Value = obj.Acondicion
                .AddWithValue("@CodigoUbicacion", SqlDbType.VarChar).Value = obj.Aubicacion
                .AddWithValue("@kardex", SqlDbType.VarChar).Value = obj.Kardex
                .AddWithValue("@codfundo", SqlDbType.Int).Value = obj.Codfundo
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Codigo = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_Mantenimiento_Adicional(name As String, obj As CoAdicional) As String
        Dim mensaje As String
        Dim cmd As New SqlCommand(name, con.con)
        Try
            con.Abrir()
            cmd.CommandType = 4
            With cmd.Parameters
                .AddWithValue("@operacion", SqlDbType.Int).Value = obj.Operacion
                .AddWithValue("@Codigo", SqlDbType.Int).Value = obj.Cod
                .AddWithValue("@CodItem", SqlDbType.Int).Value = obj.Coditem
                .AddWithValue("@CodModelo", SqlDbType.Int).Value = obj.Codmodelo
                .AddWithValue("@serie", SqlDbType.VarChar).Value = obj.Serie
                .AddWithValue("@caracteristicas", SqlDbType.VarChar).Value = obj.Caracteristica
                .AddWithValue("@orden", SqlDbType.VarChar).Value = obj.Orden
                .AddWithValue("@fecha_orden", SqlDbType.Date).Value = obj.Fechaorden
                .Add("@msj", SqlDbType.VarChar, 100).Direction = 2
                .Add("@coderror", SqlDbType.Int).Direction = 2
                .Add("@codreturn", SqlDbType.Int).Direction = 2
            End With
            cmd.ExecuteNonQuery()
            mensaje = cmd.Parameters("@msj").Value.ToString
            obj.Coderror = cmd.Parameters("@coderror").Value.ToString
            obj.Coditem = cmd.Parameters("@codreturn").Value.ToString
            con.Salir()
            Return mensaje
        Catch ex As Exception
            Throw ex
        End Try
    End Function
    Public Function Cd_Listar_otros_datos_x_codigo(name As String, obj As CoOtrosDatos) As DataTable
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
    Public Function Cd_Ver_Dataset_x_codigo(name As String, obj As CoItem) As DataSet
        Dim ds As New DataSet
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@coditem", SqlDbType.Int).Value = obj.Codigo
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(ds)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return ds
    End Function
    Public Function Cd_Listar_DataTable(name As String) As DataTable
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

    Public Function Cd_Listar_proveedores_nav(name As String, obj As CoItem) As DataTable
        Dim dt As New DataTable
        Try
            con.Abrir()
            Dim da As New SqlDataAdapter(name, con.con)
            da.SelectCommand.CommandType = 4
            da.SelectCommand.Parameters.AddWithValue("@descripcion", SqlDbType.VarChar).Value = obj.Descripcion
            da.SelectCommand.ExecuteNonQuery()
            da.Fill(dt)
        Catch ex As Exception
            Throw ex
        End Try
        con.Salir()
        Return dt
    End Function

End Class
