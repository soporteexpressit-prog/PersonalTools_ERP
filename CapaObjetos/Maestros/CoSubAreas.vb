Public Class CoSubAreas
    Private _operacion As Integer
    Private _cod As Integer
    Private _codarea As Integer
    Private _descripcion As String
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _dniresponsable As String
    Private _dniuser As String
    Private _abreviatura As String

    Private _codmoneda As Integer
    Private _valor As Decimal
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

    Public Property Codarea As Integer
        Get
            Return _codarea
        End Get
        Set(value As Integer)
            _codarea = value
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

    Public Property Dniresponsable As String
        Get
            Return _dniresponsable
        End Get
        Set(value As String)
            _dniresponsable = value
        End Set
    End Property

    Public Property Dniuser As String
        Get
            Return _dniuser
        End Get
        Set(value As String)
            _dniuser = value
        End Set
    End Property

    Public Property Abreviatura As String
        Get
            Return _abreviatura
        End Get
        Set(value As String)
            _abreviatura = value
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

    Public Property Valor As Decimal
        Get
            Return _valor
        End Get
        Set(value As Decimal)
            _valor = value
        End Set
    End Property
End Class
