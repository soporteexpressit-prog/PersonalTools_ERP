Public Class Co_Pallet
    Private _idvale As Integer
    Private _modulo As Integer
    Private _turno As Integer
    Private _lote As Integer
    Private _numpallet As Integer
    Private _cantjaba As Decimal
    Private _pesobruto As Decimal
    Private _cantjarras As Decimal
    Private _cantpallet As Decimal
    Private _pesoneto As Decimal
    Private _pesobrutoxitem As Decimal
    Private _peso_total_pallet As Decimal
    Private _totaljabas As Decimal
    Private _pesoneto_planta As Decimal
    Private _peso_total_jabas As Decimal
    Private _peso_total_jarras As Decimal
    Private _proceso As Integer
    Private _idpallet As Integer
    Private _codigo As Integer
    Private _numbalanza As Integer
    Private _relacion As String
    Private _codreturn As Integer
    Private _coderror As Integer
    Public Property Idvale As Integer
        Get
            Return _idvale
        End Get
        Set(value As Integer)
            _idvale = value
        End Set
    End Property

    Public Property Modulo As Integer
        Get
            Return _modulo
        End Get
        Set(value As Integer)
            _modulo = value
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

    Public Property Lote As Integer
        Get
            Return _lote
        End Get
        Set(value As Integer)
            _lote = value
        End Set
    End Property

    Public Property Numpallet As Integer
        Get
            Return _numpallet
        End Get
        Set(value As Integer)
            _numpallet = value
        End Set
    End Property

    Public Property Cantjaba As Decimal
        Get
            Return _cantjaba
        End Get
        Set(value As Decimal)
            _cantjaba = value
        End Set
    End Property

    Public Property Pesobruto As Decimal
        Get
            Return _pesobruto
        End Get
        Set(value As Decimal)
            _pesobruto = value
        End Set
    End Property

    Public Property Cantjarras As Decimal
        Get
            Return _cantjarras
        End Get
        Set(value As Decimal)
            _cantjarras = value
        End Set
    End Property

    Public Property Cantpallet As Decimal
        Get
            Return _cantpallet
        End Get
        Set(value As Decimal)
            _cantpallet = value
        End Set
    End Property

    Public Property Pesoneto As Decimal
        Get
            Return _pesoneto
        End Get
        Set(value As Decimal)
            _pesoneto = value
        End Set
    End Property

    Public Property Pesobrutoxitem As Decimal
        Get
            Return _pesobrutoxitem
        End Get
        Set(value As Decimal)
            _pesobrutoxitem = value
        End Set
    End Property

    Public Property Peso_total_pallet As Decimal
        Get
            Return _peso_total_pallet
        End Get
        Set(value As Decimal)
            _peso_total_pallet = value
        End Set
    End Property

    Public Property Totaljabas As Decimal
        Get
            Return _totaljabas
        End Get
        Set(value As Decimal)
            _totaljabas = value
        End Set
    End Property

    Public Property Pesoneto_planta As Decimal
        Get
            Return _pesoneto_planta
        End Get
        Set(value As Decimal)
            _pesoneto_planta = value
        End Set
    End Property

    Public Property Peso_total_jabas As Decimal
        Get
            Return _peso_total_jabas
        End Get
        Set(value As Decimal)
            _peso_total_jabas = value
        End Set
    End Property

    Public Property Peso_total_jarras As Decimal
        Get
            Return _peso_total_jarras
        End Get
        Set(value As Decimal)
            _peso_total_jarras = value
        End Set
    End Property

    Public Property Proceso As Integer
        Get
            Return _proceso
        End Get
        Set(value As Integer)
            _proceso = value
        End Set
    End Property

    Public Property Idpallet As Integer
        Get
            Return _idpallet
        End Get
        Set(value As Integer)
            _idpallet = value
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

    Public Property Relacion As String
        Get
            Return _relacion
        End Get
        Set(value As String)
            _relacion = value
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

    Public Property Codreturn As Integer
        Get
            Return _codreturn
        End Get
        Set(value As Integer)
            _codreturn = value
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
End Class
