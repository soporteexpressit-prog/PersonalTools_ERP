Public Class Co_Descuentos
    Private _codigo As Integer
    Private _sede As String
    Private _idconceptodescuento As Integer
    Private _glosa As String
    Private _dni As String
    Private _cantidad As Decimal
    Private _precio As Decimal
    Private _fecha As Date
    Private _user As String

    Private _lista_dni As String
    Private _lista_lotes As String
    Private _costo As Decimal

    Private _todos As Integer

    Private _coderror As Integer
    Private _codreturn As Integer
    Private _array As String
    Private _clave As String
    Private _email As String

    Private _fecha1 As Date
    Private _fecha2 As Date


    Private _operacion As Integer
    Private _descripcion As String
    Private _codnav As String
    Private _estado As String
    Private _unidad_medida As String
    Private _codapd As Integer
    Private _datos As String
    Private _codcatitems As Integer
    Private _tipo As String

    Private _tipo_consolidado As String
    Private _idplanilla As String
    Private _tipo_concepto As String

    Private _guia_Serie As String
    Private _guia_Correlativo As String
    Private _codlote As String
    Private _cultivo As String

    Public Property Sede As String
        Get
            Return _sede
        End Get
        Set(value As String)
            _sede = value
        End Set
    End Property

    Public Property Idconceptodescuento As Integer
        Get
            Return _idconceptodescuento
        End Get
        Set(value As Integer)
            _idconceptodescuento = value
        End Set
    End Property

    Public Property Glosa As String
        Get
            Return _glosa
        End Get
        Set(value As String)
            _glosa = value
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

    Public Property Cantidad As Decimal
        Get
            Return _cantidad
        End Get
        Set(value As Decimal)
            _cantidad = value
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

    Public Property Fecha As Date
        Get
            Return _fecha
        End Get
        Set(value As Date)
            _fecha = value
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

    Public Property Lista_dni As String
        Get
            Return _lista_dni
        End Get
        Set(value As String)
            _lista_dni = value
        End Set
    End Property

    Public Property Costo As Decimal
        Get
            Return _costo
        End Get
        Set(value As Decimal)
            _costo = value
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

    Public Property Array As String
        Get
            Return _array
        End Get
        Set(value As String)
            _array = value
        End Set
    End Property

    Public Property Fecha1 As Date
        Get
            Return _fecha1
        End Get
        Set(value As Date)
            _fecha1 = value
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

    Public Property Codigo As Integer
        Get
            Return _codigo
        End Get
        Set(value As Integer)
            _codigo = value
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

    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Codnav As String
        Get
            Return _codnav
        End Get
        Set(value As String)
            _codnav = value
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

    Public Property Unidad_medida As String
        Get
            Return _unidad_medida
        End Get
        Set(value As String)
            _unidad_medida = value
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

    Public Property Codapd As Integer
        Get
            Return _codapd
        End Get
        Set(value As Integer)
            _codapd = value
        End Set
    End Property

    Public Property Codcatitems As Integer
        Get
            Return _codcatitems
        End Get
        Set(value As Integer)
            _codcatitems = value
        End Set
    End Property

    Public Property Clave As String
        Get
            Return _clave
        End Get
        Set(value As String)
            _clave = value
        End Set
    End Property

    Public Property Email As String
        Get
            Return _email
        End Get
        Set(value As String)
            _email = value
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

    Public Property Tipo_consolidado As String
        Get
            Return _tipo_consolidado
        End Get
        Set(value As String)
            _tipo_consolidado = value
        End Set
    End Property

    Public Property Idplanilla As String
        Get
            Return _idplanilla
        End Get
        Set(value As String)
            _idplanilla = value
        End Set
    End Property

    Public Property Tipo_concepto As String
        Get
            Return _tipo_concepto
        End Get
        Set(value As String)
            _tipo_concepto = value
        End Set
    End Property

    Public Property Guia_Serie As String
        Get
            Return _guia_Serie
        End Get
        Set(value As String)
            _guia_Serie = value
        End Set
    End Property

    Public Property Guia_Correlativo As String
        Get
            Return _guia_Correlativo
        End Get
        Set(value As String)
            _guia_Correlativo = value
        End Set
    End Property

    Public Property Codlote As String
        Get
            Return _codlote
        End Get
        Set(value As String)
            _codlote = value
        End Set
    End Property

    Public Property Lista_lotes As String
        Get
            Return _lista_lotes
        End Get
        Set(value As String)
            _lista_lotes = value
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
End Class
