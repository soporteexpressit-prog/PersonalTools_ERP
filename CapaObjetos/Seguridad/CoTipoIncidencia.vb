Public Class CoTipoIncidencia
    Private _operacion As Integer
    Private _cod As Integer
    Private _codcatincidencia As Integer
    Private _descripcion As String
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

    Public Property Codcatincidencia As Integer
        Get
            Return _codcatincidencia
        End Get
        Set(value As Integer)
            _codcatincidencia = value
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
End Class
