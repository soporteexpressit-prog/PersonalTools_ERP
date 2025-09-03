Public Class CoCargos
    Private _operacion As Integer
    Private _cod As Integer
    Private _descripcion As String
    Private _maxpersonas As Integer
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _nrocta As String
    Private _codmoneda As Integer
    Private _ruc As String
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

    Public Property Descripcion As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property

    Public Property Maxpersonas As Integer
        Get
            Return _maxpersonas
        End Get
        Set(value As Integer)
            _maxpersonas = value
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

    Public Property Nrocta As String
        Get
            Return _nrocta
        End Get
        Set(value As String)
            _nrocta = value
        End Set
    End Property

    Public Property Codmoneda As Integer
        Get
            Return _codmoneda
        End Get
        Set(value As Integer)
            _codmoneda = value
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
End Class
