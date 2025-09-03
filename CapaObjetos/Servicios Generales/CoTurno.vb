Public Class CoTurno
    Private _operacion As Integer
    Private _cod As Integer
    Private _codmodulo As Integer
    Private _descripcion As String
    Private _numero As Integer
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _unidadmedida As String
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

    Public Property Codmodulo As Integer
        Get
            Return _codmodulo
        End Get
        Set(value As Integer)
            _codmodulo = value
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

    Public Property Numero As Integer
        Get
            Return _numero
        End Get
        Set(value As Integer)
            _numero = value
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
End Class
