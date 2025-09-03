Public Class CoCtaCredencial

    Private _operacion As Integer
    Private _codcre As Integer
    Private _dni As String
    Private _codgc As Integer
    Private _user_dominio As String
    Private _clave_dominio As String
    Private _user_email As String
    Private _clave_email As String
    Private _fechaapertura As Date
    Private _fechabaja As Date
    Private _iduser As String
    Private _coderror As Integer
    Private _codreturn As Integer
    Private _link As String
    Private _ip As String
    Private _nombre As String

    Private _codca As Integer
    Private _nombreapp As String
    Private _usuario As String
    Private _clave As String

    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
        End Set
    End Property

    Public Property Codcre As Integer
        Get
            Return _codcre
        End Get
        Set(value As Integer)
            _codcre = value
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

    Public Property Codgc As Integer
        Get
            Return _codgc
        End Get
        Set(value As Integer)
            _codgc = value
        End Set
    End Property

    Public Property User_dominio As String
        Get
            Return _user_dominio
        End Get
        Set(value As String)
            _user_dominio = value
        End Set
    End Property

    Public Property Clave_dominio As String
        Get
            Return _clave_dominio
        End Get
        Set(value As String)
            _clave_dominio = value
        End Set
    End Property

    Public Property User_email As String
        Get
            Return _user_email
        End Get
        Set(value As String)
            _user_email = value
        End Set
    End Property

    Public Property Clave_email As String
        Get
            Return _clave_email
        End Get
        Set(value As String)
            _clave_email = value
        End Set
    End Property

    Public Property Fechaapertura As Date
        Get
            Return _fechaapertura
        End Get
        Set(value As Date)
            _fechaapertura = value
        End Set
    End Property

    Public Property Fechabaja As Date
        Get
            Return _fechabaja
        End Get
        Set(value As Date)
            _fechabaja = value
        End Set
    End Property

    Public Property Iduser As String
        Get
            Return _iduser
        End Get
        Set(value As String)
            _iduser = value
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

    Public Property Codca As Integer
        Get
            Return _codca
        End Get
        Set(value As Integer)
            _codca = value
        End Set
    End Property

    Public Property Nombreapp As String
        Get
            Return _nombreapp
        End Get
        Set(value As String)
            _nombreapp = value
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

    Public Property Clave As String
        Get
            Return _clave
        End Get
        Set(value As String)
            _clave = value
        End Set
    End Property

    Public Property Link As String
        Get
            Return _link
        End Get
        Set(value As String)
            _link = value
        End Set
    End Property

    Public Property Ip As String
        Get
            Return _ip
        End Get
        Set(value As String)
            _ip = value
        End Set
    End Property

    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property
End Class
