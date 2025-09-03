Public Class CoControlLabores
    Private _año As Integer
    Private _semanas As Integer

    Private _operacion As Integer
    Private _cod As Integer
    Private _codtipo_labor As String
    Private _tipo As String
    Private _codfundo As Integer
    Private _codmodulo As Integer
    Private _codturno As Integer
    Private _codval As Integer
    Private _dnijornal As String
    Private _fecha As Date
    Private _descripcion As String
    Private _horas As Decimal
    Private _array As String
    Private _array2 As String
    Private _array3 As String
    Private _array_fechas As String
    Private _cultivo As String

    Private _numero_recibo As String
    Private _importe As Decimal
    Private _kq As Decimal
    Private _fecha_consumo As Date
    Private _estado As String
    Private _codsumin As Integer
    Private _codubi As Integer
    Private _cant_personas As Integer

    Private _coderror As Integer
    Private _codreturn As Integer


    Private _codcampaña As String
    Private _sede As String
    Private _mes As Integer
    Private _codarea As Integer
    Private _dniuser As String
    Private _relacionareas As String
    Private _relacionuser As String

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

    Public Property Codtipo_labor As String
        Get
            Return _codtipo_labor
        End Get
        Set(value As String)
            _codtipo_labor = value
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

    Public Property Codfundo As Integer
        Get
            Return _codfundo
        End Get
        Set(value As Integer)
            _codfundo = value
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

    Public Property Codturno As Integer
        Get
            Return _codturno
        End Get
        Set(value As Integer)
            _codturno = value
        End Set
    End Property

    Public Property Codval As Integer
        Get
            Return _codval
        End Get
        Set(value As Integer)
            _codval = value
        End Set
    End Property

    Public Property Dnijornal As String
        Get
            Return _dnijornal
        End Get
        Set(value As String)
            _dnijornal = value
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

    Public Property Descripcion As String
        Get
            Return _descripcion
        End Get
        Set(value As String)
            _descripcion = value
        End Set
    End Property

    Public Property Horas As Decimal
        Get
            Return _horas
        End Get
        Set(value As Decimal)
            _horas = value
        End Set
    End Property

    Public Property Array As String
        Get
            Return _array
        End Get
        Set(value As String)
            _array = value
        End Set
    End Property

    Public Property Array2 As String
        Get
            Return _array2
        End Get
        Set(value As String)
            _array2 = value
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

    Public Property Año As Integer
        Get
            Return _año
        End Get
        Set(value As Integer)
            _año = value
        End Set
    End Property

    Public Property Semanas As Integer
        Get
            Return _semanas
        End Get
        Set(value As Integer)
            _semanas = value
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

    Public Property Array3 As String
        Get
            Return _array3
        End Get
        Set(value As String)
            _array3 = value
        End Set
    End Property

    Public Property Numero_recibo As String
        Get
            Return _numero_recibo
        End Get
        Set(value As String)
            _numero_recibo = value
        End Set
    End Property

    Public Property Importe As Decimal
        Get
            Return _importe
        End Get
        Set(value As Decimal)
            _importe = value
        End Set
    End Property

    Public Property Kq As Decimal
        Get
            Return _kq
        End Get
        Set(value As Decimal)
            _kq = value
        End Set
    End Property

    Public Property Fecha_consumo As Date
        Get
            Return _fecha_consumo
        End Get
        Set(value As Date)
            _fecha_consumo = value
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

    Public Property Codsumin As Integer
        Get
            Return _codsumin
        End Get
        Set(value As Integer)
            _codsumin = value
        End Set
    End Property

    Public Property Codubi As Integer
        Get
            Return _codubi
        End Get
        Set(value As Integer)
            _codubi = value
        End Set
    End Property

    Public Property Cant_personas As Integer
        Get
            Return _cant_personas
        End Get
        Set(value As Integer)
            _cant_personas = value
        End Set
    End Property

    Public Property Array_fechas As String
        Get
            Return _array_fechas
        End Get
        Set(value As String)
            _array_fechas = value
        End Set
    End Property

    Public Property Mes As Integer
        Get
            Return _mes
        End Get
        Set(value As Integer)
            _mes = value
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

    Public Property Sede As String
        Get
            Return _sede
        End Get
        Set(value As String)
            _sede = value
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

    Public Property Dniuser As String
        Get
            Return _dniuser
        End Get
        Set(value As String)
            _dniuser = value
        End Set
    End Property

    Public Property Relacionareas As String
        Get
            Return _relacionareas
        End Get
        Set(value As String)
            _relacionareas = value
        End Set
    End Property

    Public Property Relacionuser As String
        Get
            Return _relacionuser
        End Get
        Set(value As String)
            _relacionuser = value
        End Set
    End Property
End Class
