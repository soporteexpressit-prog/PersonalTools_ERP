Public Class CoModelo
    Private _operacion As Integer
    Private _cod As Integer
    Private _codmarca As Integer
    Private _descripcion As String
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _codtexam As Integer
    Private _numdias As Integer
    Private _detalle As String

    Private _dniuser As String
    Private _codcampaña As String
    Private _fecha As Date
    Private _precio As Decimal
    Private _precio_olmos As Decimal
    Private _um As String
    Private _clasificacion As String
    Private _dni As String
    Private _estado As String
    Private _comentario As String
    Private _cantidad_anterior As Integer
    Private _cantidad_nueva As Integer
    Private _cholocal As String
    Private _tipo As Integer

    Private _rucempresa As String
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

    Public Property Codmarca As Integer
        Get
            Return _codmarca
        End Get
        Set(value As Integer)
            _codmarca = value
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

    Public Property Codtexam As Integer
        Get
            Return _codtexam
        End Get
        Set(value As Integer)
            _codtexam = value
        End Set
    End Property

    Public Property Numdias As Integer
        Get
            Return _numdias
        End Get
        Set(value As Integer)
            _numdias = value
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

    Public Property Dniuser As String
        Get
            Return _dniuser
        End Get
        Set(value As String)
            _dniuser = value
        End Set
    End Property

    Public Property Codcampaña As String
        Get
            Return _codcampaña
        End Get
        Set(value As String)
            _codcampaña = value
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

    Public Property Precio As Decimal
        Get
            Return _precio
        End Get
        Set(value As Decimal)
            _precio = value
        End Set
    End Property

    Public Property Precio_olmos As Decimal
        Get
            Return _precio_olmos
        End Get
        Set(value As Decimal)
            _precio_olmos = value
        End Set
    End Property

    Public Property Um As String
        Get
            Return _um
        End Get
        Set(value As String)
            _um = value
        End Set
    End Property

    Public Property Clasificacion As String
        Get
            Return _clasificacion
        End Get
        Set(value As String)
            _clasificacion = value
        End Set
    End Property

    Public Property Dni As String
        Get
            Return _dni
        End Get
        Set(value As String)
            _dni = value
        End Set
    End Property

    Public Property Estado As String
        Get
            Return _estado
        End Get
        Set(value As String)
            _estado = value
        End Set
    End Property

    Public Property Comentario As String
        Get
            Return _comentario
        End Get
        Set(value As String)
            _comentario = value
        End Set
    End Property

    Public Property Cantidad_anterior As Integer
        Get
            Return _cantidad_anterior
        End Get
        Set(value As Integer)
            _cantidad_anterior = value
        End Set
    End Property

    Public Property Cantidad_nueva As Integer
        Get
            Return _cantidad_nueva
        End Get
        Set(value As Integer)
            _cantidad_nueva = value
        End Set
    End Property

    Public Property Cholocal As String
        Get
            Return _cholocal
        End Get
        Set(value As String)
            _cholocal = value
        End Set
    End Property

    Public Property Tipo As Integer
        Get
            Return _tipo
        End Get
        Set(value As Integer)
            _tipo = value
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
End Class
