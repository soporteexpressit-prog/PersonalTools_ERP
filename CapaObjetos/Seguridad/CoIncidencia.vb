Public Class CoIncidencia
    Private _operacion As Integer
    Private _codigo As Integer
    Private _codtipo As Integer
    Private _codlugar As Integer
    Private _codcampaña As Integer
    Private _ruc_emmpresa As String
    Private _item As String
    Private _cantidad As Integer
    Private _costounitdolar As Decimal
    Private _descripcion As String
    Private _accionadoptada As String
    Private _fecha_inicio As Date
    Private _hora_inicio As DateTime
    Private _urlfoto As String
    Private _dniusuario As String
    Private _dni_responsable As String
    Private _dni_reportar As String
    Private _codubicacion As Integer
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _coduser As Integer

    Private _dni As String
    Private _datos As String
    Private _estado As Integer
    Private _todos As Integer
    Private _fecha2 As Date
    Private _año As Integer
    Private _mes As String
    Private _codcomprador As String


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

    Public Property Codtipo As Integer
        Get
            Return _codtipo
        End Get
        Set(value As Integer)
            _codtipo = value
        End Set
    End Property

    Public Property Codlugar As Integer
        Get
            Return _codlugar
        End Get
        Set(value As Integer)
            _codlugar = value
        End Set
    End Property

    Public Property Codcampaña As Integer
        Get
            Return _codcampaña
        End Get
        Set(value As Integer)
            _codcampaña = value
        End Set
    End Property

    Public Property Ruc_emmpresa As String
        Get
            Return _ruc_emmpresa
        End Get
        Set(value As String)
            _ruc_emmpresa = value
        End Set
    End Property

    Public Property Item As String
        Get
            Return _item
        End Get
        Set(value As String)
            _item = value
        End Set
    End Property

    Public Property Cantidad As Integer
        Get
            Return _cantidad
        End Get
        Set(value As Integer)
            _cantidad = value
        End Set
    End Property

    Public Property Costounitdolar As Decimal
        Get
            Return _costounitdolar
        End Get
        Set(value As Decimal)
            _costounitdolar = value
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

    Public Property Accionadoptada As String
        Get
            Return _accionadoptada
        End Get
        Set(value As String)
            _accionadoptada = value
        End Set
    End Property

    Public Property Fecha_inicio As Date
        Get
            Return _fecha_inicio
        End Get
        Set(value As Date)
            _fecha_inicio = value
        End Set
    End Property

    Public Property Hora_inicio As DateTime
        Get
            Return _hora_inicio
        End Get
        Set(value As DateTime)
            _hora_inicio = value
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

    Public Property Dniusuario As String
        Get
            Return _dniusuario
        End Get
        Set(value As String)
            _dniusuario = value
        End Set
    End Property

    Public Property Dni_responsable As String
        Get
            Return _dni_responsable
        End Get
        Set(value As String)
            _dni_responsable = value
        End Set
    End Property

    Public Property Dni_reportar As String
        Get
            Return _dni_reportar
        End Get
        Set(value As String)
            _dni_reportar = value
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

    Public Property Codubicacion As Integer
        Get
            Return _codubicacion
        End Get
        Set(value As Integer)
            _codubicacion = value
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

    Public Property Datos As String
        Get
            Return _datos
        End Get
        Set(value As String)
            _datos = value
        End Set
    End Property

    Public Property Estado As Integer
        Get
            Return _estado
        End Get
        Set(value As Integer)
            _estado = value
        End Set
    End Property

    Public Property Todos As Integer
        Get
            Return _todos
        End Get
        Set(value As Integer)
            _todos = value
        End Set
    End Property

    Public Property Fecha2 As Date
        Get
            Return _fecha2
        End Get
        Set(value As Date)
            _fecha2 = value
        End Set
    End Property

    Public Property Coduser As Integer
        Get
            Return _coduser
        End Get
        Set(value As Integer)
            _coduser = value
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

    Public Property Mes As String
        Get
            Return _mes
        End Get
        Set(value As String)
            _mes = value
        End Set
    End Property

    Public Property Codcomprador As String
        Get
            Return _codcomprador
        End Get
        Set(value As String)
            _codcomprador = value
        End Set
    End Property
End Class
