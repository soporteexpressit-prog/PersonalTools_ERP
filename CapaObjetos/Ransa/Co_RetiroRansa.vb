Public Class Co_RetiroRansa
    Private _id As Integer
    Private _guia As String
    Private _fprogramada As Date
    Private _estiba As String
    Private _traslado As String
    Private _puntopartida As String
    Private _fundo As String
    Private _destino_final As String
    Private _ruc_transp As String
    Private _razonsocial As String
    Private _chofer As String
    Private _brevete As String
    Private _placa As String
    Private _carreta As String
    Private _estado As String

    Private _idreturn As Integer
    Private _msj As String

    Private _codretransa As Integer
    Private _coddetingransa As Integer
    Private _cantidad As Decimal
    Private _preciocosto_soles As Decimal
    Private _coddetretransa As Integer

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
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

    Public Property Fprogramada As Date
        Get
            Return _fprogramada
        End Get
        Set(value As Date)
            _fprogramada = value
        End Set
    End Property

    Public Property Estiba As String
        Get
            Return _estiba
        End Get
        Set(value As String)
            _estiba = value
        End Set
    End Property

    Public Property Traslado As String
        Get
            Return _traslado
        End Get
        Set(value As String)
            _traslado = value
        End Set
    End Property

    Public Property Puntopartida As String
        Get
            Return _puntopartida
        End Get
        Set(value As String)
            _puntopartida = value
        End Set
    End Property

    Public Property Fundo As String
        Get
            Return _fundo
        End Get
        Set(value As String)
            _fundo = value
        End Set
    End Property

    Public Property Destino_final As String
        Get
            Return _destino_final
        End Get
        Set(value As String)
            _destino_final = value
        End Set
    End Property

    Public Property Ruc_transp As String
        Get
            Return _ruc_transp
        End Get
        Set(value As String)
            _ruc_transp = value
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

    Public Property Chofer As String
        Get
            Return _chofer
        End Get
        Set(value As String)
            _chofer = value
        End Set
    End Property

    Public Property Brevete As String
        Get
            Return _brevete
        End Get
        Set(value As String)
            _brevete = value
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

    Public Property Carreta As String
        Get
            Return _carreta
        End Get
        Set(value As String)
            _carreta = value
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

    Public Property Codretransa As Integer
        Get
            Return _codretransa
        End Get
        Set(value As Integer)
            _codretransa = value
        End Set
    End Property

    Public Property Coddetingransa As Integer
        Get
            Return _coddetingransa
        End Get
        Set(value As Integer)
            _coddetingransa = value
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

    Public Property Preciocosto_soles As Decimal
        Get
            Return _preciocosto_soles
        End Get
        Set(value As Decimal)
            _preciocosto_soles = value
        End Set
    End Property

    Public Property Coddetretransa As Integer
        Get
            Return _coddetretransa
        End Get
        Set(value As Integer)
            _coddetretransa = value
        End Set
    End Property
End Class
