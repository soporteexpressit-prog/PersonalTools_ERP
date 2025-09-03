Public Class CoOtrosDatos
    Private _codigo As Integer
    Private _coditem As Integer
    Private _sistoperativo_original As String
    Private _sistoperativo_migrado As String
    Private _sistoperativo_serie As String
    Private _version_licencia_office As String
    Private _serie_licencia_office As String
    Private _proveedor_licencia_office As String
    Private _ruc_proveedor_licencia_office As String
    Private _factura_licencia_office As String
    Private _fecha_licencia_office As Date
    Private _numero_licencia_office As String
    Private _fecha_expiracion_licencia_antivirus As Date
    Private _proveedor_licencia_antivirus As String
    Private _ruc_licencia_antivirus As String
    Private _factura_licencia_antivirus As String
    Private _fecha_licencia_antiirus As Date
    Private _numero As String
    Private _imei As String
    Private _plan As String
    Private _costo_plan As Decimal
    Private _coderror As Integer

    Public Property Codigo As Integer
        Get
            Return _codigo
        End Get
        Set(value As Integer)
            _codigo = value
        End Set
    End Property

    Public Property Coditem As Integer
        Get
            Return _coditem
        End Get
        Set(value As Integer)
            _coditem = value
        End Set
    End Property

    Public Property Sistoperativo_original As String
        Get
            Return _sistoperativo_original
        End Get
        Set(value As String)
            _sistoperativo_original = value
        End Set
    End Property

    Public Property Sistoperativo_migrado As String
        Get
            Return _sistoperativo_migrado
        End Get
        Set(value As String)
            _sistoperativo_migrado = value
        End Set
    End Property

    Public Property Sistoperativo_serie As String
        Get
            Return _sistoperativo_serie
        End Get
        Set(value As String)
            _sistoperativo_serie = value
        End Set
    End Property

    Public Property Version_licencia_office As String
        Get
            Return _version_licencia_office
        End Get
        Set(value As String)
            _version_licencia_office = value
        End Set
    End Property

    Public Property Serie_licencia_office As String
        Get
            Return _serie_licencia_office
        End Get
        Set(value As String)
            _serie_licencia_office = value
        End Set
    End Property

    Public Property Proveedor_licencia_office As String
        Get
            Return _proveedor_licencia_office
        End Get
        Set(value As String)
            _proveedor_licencia_office = value
        End Set
    End Property

    Public Property Ruc_proveedor_licencia_office As String
        Get
            Return _ruc_proveedor_licencia_office
        End Get
        Set(value As String)
            _ruc_proveedor_licencia_office = value
        End Set
    End Property

    Public Property Factura_licencia_office As String
        Get
            Return _factura_licencia_office
        End Get
        Set(value As String)
            _factura_licencia_office = value
        End Set
    End Property

    Public Property Fecha_licencia_office As Date
        Get
            Return _fecha_licencia_office
        End Get
        Set(value As Date)
            _fecha_licencia_office = value
        End Set
    End Property

    Public Property Numero_licencia_office As String
        Get
            Return _numero_licencia_office
        End Get
        Set(value As String)
            _numero_licencia_office = value
        End Set
    End Property

    Public Property Fecha_expiracion_licencia_antivirus As Date
        Get
            Return _fecha_expiracion_licencia_antivirus
        End Get
        Set(value As Date)
            _fecha_expiracion_licencia_antivirus = value
        End Set
    End Property

    Public Property Proveedor_licencia_antivirus As String
        Get
            Return _proveedor_licencia_antivirus
        End Get
        Set(value As String)
            _proveedor_licencia_antivirus = value
        End Set
    End Property

    Public Property Ruc_licencia_antivirus As String
        Get
            Return _ruc_licencia_antivirus
        End Get
        Set(value As String)
            _ruc_licencia_antivirus = value
        End Set
    End Property

    Public Property Factura_licencia_antivirus As String
        Get
            Return _factura_licencia_antivirus
        End Get
        Set(value As String)
            _factura_licencia_antivirus = value
        End Set
    End Property

    Public Property Fecha_licencia_antiirus As Date
        Get
            Return _fecha_licencia_antiirus
        End Get
        Set(value As Date)
            _fecha_licencia_antiirus = value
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

    Public Property Numero As String
        Get
            Return _numero
        End Get
        Set(value As String)
            _numero = value
        End Set
    End Property

    Public Property Imei As String
        Get
            Return _imei
        End Get
        Set(value As String)
            _imei = value
        End Set
    End Property

    Public Property Plan As String
        Get
            Return _plan
        End Get
        Set(value As String)
            _plan = value
        End Set
    End Property

    Public Property Costo_plan As Decimal
        Get
            Return _costo_plan
        End Get
        Set(value As Decimal)
            _costo_plan = value
        End Set
    End Property
End Class
