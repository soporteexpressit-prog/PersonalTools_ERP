Public Class CoUsuarios
    Private _operacion As Integer
    Private _dni As String
    Private _codsubarea As Integer
    Private _codcargo As Integer
    Private _nombre As String
    Private _ape_pat As String
    Private _ape_mat As String
    Private _clave As String
    Private _tipo As String
    Private _estado As String
    Private _coderror As Integer
    Private _permisos As String
    Private _fecha As Date
    Private _usuarioremoto As String
    Private _sede As String
    Private _tipo_permisos As String
    Private _formulario As String
    Private _area As String
    Private _correo As String
    Private _telefono As String
    Private _ruc As String
    Private _abreviatura As String
    Public Property Operacion As Integer
        Get
            Return _operacion
        End Get
        Set(value As Integer)
            _operacion = value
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

    Public Property Codsubarea As Integer
        Get
            Return _codsubarea
        End Get
        Set(value As Integer)
            _codsubarea = value
        End Set
    End Property

    Public Property Codcargo As Integer
        Get
            Return _codcargo
        End Get
        Set(value As Integer)
            _codcargo = value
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

    Public Property Ape_pat As String
        Get
            Return _ape_pat
        End Get
        Set(value As String)
            _ape_pat = value
        End Set
    End Property

    Public Property Ape_mat As String
        Get
            Return _ape_mat
        End Get
        Set(value As String)
            _ape_mat = value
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

    Public Property Tipo As String
        Get
            Return _tipo
        End Get
        Set(value As String)
            _tipo = value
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

    Public Property Coderror As Integer
        Get
            Return _coderror
        End Get
        Set(value As Integer)
            _coderror = value
        End Set
    End Property

    Public Property Permisos As String
        Get
            Return _permisos
        End Get
        Set(value As String)
            _permisos = value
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

    Public Property Usuarioremoto As String
        Get
            Return _usuarioremoto
        End Get
        Set(value As String)
            _usuarioremoto = value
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

    Public Property Tipo_permisos As String
        Get
            Return _tipo_permisos
        End Get
        Set(value As String)
            _tipo_permisos = value
        End Set
    End Property

    Public Property Formulario As String
        Get
            Return _formulario
        End Get
        Set(value As String)
            _formulario = value
        End Set
    End Property

    Public Property Area As String
        Get
            Return _area
        End Get
        Set(value As String)
            _area = value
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

    Public Property Telefono As String
        Get
            Return _telefono
        End Get
        Set(value As String)
            _telefono = value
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

    Public Property Abreviatura As String
        Get
            Return _abreviatura
        End Get
        Set(value As String)
            _abreviatura = value
        End Set
    End Property
End Class
