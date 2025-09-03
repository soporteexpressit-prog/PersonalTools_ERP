Public Class CoAreas
    Private _operacion As Integer
    Private _cod As Integer
    Private _descripcion As String
    Private _coderror As Integer
    Private _codreturn As Integer

    Private _codarea As Integer
    Private _codcampaña As String
    Private _pinicio As Date
    Private _pfin As Date
    Private _user As String
    Private _metodologia As String
    Private _ruc As String
    Private _año As Integer
    Private _idlimite As Integer


    Private _fecha As Date
    Private _tipo As String
    Private _cantidad As Decimal
    Private _unidadmedida As String
    Private _pesokg As Decimal
    Private _guiaremision As String
    Private _guiatransportista As String
    Private _placa As String
    Private _conductor As String
    Private _transporte As String
    Private _codarealugar As Integer
    Private _destino As String
    Private _constancia As String
    Private _userresponsable As String
    Private _userrealizado As String
    Private _archivo As Byte()
    Private _nombrearchivo As String
    Private _codsede As Integer
    Private _abrev As String
    Private _dni As String
    Private _valor As Decimal
    Private _tear_co2 As Decimal
    Private _tear_ch4 As Decimal
    Private _tear_n2o As Decimal


    Private _codtipocambio As Integer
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

    Public Property Codarea As Integer
        Get
            Return _codarea
        End Get
        Set(value As Integer)
            _codarea = value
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

    Public Property Pinicio As Date
        Get
            Return _pinicio
        End Get
        Set(value As Date)
            _pinicio = value
        End Set
    End Property

    Public Property Pfin As Date
        Get
            Return _pfin
        End Get
        Set(value As Date)
            _pfin = value
        End Set
    End Property

    Public Property User As String
        Get
            Return _user
        End Get
        Set(value As String)
            _user = value
        End Set
    End Property

    Public Property Metodologia As String
        Get
            Return _metodologia
        End Get
        Set(value As String)
            _metodologia = value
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

    Public Property Año As Integer
        Get
            Return _año
        End Get
        Set(value As Integer)
            _año = value
        End Set
    End Property

    Public Property Idlimite As Integer
        Get
            Return _idlimite
        End Get
        Set(value As Integer)
            _idlimite = value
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

    Public Property Tipo As String
        Get
            Return _tipo
        End Get
        Set(value As String)
            _tipo = value
        End Set
    End Property

    Public Property Cantidad As Decimal
        Get
            Return _cantidad
        End Get
        Set(value As Decimal)
            _cantidad = value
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

    Public Property Pesokg As Decimal
        Get
            Return _pesokg
        End Get
        Set(value As Decimal)
            _pesokg = value
        End Set
    End Property

    Public Property Guiaremision As String
        Get
            Return _guiaremision
        End Get
        Set(value As String)
            _guiaremision = value
        End Set
    End Property

    Public Property Guiatransportista As String
        Get
            Return _guiatransportista
        End Get
        Set(value As String)
            _guiatransportista = value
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

    Public Property Conductor As String
        Get
            Return _conductor
        End Get
        Set(value As String)
            _conductor = value
        End Set
    End Property

    Public Property Transporte As String
        Get
            Return _transporte
        End Get
        Set(value As String)
            _transporte = value
        End Set
    End Property

    Public Property Codarealugar As Integer
        Get
            Return _codarealugar
        End Get
        Set(value As Integer)
            _codarealugar = value
        End Set
    End Property

    Public Property Destino As String
        Get
            Return _destino
        End Get
        Set(value As String)
            _destino = value
        End Set
    End Property

    Public Property Constancia As String
        Get
            Return _constancia
        End Get
        Set(value As String)
            _constancia = value
        End Set
    End Property

    Public Property Userresponsable As String
        Get
            Return _userresponsable
        End Get
        Set(value As String)
            _userresponsable = value
        End Set
    End Property

    Public Property Userrealizado As String
        Get
            Return _userrealizado
        End Get
        Set(value As String)
            _userrealizado = value
        End Set
    End Property

    Public Function GetArchivo() As Byte()
        Return _archivo
    End Function

    Public Sub SetArchivo(value As Byte())
        _archivo = value
    End Sub

    Public Property Nombrearchivo As String
        Get
            Return _nombrearchivo
        End Get
        Set(value As String)
            _nombrearchivo = value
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

    Public Property Abrev As String
        Get
            Return _abrev
        End Get
        Set(value As String)
            _abrev = value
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

    Public Property Valor As Decimal
        Get
            Return _valor
        End Get
        Set(value As Decimal)
            _valor = value
        End Set
    End Property

    Public Property Tear_co2 As Decimal
        Get
            Return _tear_co2
        End Get
        Set(value As Decimal)
            _tear_co2 = value
        End Set
    End Property

    Public Property Tear_ch4 As Decimal
        Get
            Return _tear_ch4
        End Get
        Set(value As Decimal)
            _tear_ch4 = value
        End Set
    End Property

    Public Property Tear_n2o As Decimal
        Get
            Return _tear_n2o
        End Get
        Set(value As Decimal)
            _tear_n2o = value
        End Set
    End Property

    Public Property Codtipocambio As Integer
        Get
            Return _codtipocambio
        End Get
        Set(value As Integer)
            _codtipocambio = value
        End Set
    End Property
End Class