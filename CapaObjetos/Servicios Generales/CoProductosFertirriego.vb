Public Class CoProductosFertirriego
    Private _operacion As Integer
    Private _cod As String
    Private _descripcion As String
    Private _nitrogeno As Decimal
    Private _potasio As Decimal
    Private _fosforo As Decimal
    Private _coderror As Integer
    Private _codreturn As Integer

    Private _drean As Integer
    Private _fundo As String
    Private _turno As Integer
    Private _fecha As Date

    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Cod As String
        Get
            Return _cod
        End Get
        Set(value As String)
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

    Public Property Nitrogeno As Decimal
        Get
            Return _nitrogeno
        End Get
        Set(value As Decimal)
            _nitrogeno = value
        End Set
    End Property

    Public Property Potasio As Decimal
        Get
            Return _potasio
        End Get
        Set(value As Decimal)
            _potasio = value
        End Set
    End Property

    Public Property Fosforo As Decimal
        Get
            Return _fosforo
        End Get
        Set(value As Decimal)
            _fosforo = value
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


    Public Property Fundo As String
        Get
            Return _fundo
        End Get
        Set(value As String)
            _fundo = value
        End Set
    End Property

    Public Property Turno As Integer
        Get
            Return _turno
        End Get
        Set(value As Integer)
            _turno = value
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

    Public Property Drean As Integer
        Get
            Return _drean
        End Get
        Set(value As Integer)
            _drean = value
        End Set
    End Property

    Public Overrides Function Equals(obj As Object) As Boolean
        Dim fertirriego = TryCast(obj, CoProductosFertirriego)
        Return fertirriego IsNot Nothing AndAlso
               _fecha = fertirriego._fecha
    End Function

    Public Overrides Function GetHashCode() As Integer
        Dim hashCode As Long = -276383209
        hashCode = (hashCode * -1521134295 + _fecha.GetHashCode()).GetHashCode()
        Return hashCode
    End Function
End Class
