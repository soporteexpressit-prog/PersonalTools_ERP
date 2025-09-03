Public Class Co_Ransa
    Private _codigo As Integer
    Private _cdr As String
    Private _rc As String
    Private _guia As String
    Private _fecha As Date
    Private _orden As String
    Private _almacen As String
    Private _ruc As String
    Private _razonsocial As String
    Private _codprod As String
    Private _producto As String
    Private _unidadmedida As String
    Private _cantidad As Decimal
    Private _costodolar As Decimal
    Private _unidadnegocio As String
    Private _codconsumidor As String
    Private _consumidor As String
    Private _tipo As String
    Private _user_reg As String

    Private _idreturn As Integer
    Private _msj As String

    Private _fecha1 As Date
    Private _fecha2 As Date

    Public Property Codigo As Integer
        Get
            Return _codigo
        End Get
        Set(value As Integer)
            _codigo = value
        End Set
    End Property

    Public Property Cdr As String
        Get
            Return _cdr
        End Get
        Set(value As String)
            _cdr = value
        End Set
    End Property

    Public Property Rc As String
        Get
            Return _rc
        End Get
        Set(value As String)
            _rc = value
        End Set
    End Property

    Public Property Guia As String
        Get
            Return _guia
        End Get
        Set(value As String)
            _guia = value
        End Set
    End Property

    Public Property Fecha As Date
        Get
            Return _fecha
        End Get
        Set(value As Date)
            _fecha = value
        End Set
    End Property

    Public Property Orden As String
        Get
            Return _orden
        End Get
        Set(value As String)
            _orden = value
        End Set
    End Property

    Public Property Almacen As String
        Get
            Return _almacen
        End Get
        Set(value As String)
            _almacen = value
        End Set
    End Property

    Public Property Ruc As String
        Get
            Return _ruc
        End Get
        Set(value As String)
            _ruc = value
        End Set
    End Property

    Public Property Razonsocial As String
        Get
            Return _razonsocial
        End Get
        Set(value As String)
            _razonsocial = value
        End Set
    End Property

    Public Property Codprod As String
        Get
            Return _codprod
        End Get
        Set(value As String)
            _codprod = value
        End Set
    End Property

    Public Property Producto As String
        Get
            Return _producto
        End Get
        Set(value As String)
            _producto = value
        End Set
    End Property

    Public Property Unidadmedida As String
        Get
            Return _unidadmedida
        End Get
        Set(value As String)
            _unidadmedida = value
        End Set
    End Property

    Public Property Cantidad As Decimal
        Get
            Return _cantidad
        End Get
        Set(value As Decimal)
            _cantidad = value
        End Set
    End Property

    Public Property Costodolar As Decimal
        Get
            Return _costodolar
        End Get
        Set(value As Decimal)
            _costodolar = value
        End Set
    End Property

    Public Property Unidadnegocio As String
        Get
            Return _unidadnegocio
        End Get
        Set(value As String)
            _unidadnegocio = value
        End Set
    End Property

    Public Property Codconsumidor As String
        Get
            Return _codconsumidor
        End Get
        Set(value As String)
            _codconsumidor = value
        End Set
    End Property

    Public Property Consumidor As String
        Get
            Return _consumidor
        End Get
        Set(value As String)
            _consumidor = value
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

    Public Property User_reg As String
        Get
            Return _user_reg
        End Get
        Set(value As String)
            _user_reg = value
        End Set
    End Property

    Public Property Idreturn As Integer
        Get
            Return _idreturn
        End Get
        Set(value As Integer)
            _idreturn = value
        End Set
    End Property

    Public Property Msj As String
        Get
            Return _msj
        End Get
        Set(value As String)
            _msj = value
        End Set
    End Property

    Public Property Fecha1 As Date
        Get
            Return _fecha1
        End Get
        Set(value As Date)
            _fecha1 = value
        End Set
    End Property

    Public Property Fecha2 As Date
        Get
            Return _fecha2
        End Get
        Set(value As Date)
            _fecha2 = value
        End Set
    End Property
End Class
