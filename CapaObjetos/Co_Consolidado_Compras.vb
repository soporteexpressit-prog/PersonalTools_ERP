Public Class Co_Consolidado_Compras
    Private _array As String
    Private _dni_comprador As String
    Private _mes As Integer
    Private _año As Integer
    Private _codrequerimiento As Integer
    Private _motivo_anulacion As String

    Private _coderror As Integer
    Private _codreturn As Integer
    Private _codprod As String
    Public Property Array As String
        Get
            Return _array
        End Get
        Set(value As String)
            _array = value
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
    Public Property Mes As Integer
        Get
            Return _mes
        End Get
        Set(value As Integer)
            _mes = value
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

    Public Property Dni_comprador As String
        Get
            Return _dni_comprador
        End Get
        Set(value As String)
            _dni_comprador = value
        End Set
    End Property

    Public Property Motivo_anulacion As String
        Get
            Return _motivo_anulacion
        End Get
        Set(value As String)
            _motivo_anulacion = value
        End Set
    End Property

    Public Property Codrequerimiento As Integer
        Get
            Return _codrequerimiento
        End Get
        Set(value As Integer)
            _codrequerimiento = value
        End Set
    End Property

    Public Property Codprod As String
        Get
            Return _codprod
        End Get
        Set(value As String)
            _codprod = value
        End Set
    End Property
End Class
