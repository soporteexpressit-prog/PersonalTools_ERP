Public Class CoUnidad

    Private _operacion As Integer
    Private _codigo As Integer
    Private _codmodelo As Integer
    Private _alias As String
    Private _chasis As String
    Private _placa As String
    Private _motor As String
    Private _serie As String
    Private _codbarras As String
    Private _fundo As String
    Private _cultivo As String
    Private _horasminimas As Integer
    Private _costoxhora As Decimal
    Private _costoxexceso As Decimal
    Private _codconsumidor As String
    Private _fechainiciocontrato As Date
    Private _fechafincontrato As Date
    Private _numordencompra As String
    Private _estado As String
    Private _caracteristia As String
    Private _urlfoto As String
    Private _tracklink As String
    Private _dni_usuario As String
    Private _categoria As String
    Private _coderror As Integer
    Private _codtipobien As Integer
    Private _codmarca As Integer

    Private _fechafiltro As Date

    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Codigo As Integer
        Get
            Return _codigo
        End Get
        Set(value As Integer)
            _codigo = value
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

    Public Property [Alias] As String
        Get
            Return _alias
        End Get
        Set(value As String)
            _alias = value
        End Set
    End Property

    Public Property Chasis As String
        Get
            Return _chasis
        End Get
        Set(value As String)
            _chasis = value
        End Set
    End Property

    Public Property Placa As String
        Get
            Return _placa
        End Get
        Set(value As String)
            _placa = value
        End Set
    End Property

    Public Property Motor As String
        Get
            Return _motor
        End Get
        Set(value As String)
            _motor = value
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

    Public Property Codbarras As String
        Get
            Return _codbarras
        End Get
        Set(value As String)
            _codbarras = value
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

    Public Property Cultivo As String
        Get
            Return _cultivo
        End Get
        Set(value As String)
            _cultivo = value
        End Set
    End Property

    Public Property Horasminimas As Integer
        Get
            Return _horasminimas
        End Get
        Set(value As Integer)
            _horasminimas = value
        End Set
    End Property

    Public Property Costoxhora As Decimal
        Get
            Return _costoxhora
        End Get
        Set(value As Decimal)
            _costoxhora = value
        End Set
    End Property

    Public Property Costoxexceso As Decimal
        Get
            Return _costoxexceso
        End Get
        Set(value As Decimal)
            _costoxexceso = value
        End Set
    End Property

    Public Property Codconsumidor As String
        Get
            Return _codconsumidor
        End Get
        Set(value As String)
            _codconsumidor = value
        End Set
    End Property

    Public Property Fechainiciocontrato As Date
        Get
            Return _fechainiciocontrato
        End Get
        Set(value As Date)
            _fechainiciocontrato = value
        End Set
    End Property

    Public Property Fechafincontrato As Date
        Get
            Return _fechafincontrato
        End Get
        Set(value As Date)
            _fechafincontrato = value
        End Set
    End Property

    Public Property Numordencompra As String
        Get
            Return _numordencompra
        End Get
        Set(value As String)
            _numordencompra = value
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

    Public Property Caracteristia As String
        Get
            Return _caracteristia
        End Get
        Set(value As String)
            _caracteristia = value
        End Set
    End Property

    Public Property Urlfoto As String
        Get
            Return _urlfoto
        End Get
        Set(value As String)
            _urlfoto = value
        End Set
    End Property

    Public Property Tracklink As String
        Get
            Return _tracklink
        End Get
        Set(value As String)
            _tracklink = value
        End Set
    End Property

    Public Property Dni_usuario As String
        Get
            Return _dni_usuario
        End Get
        Set(value As String)
            _dni_usuario = value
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

    Public Property Codtipobien As Integer
        Get
            Return _codtipobien
        End Get
        Set(value As Integer)
            _codtipobien = value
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

    Public Property Fechafiltro As Date
        Get
            Return _fechafiltro
        End Get
        Set(value As Date)
            _fechafiltro = value
        End Set
    End Property

    Public Property Categoria As String
        Get
            Return _categoria
        End Get
        Set(value As String)
            _categoria = value
        End Set
    End Property
End Class
