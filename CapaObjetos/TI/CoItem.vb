Public Class CoItem
    Private _dni_usuario As String
    Private _codmarca As Integer
    Private _codtipbien As Integer
    Private _garantia_vencidad As String
    Private _licantivirus_vencido As String
    Private _codtrazabilidad As Integer
    Private _kardex As String
    Private _codfundo As Integer

    Private _operacion As Integer
    Private _codigo As Integer
    Private _codcategorias As Integer
    Private _codmodelo As Integer
    Private _descripcion As String
    Private _caracteristia As String
    Private _color As String
    Private _serie As String
    Private _codigobarra_fabrica As String
    Private _codigobarra_inventario As String
    Private _fechaadquisicion As Date
    Private _fechagarantia As Date
    Private _fecharegistro As Date
    Private _urlfoto As String
    Private _numordencompra As String
    Private _observacion As String
    Private _estado As String
    Private _costocompradolar As Decimal
    Private _coderror As Integer

    Private _atipo As String
    Private _amotivo As String
    Private _aobservacion As String
    Private _acondicion As Integer
    Private _aubicacion As Integer
    Private _afecha As Date
    Private _adni_usuario As String
    Private _adni_rp As String
    Private _adni_rpa As String

    Private _numfactura As String
    Private _rucproveedor_facturacion As String
    Private _proveedor_facturacion As String
    Private _fecha_facturacion As Date

    Private _fechaman1 As Date
    Private _fechaman2 As Date
    Private _filttodos As Integer
    Private _fechaOrden As Date
    Private _codpresentacion As Integer
    Private _codalmacen As Integer
    Private _tipo As String
    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Codigo As Integer
        Get
            Return _codigo
        End Get
        Set(value As Integer)
            _codigo = value
        End Set
    End Property

    Public Property Codcategorias As Integer
        Get
            Return _codcategorias
        End Get
        Set(value As Integer)
            _codcategorias = value
        End Set
    End Property

    Public Property Codmodelo As Integer
        Get
            Return _codmodelo
        End Get
        Set(value As Integer)
            _codmodelo = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property

    Public Property Caracteristia As String
        Get
            Return _caracteristia
        End Get
        Set(value As String)
            _caracteristia = value
        End Set
    End Property

    Public Property Color As String
        Get
            Return _color
        End Get
        Set(value As String)
            _color = value
        End Set
    End Property

    Public Property Serie As String
        Get
            Return _serie
        End Get
        Set(value As String)
            _serie = value
        End Set
    End Property

    Public Property Codigobarra_fabrica As String
        Get
            Return _codigobarra_fabrica
        End Get
        Set(value As String)
            _codigobarra_fabrica = value
        End Set
    End Property

    Public Property Codigobarra_inventario As String
        Get
            Return _codigobarra_inventario
        End Get
        Set(value As String)
            _codigobarra_inventario = value
        End Set
    End Property

    Public Property Fechaadquisicion As Date
        Get
            Return _fechaadquisicion
        End Get
        Set(value As Date)
            _fechaadquisicion = value
        End Set
    End Property

    Public Property Fechagarantia As Date
        Get
            Return _fechagarantia
        End Get
        Set(value As Date)
            _fechagarantia = value
        End Set
    End Property

    Public Property Fecharegistro As Date
        Get
            Return _fecharegistro
        End Get
        Set(value As Date)
            _fecharegistro = value
        End Set
    End Property

    Public Property Urlfoto As String
        Get
            Return _urlfoto
        End Get
        Set(value As String)
            _urlfoto = value
        End Set
    End Property

    Public Property Numordencompra As String
        Get
            Return _numordencompra
        End Get
        Set(value As String)
            _numordencompra = value
        End Set
    End Property

    Public Property Observacion As String
        Get
            Return _observacion
        End Get
        Set(value As String)
            _observacion = value
        End Set
    End Property

    Public Property Estado As String
        Get
            Return _estado
        End Get
        Set(value As String)
            _estado = value
        End Set
    End Property

    Public Property Costocompradolar As Decimal
        Get
            Return _costocompradolar
        End Get
        Set(value As Decimal)
            _costocompradolar = value
        End Set
    End Property

    Public Property Coderror As Integer
        Get
            Return _coderror
        End Get
        Set(value As Integer)
            _coderror = value
        End Set
    End Property

    Public Property Codmarca As Integer
        Get
            Return _codmarca
        End Get
        Set(value As Integer)
            _codmarca = value
        End Set
    End Property

    Public Property Codtipbien As Integer
        Get
            Return _codtipbien
        End Get
        Set(value As Integer)
            _codtipbien = value
        End Set
    End Property

    Public Property Garantia_vencidad As String
        Get
            Return _garantia_vencidad
        End Get
        Set(value As String)
            _garantia_vencidad = value
        End Set
    End Property

    Public Property Licantivirus_vencido As String
        Get
            Return _licantivirus_vencido
        End Get
        Set(value As String)
            _licantivirus_vencido = value
        End Set
    End Property

    Public Property Dni_usuario As String
        Get
            Return _dni_usuario
        End Get
        Set(value As String)
            _dni_usuario = value
        End Set
    End Property

    Public Property Atipo As String
        Get
            Return _atipo
        End Get
        Set(value As String)
            _atipo = value
        End Set
    End Property

    Public Property Amotivo As String
        Get
            Return _amotivo
        End Get
        Set(value As String)
            _amotivo = value
        End Set
    End Property

    Public Property Aobservacion As String
        Get
            Return _aobservacion
        End Get
        Set(value As String)
            _aobservacion = value
        End Set
    End Property

    Public Property Acondicion As Integer
        Get
            Return _acondicion
        End Get
        Set(value As Integer)
            _acondicion = value
        End Set
    End Property

    Public Property Aubicacion As Integer
        Get
            Return _aubicacion
        End Get
        Set(value As Integer)
            _aubicacion = value
        End Set
    End Property

    Public Property Afecha As Date
        Get
            Return _afecha
        End Get
        Set(value As Date)
            _afecha = value
        End Set
    End Property

    Public Property Adni_usuario As String
        Get
            Return _adni_usuario
        End Get
        Set(value As String)
            _adni_usuario = value
        End Set
    End Property

    Public Property Adni_rp As String
        Get
            Return _adni_rp
        End Get
        Set(value As String)
            _adni_rp = value
        End Set
    End Property

    Public Property Adni_rpa As String
        Get
            Return _adni_rpa
        End Get
        Set(value As String)
            _adni_rpa = value
        End Set
    End Property

    Public Property Codtrazabilidad As Integer
        Get
            Return _codtrazabilidad
        End Get
        Set(value As Integer)
            _codtrazabilidad = value
        End Set
    End Property

    Public Property Kardex As String
        Get
            Return _kardex
        End Get
        Set(value As String)
            _kardex = value
        End Set
    End Property

    Public Property Codfundo As Integer
        Get
            Return _codfundo
        End Get
        Set(value As Integer)
            _codfundo = value
        End Set
    End Property

    Public Property Numfactura As String
        Get
            Return _numfactura
        End Get
        Set(value As String)
            _numfactura = value
        End Set
    End Property

    Public Property Rucproveedor_facturacion As String
        Get
            Return _rucproveedor_facturacion
        End Get
        Set(value As String)
            _rucproveedor_facturacion = value
        End Set
    End Property

    Public Property Proveedor_facturacion As String
        Get
            Return _proveedor_facturacion
        End Get
        Set(value As String)
            _proveedor_facturacion = value
        End Set
    End Property

    Public Property Fecha_facturacion As Date
        Get
            Return _fecha_facturacion
        End Get
        Set(value As Date)
            _fecha_facturacion = value
        End Set
    End Property

    Public Property Fechaman1 As Date
        Get
            Return _fechaman1
        End Get
        Set(value As Date)
            _fechaman1 = value
        End Set
    End Property

    Public Property Fechaman2 As Date
        Get
            Return _fechaman2
        End Get
        Set(value As Date)
            _fechaman2 = value
        End Set
    End Property

    Public Property Filttodos As Integer
        Get
            Return _filttodos
        End Get
        Set(value As Integer)
            _filttodos = value
        End Set
    End Property

    Public Property FechaOrden As Date
        Get
            Return _fechaOrden
        End Get
        Set(value As Date)
            _fechaOrden = value
        End Set
    End Property

    Public Property Codpresentacion As Integer
        Get
            Return _codpresentacion
        End Get
        Set(value As Integer)
            _codpresentacion = value
        End Set
    End Property

    Public Property Codalmacen As Integer
        Get
            Return _codalmacen
        End Get
        Set(value As Integer)
            _codalmacen = value
        End Set
    End Property

    Public Property Tipo As String
        Get
            Return _tipo
        End Get
        Set(value As String)
            _tipo = value
        End Set
    End Property
End Class
