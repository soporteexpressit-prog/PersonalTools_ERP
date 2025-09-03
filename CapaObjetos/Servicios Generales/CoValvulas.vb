Public Class CoValulas
    Private _operacion As Integer
    Private _cod As Integer
    Private _codlote As Integer
    Private _numero As Integer
    Private _ha As Decimal
    Private _coderror As Integer
    Private _codreturn As Integer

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

    Public Property Codlote As Integer
        Get
            Return _codlote
        End Get
        Set(value As Integer)
            _codlote = value
        End Set
    End Property

    Public Property Numero As Integer
        Get
            Return _numero
        End Get
        Set(value As Integer)
            _numero = value
        End Set
    End Property

    Public Property Ha As Decimal
        Get
            Return _ha
        End Get
        Set(value As Decimal)
            _ha = value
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
End Class
