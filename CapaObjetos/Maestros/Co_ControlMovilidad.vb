Public Class Co_ControlMovilidad
    Private _operacion As Integer
    Private _placa As String
    Private _estado_gps As String
    Private _fecha_instal_gps As Date
    Private _tipo As String
    Private _soat_fechavenc As Date
    Private _revisiontecn_fechavenc As Date
    Private _dniusuario As String
    Private _coderror As Integer
    Private _ruc As String
    Private _razon_social As String
    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Placa As String
        Get
            Return _placa
        End Get
        Set(value As String)
            _placa = value
        End Set
    End Property

    Public Property Estado_gps As String
        Get
            Return _estado_gps
        End Get
        Set(value As String)
            _estado_gps = value
        End Set
    End Property

    Public Property Fecha_instal_gps As Date
        Get
            Return _fecha_instal_gps
        End Get
        Set(value As Date)
            _fecha_instal_gps = value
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

    Public Property Soat_fechavenc As Date
        Get
            Return _soat_fechavenc
        End Get
        Set(value As Date)
            _soat_fechavenc = value
        End Set
    End Property

    Public Property Revisiontecn_fechavenc As Date
        Get
            Return _revisiontecn_fechavenc
        End Get
        Set(value As Date)
            _revisiontecn_fechavenc = value
        End Set
    End Property

    Public Property Dniusuario As String
        Get
            Return _dniusuario
        End Get
        Set(value As String)
            _dniusuario = value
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

    Public Property Ruc As String
        Get
            Return _ruc
        End Get
        Set(value As String)
            _ruc = value
        End Set
    End Property

    Public Property Razon_social As String
        Get
            Return _razon_social
        End Get
        Set(value As String)
            _razon_social = value
        End Set
    End Property
End Class
