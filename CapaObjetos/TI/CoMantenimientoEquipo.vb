Public Class CoMantenimientoEquipo
    Private _operacion As Integer
    Private _cod As Integer
    Private _coditem As Integer
    Private _dniusuario As String
    Private _tipo As String
    Private _detalle As String
    Private _fecha As Date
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

    Public Property Coditem As Integer
        Get
            Return _coditem
        End Get
        Set(value As Integer)
            _coditem = value
        End Set
    End Property


    Public Property Detalle As String
        Get
            Return _detalle
        End Get
        Set(value As String)
            _detalle = value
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

    Public Property Tipo As String
        Get
            Return _tipo
        End Get
        Set(value As String)
            _tipo = value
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
End Class
