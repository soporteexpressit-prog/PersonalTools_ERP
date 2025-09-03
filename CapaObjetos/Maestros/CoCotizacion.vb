Public Class CoCotizacion
    Private _operacion As Integer
    Private _id As Integer
    Private _no As String
    Private _mes_cierre As Integer
    Private _año_cierre As Integer
    Private _comprador_cod As String
    Private _ruc As String
    Private _proveedor As String
    Private _marca As String
    Private _precio_dolar As Decimal
    Private _flete As Decimal
    Private _condicion_pago As String
    Private _fecha_entrega As Date
    Private _coderror As Integer

    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property No As String
        Get
            Return _no
        End Get
        Set(value As String)
            _no = value
        End Set
    End Property

    Public Property Mes_cierre As Integer
        Get
            Return _mes_cierre
        End Get
        Set(value As Integer)
            _mes_cierre = value
        End Set
    End Property

    Public Property Año_cierre As Integer
        Get
            Return _año_cierre
        End Get
        Set(value As Integer)
            _año_cierre = value
        End Set
    End Property

    Public Property Comprador_cod As String
        Get
            Return _comprador_cod
        End Get
        Set(value As String)
            _comprador_cod = value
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

    Public Property Proveedor As String
        Get
            Return _proveedor
        End Get
        Set(value As String)
            _proveedor = value
        End Set
    End Property

    Public Property Marca As String
        Get
            Return _marca
        End Get
        Set(value As String)
            _marca = value
        End Set
    End Property

    Public Property Precio_dolar As Decimal
        Get
            Return _precio_dolar
        End Get
        Set(value As Decimal)
            _precio_dolar = value
        End Set
    End Property

    Public Property Flete As Decimal
        Get
            Return _flete
        End Get
        Set(value As Decimal)
            _flete = value
        End Set
    End Property

    Public Property Condicion_pago As String
        Get
            Return _condicion_pago
        End Get
        Set(value As String)
            _condicion_pago = value
        End Set
    End Property

    Public Property Fecha_entrega As Date
        Get
            Return _fecha_entrega
        End Get
        Set(value As Date)
            _fecha_entrega = value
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
End Class
