Public Class CoAdicional
    Private _operacion As Integer
    Private _cod As Integer
    Private _coditem As Integer
    Private _codmodelo As Integer
    Private _serie As String
    Private _caracteristica As String
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _orden As String
    Private _fechaorden As Date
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

    Public Property Coditem As Integer
        Get
            Return _coditem
        End Get
        Set(value As Integer)
            _coditem = value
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

    Public Property Serie As String
        Get
            Return _serie
        End Get
        Set(value As String)
            _serie = value
        End Set
    End Property

    Public Property Caracteristica As String
        Get
            Return _caracteristica
        End Get
        Set(value As String)
            _caracteristica = value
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

    Public Property Orden As String
        Get
            Return _orden
        End Get
        Set(value As String)
            _orden = value
        End Set
    End Property

    Public Property Fechaorden As Date
        Get
            Return _fechaorden
        End Get
        Set(value As Date)
            _fechaorden = value
        End Set
    End Property
End Class
