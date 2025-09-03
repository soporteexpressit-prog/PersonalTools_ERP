Public Class CoMarcas
    Private _operacion As Integer
    Private _cod As Integer
    Private _codtipobien As Integer
    Private _descripcion As String
    Private _coderror As Integer
    Private _codreturn As Integer


    Private _usuario As String
    Private _correo As String
    Private _principal As Integer
    Private _codgrupo As Integer
    Private _codhojademanda As String
    Private _clasificacion As String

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

    Public Property Codtipobien As Integer
        Get
            Return _codtipobien
        End Get
        Set(value As Integer)
            _codtipobien = value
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

    Public Property Usuario As String
        Get
            Return _usuario
        End Get
        Set(value As String)
            _usuario = value
        End Set
    End Property


    Public Property Principal As Integer
        Get
            Return _principal
        End Get
        Set(value As Integer)
            _principal = value
        End Set
    End Property

    Public Property Codhojademanda As String
        Get
            Return _codhojademanda
        End Get
        Set(value As String)
            _codhojademanda = value
        End Set
    End Property

    Public Property Codgrupo As Integer
        Get
            Return _codgrupo
        End Get
        Set(value As Integer)
            _codgrupo = value
        End Set
    End Property

    Public Property Correo As String
        Get
            Return _correo
        End Get
        Set(value As String)
            _correo = value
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
End Class
