Public Class CoAreaTrabajo
    Private _operacion As Integer
    Private _cod As Integer
    Private _codfundo As Integer
    Private _descripcion As String
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _rucempresa As String

    Private _unidadmedida As String
    Private _valor As Decimal
    Private _referencia_actividad As String
    Private _fuente3 As String
    Private _fuente2 As String
    Private _fuente1 As String
    Private _fecha As Date


    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Cod As Integer
        Get
            Return _cod
        End Get
        Set(value As Integer)
            _cod = value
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

    Public Property Descripcion As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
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

    Public Property Codreturn As Integer
        Get
            Return _codreturn
        End Get
        Set(value As Integer)
            _codreturn = value
        End Set
    End Property

    Public Property Rucempresa As String
        Get
            Return _rucempresa
        End Get
        Set(value As String)
            _rucempresa = value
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

    Public Property Valor As Decimal
        Get
            Return _valor
        End Get
        Set(value As Decimal)
            _valor = value
        End Set
    End Property

    Public Property Referencia_actividad As String
        Get
            Return _referencia_actividad
        End Get
        Set(value As String)
            _referencia_actividad = value
        End Set
    End Property

    Public Property Fuente3 As String
        Get
            Return _fuente3
        End Get
        Set(value As String)
            _fuente3 = value
        End Set
    End Property

    Public Property Fuente2 As String
        Get
            Return _fuente2
        End Get
        Set(value As String)
            _fuente2 = value
        End Set
    End Property

    Public Property Fuente1 As String
        Get
            Return _fuente1
        End Get
        Set(value As String)
            _fuente1 = value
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
End Class
