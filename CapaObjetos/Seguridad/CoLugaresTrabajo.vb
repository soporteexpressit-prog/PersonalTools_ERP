Public Class CoLugaresTrabajo
    Private _operacion As Integer
    Private _cod As Integer
    Private _codat As Integer
    Private _descripcion As String
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _precio As Decimal
    Private _fecha_apertura As Date
    Private _dniusuario As String
    Private _latitud As String
    Private _longitud As String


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

    Public Property Codat As Integer
        Get
            Return _codat
        End Get
        Set(value As Integer)
            _codat = value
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

    Public Property Precio As Decimal
        Get
            Return _precio
        End Get
        Set(value As Decimal)
            _precio = value
        End Set
    End Property

    Public Property Fecha_apertura As Date
        Get
            Return _fecha_apertura
        End Get
        Set(value As Date)
            _fecha_apertura = value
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

    Public Property Latitud As String
        Get
            Return _latitud
        End Get
        Set(value As String)
            _latitud = value
        End Set
    End Property

    Public Property Longitud As String
        Get
            Return _longitud
        End Get
        Set(value As String)
            _longitud = value
        End Set
    End Property
End Class
