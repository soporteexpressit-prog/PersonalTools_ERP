Public Class Co_Vale
    Private _fundo As String
    Private _f_recepcion As DateTime
    Private _h_recepcion As String
    Private _numbalanza As Integer
    Private _num_vale As Integer
    Private _umedida As String
    Private _categoria As String
    Private _variedad As String
    Private _cultivo As String
    Private _num_viaje As Integer
    Private _mtl As String
    Private _cholocal As String

    Private _pesopallet As Decimal

    Private _pesojabas As Decimal


    Private _pesojarras As Decimal

    Private _peso_vale_campo As Decimal
    Private _guia As String
    Private _placa As String
    Private _peso_neto_calidad As Decimal
    Private _observacion As String
    Private _dniuser As String
    Private _lista_detalle As String
    Private _lista_pallet As String
    Private _borrador As String
    Private _cliente As String

    Private _fecha1 As Date
    Private _fecha2 As Date
    Private _todos As Integer
    Private _id As Integer

    Private _idreturn As Integer
    Public Property Fundo As String
        Get
            Return _fundo
        End Get
        Set(value As String)
            _fundo = value
        End Set
    End Property

    Public Property F_recepcion As Date
        Get
            Return _f_recepcion
        End Get
        Set(value As Date)
            _f_recepcion = value
        End Set
    End Property

    Public Property H_recepcion As String
        Get
            Return _h_recepcion
        End Get
        Set(value As String)
            _h_recepcion = value
        End Set
    End Property

    Public Property Numbalanza As Integer
        Get
            Return _numbalanza
        End Get
        Set(value As Integer)
            _numbalanza = value
        End Set
    End Property

    Public Property Num_vale As Integer
        Get
            Return _num_vale
        End Get
        Set(value As Integer)
            _num_vale = value
        End Set
    End Property

    Public Property Umedida As String
        Get
            Return _umedida
        End Get
        Set(value As String)
            _umedida = value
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

    Public Property Variedad As String
        Get
            Return _variedad
        End Get
        Set(value As String)
            _variedad = value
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

    Public Property Num_viaje As Integer
        Get
            Return _num_viaje
        End Get
        Set(value As Integer)
            _num_viaje = value
        End Set
    End Property

    Public Property Mtl As String
        Get
            Return _mtl
        End Get
        Set(value As String)
            _mtl = value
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


    Public Property Pesopallet As Decimal
        Get
            Return _pesopallet
        End Get
        Set(value As Decimal)
            _pesopallet = value
        End Set
    End Property


    Public Property Pesojabas As Decimal
        Get
            Return _pesojabas
        End Get
        Set(value As Decimal)
            _pesojabas = value
        End Set
    End Property

    Public Property Pesojarras As Decimal
        Get
            Return _pesojarras
        End Get
        Set(value As Decimal)
            _pesojarras = value
        End Set
    End Property


    Public Property Peso_vale_campo As Decimal
        Get
            Return _peso_vale_campo
        End Get
        Set(value As Decimal)
            _peso_vale_campo = value
        End Set
    End Property


    Public Property Guia As String
        Get
            Return _guia
        End Get
        Set(value As String)
            _guia = value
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

    Public Property Observacion As String
        Get
            Return _observacion
        End Get
        Set(value As String)
            _observacion = value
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


    Public Property Borrador As String
        Get
            Return _borrador
        End Get
        Set(value As String)
            _borrador = value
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

    Public Property Todos As Integer
        Get
            Return _todos
        End Get
        Set(value As Integer)
            _todos = value
        End Set
    End Property

    Public Property Id As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    Public Property Lista_detalle As String
        Get
            Return _lista_detalle
        End Get
        Set(value As String)
            _lista_detalle = value
        End Set
    End Property

    Public Property Lista_pallet As String
        Get
            Return _lista_pallet
        End Get
        Set(value As String)
            _lista_pallet = value
        End Set
    End Property

    Public Property Idreturn As Integer
        Get
            Return _idreturn
        End Get
        Set(value As Integer)
            _idreturn = value
        End Set
    End Property

    Public Property Cliente As String
        Get
            Return _cliente
        End Get
        Set(value As String)
            _cliente = value
        End Set
    End Property
End Class
