Public Class CoSeriesDocumento
    Private _operacion As Integer
    Private _cod As Integer
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _codtipodoc As Integer
    Private _codsede As Integer
    Private _serie As String
    Private _correlativo As Integer

    Public Property Cod As Integer
        Get
            Return _cod
        End Get
        Set(value As Integer)
            _cod = value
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

    Public Property Codtipodoc As Integer
        Get
            Return _codtipodoc
        End Get
        Set(value As Integer)
            _codtipodoc = value
        End Set
    End Property

    Public Property Codsede As Integer
        Get
            Return _codsede
        End Get
        Set(value As Integer)
            _codsede = value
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

    Public Property Correlativo As Integer
        Get
            Return _correlativo
        End Get
        Set(value As Integer)
            _correlativo = value
        End Set
    End Property

    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property
End Class
