Public Class CoDocumentos
    Private _Operacion As Integer
    Private _Id As Integer
    Private _CodDoc As Integer
    Private _DniResponsable As String
    Private _FechaCreacion As Date
    Private _CodSubarea As Integer
    Private _CodGaprobador As Integer
    Private _TipoDocumento As String
    Private _Titulo As String
    Private _Descripcion As String
    Private _Estado As String
    Private _PalabraClave As String
    Private _Tamaño As String
    Private _Extension As String
    Private _Archivo As Byte()
    Private _CodSede As Integer
    Private _DniUser As String
    Private _Mensaje As String
    Private _CodigoError As Integer
    Private _CodigoRetorno As Integer
    Private _RutaArchivo As String
    Private _TipoAcceso As String
    Private _Numversion As Integer
    Private _CodDocPrincipal As Integer
    Private _CodigoInterno As String
    Public Property Operacion As Integer
        Get
            Return _Operacion
        End Get
        Set(value As Integer)
            _Operacion = value
        End Set
    End Property

    Public Property Id As Integer
        Get
            Return _Id
        End Get
        Set(value As Integer)
            _Id = value
        End Set
    End Property

    Public Property CodDoc As Integer
        Get
            Return _CodDoc
        End Get
        Set(value As Integer)
            _CodDoc = value
        End Set
    End Property

    Public Property DniResponsable As String
        Get
            Return _DniResponsable
        End Get
        Set(value As String)
            _DniResponsable = value
        End Set
    End Property

    Public Property FechaCreacion As Date
        Get
            Return _FechaCreacion
        End Get
        Set(value As Date)
            _FechaCreacion = value
        End Set
    End Property

    Public Property CodSubarea As Integer
        Get
            Return _CodSubarea
        End Get
        Set(value As Integer)
            _CodSubarea = value
        End Set
    End Property

    Public Property CodGaprobador As Integer
        Get
            Return _CodGaprobador
        End Get
        Set(value As Integer)
            _CodGaprobador = value
        End Set
    End Property

    Public Property TipoDocumento As String
        Get
            Return _TipoDocumento
        End Get
        Set(value As String)
            _TipoDocumento = value
        End Set
    End Property

    Public Property Titulo As String
        Get
            Return _Titulo
        End Get
        Set(value As String)
            _Titulo = value
        End Set
    End Property

    Public Property Descripcion As String
        Get
            Return _Descripcion
        End Get
        Set(value As String)
            _Descripcion = value
        End Set
    End Property

    Public Property Estado As String
        Get
            Return _Estado
        End Get
        Set(value As String)
            _Estado = value
        End Set
    End Property

    Public Property PalabraClave As String
        Get
            Return _PalabraClave
        End Get
        Set(value As String)
            _PalabraClave = value
        End Set
    End Property

    Public Property Tamaño As String
        Get
            Return _Tamaño
        End Get
        Set(value As String)
            _Tamaño = value
        End Set
    End Property

    Public Property Extension As String
        Get
            Return _Extension
        End Get
        Set(value As String)
            _Extension = value
        End Set
    End Property

    Public Function GetArchivo() As Byte()
        Return _Archivo
    End Function

    Public Sub SetArchivo(value As Byte())
        _Archivo = value
    End Sub

    Public Property CodSede As Integer
        Get
            Return _CodSede
        End Get
        Set(value As Integer)
            _CodSede = value
        End Set
    End Property

    Public Property DniUser As String
        Get
            Return _DniUser
        End Get
        Set(value As String)
            _DniUser = value
        End Set
    End Property

    Public Property Mensaje As String
        Get
            Return _Mensaje
        End Get
        Set(value As String)
            _Mensaje = value
        End Set
    End Property

    Public Property CodigoError As Integer
        Get
            Return _CodigoError
        End Get
        Set(value As Integer)
            _CodigoError = value
        End Set
    End Property

    Public Property CodigoRetorno As Integer
        Get
            Return _CodigoRetorno
        End Get
        Set(value As Integer)
            _CodigoRetorno = value
        End Set
    End Property

    Public Property RutaArchivo As String
        Get
            Return _RutaArchivo
        End Get
        Set(value As String)
            _RutaArchivo = value
        End Set
    End Property

    Public Property TipoAcceso As String
        Get
            Return _TipoAcceso
        End Get
        Set(value As String)
            _TipoAcceso = value
        End Set
    End Property

    Public Property Numversion As Integer
        Get
            Return _Numversion
        End Get
        Set(value As Integer)
            _Numversion = value
        End Set
    End Property

    Public Property CodDocPrincipal As Integer
        Get
            Return _CodDocPrincipal
        End Get
        Set(value As Integer)
            _CodDocPrincipal = value
        End Set
    End Property

    Public Property CodigoInterno As String
        Get
            Return _CodigoInterno
        End Get
        Set(value As String)
            _CodigoInterno = value
        End Set
    End Property
End Class
