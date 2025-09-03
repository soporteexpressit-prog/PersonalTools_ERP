Public Class Co_Capacitacion
    Private _ubicacion As String
    Private _idcentrocapacitacion As String
    Private _centrocapacitacion As String
    Private _idtipocurso As String
    Private _tipocurso As String
    Private _curso As String
    Private _detalle As String
    Private _expositor As String
    Private _duracion_horas As Decimal
    Private _fechainicio As Date
    Private _fechafin As Date
    Private _lista_dni As String
    Private _costo As Decimal
    Private _presupuesto As Decimal

    Private _todos As Integer

    Private _coderror As Integer
    Private _codreturn As Integer
    Private _array As String
    Private _cantidad As Integer
    Private _dni_generico As String
    Private _orden As String
    Private _sexo As String


    Private _codigo As Integer
    Private _dniemisor As String
    Private _dnisolicitante As String
    Private _codsede As Integer
    Private _codcomunidad As Integer
    Private _descripcion As String
    Private _mediorecepcion As String
    Private _tipoqueja1 As String
    Private _tipoqueja2 As String
    Private _fecha1 As Date
    Private _fecha2 As Date
    Private _estado As String
    Private _derivado As String
    Private _respuesta As String
    Private _comentario As String
    Private _fecha3 As Date
    Private _dniuser As String
    Private _rucempresa As String
    Private _archivo As Byte()
    Private _extension As String
    Private _codpa As Integer
    Private _programaid As Integer
    Private _tipodocumento As String
    Private _documento As String
    Private _importe As Decimal
    Private _numpersonas As Integer
    Private _tipo_archivo As String
    Public Property Ubicacion As String
        Get
            Return _ubicacion
        End Get
        Set(value As String)
            _ubicacion = value
        End Set
    End Property

    Public Property Idcentrocapacitacion As String
        Get
            Return _idcentrocapacitacion
        End Get
        Set(value As String)
            _idcentrocapacitacion = value
        End Set
    End Property

    Public Property Idtipocurso As String
        Get
            Return _idtipocurso
        End Get
        Set(value As String)
            _idtipocurso = value
        End Set
    End Property

    Public Property Curso As String
        Get
            Return _curso
        End Get
        Set(value As String)
            _curso = value
        End Set
    End Property

    Public Property Detalle As String
        Get
            Return _detalle
        End Get
        Set(value As String)
            _detalle = value
        End Set
    End Property

    Public Property Expositor As String
        Get
            Return _expositor
        End Get
        Set(value As String)
            _expositor = value
        End Set
    End Property

    Public Property Duracion_horas As Decimal
        Get
            Return _duracion_horas
        End Get
        Set(value As Decimal)
            _duracion_horas = value
        End Set
    End Property

    Public Property Fechainicio As Date
        Get
            Return _fechainicio
        End Get
        Set(value As Date)
            _fechainicio = value
        End Set
    End Property

    Public Property Fechafin As Date
        Get
            Return _fechafin
        End Get
        Set(value As Date)
            _fechafin = value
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

    Public Property Todos As Integer
        Get
            Return _todos
        End Get
        Set(value As Integer)
            _todos = value
        End Set
    End Property

    Public Property Centrocapacitacion As String
        Get
            Return _centrocapacitacion
        End Get
        Set(value As String)
            _centrocapacitacion = value
        End Set
    End Property

    Public Property Tipocurso As String
        Get
            Return _tipocurso
        End Get
        Set(value As String)
            _tipocurso = value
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

    Public Property Costo As Decimal
        Get
            Return _costo
        End Get
        Set(value As Decimal)
            _costo = value
        End Set
    End Property

    Public Property Presupuesto As Decimal
        Get
            Return _presupuesto
        End Get
        Set(value As Decimal)
            _presupuesto = value
        End Set
    End Property

    Public Property Cantidad As Integer
        Get
            Return _cantidad
        End Get
        Set(value As Integer)
            _cantidad = value
        End Set
    End Property

    Public Property Dni_generico As String
        Get
            Return _dni_generico
        End Get
        Set(value As String)
            _dni_generico = value
        End Set
    End Property

    Public Property Orden As String
        Get
            Return _orden
        End Get
        Set(value As String)
            _orden = value
        End Set
    End Property

    Public Property Sexo As String
        Get
            Return _sexo
        End Get
        Set(value As String)
            _sexo = value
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

    Public Property Dniemisor As String
        Get
            Return _dniemisor
        End Get
        Set(value As String)
            _dniemisor = value
        End Set
    End Property

    Public Property Dnisolicitante As String
        Get
            Return _dnisolicitante
        End Get
        Set(value As String)
            _dnisolicitante = value
        End Set
    End Property

    Public Property Codsede As Integer
        Get
            Return _codsede
        End Get
        Set(value As Integer)
            _codsede = value
        End Set
    End Property

    Public Property Codcomunidad As Integer
        Get
            Return _codcomunidad
        End Get
        Set(value As Integer)
            _codcomunidad = value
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

    Public Property Mediorecepcion As String
        Get
            Return _mediorecepcion
        End Get
        Set(value As String)
            _mediorecepcion = value
        End Set
    End Property

    Public Property Tipoqueja1 As String
        Get
            Return _tipoqueja1
        End Get
        Set(value As String)
            _tipoqueja1 = value
        End Set
    End Property

    Public Property Tipoqueja2 As String
        Get
            Return _tipoqueja2
        End Get
        Set(value As String)
            _tipoqueja2 = value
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

    Public Property Estado As String
        Get
            Return _estado
        End Get
        Set(value As String)
            _estado = value
        End Set
    End Property

    Public Property Derivado As String
        Get
            Return _derivado
        End Get
        Set(value As String)
            _derivado = value
        End Set
    End Property

    Public Property Respuesta As String
        Get
            Return _respuesta
        End Get
        Set(value As String)
            _respuesta = value
        End Set
    End Property

    Public Property Comentario As String
        Get
            Return _comentario
        End Get
        Set(value As String)
            _comentario = value
        End Set
    End Property

    Public Property Fecha3 As Date
        Get
            Return _fecha3
        End Get
        Set(value As Date)
            _fecha3 = value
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

    Public Property Rucempresa As String
        Get
            Return _rucempresa
        End Get
        Set(value As String)
            _rucempresa = value
        End Set
    End Property

    Public Function GetArchivo() As Byte()
        Return _archivo
    End Function

    Public Sub SetArchivo(value As Byte())
        _archivo = value
    End Sub

    Public Property Extension As String
        Get
            Return _extension
        End Get
        Set(value As String)
            _extension = value
        End Set
    End Property

    Public Property Codpa As Integer
        Get
            Return _codpa
        End Get
        Set(value As Integer)
            _codpa = value
        End Set
    End Property

    Public Property Programaid As Integer
        Get
            Return _programaid
        End Get
        Set(value As Integer)
            _programaid = value
        End Set
    End Property

    Public Property Tipodocumento As String
        Get
            Return _tipodocumento
        End Get
        Set(value As String)
            _tipodocumento = value
        End Set
    End Property

    Public Property Documento As String
        Get
            Return _documento
        End Get
        Set(value As String)
            _documento = value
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

    Public Property Numpersonas As Integer
        Get
            Return _numpersonas
        End Get
        Set(value As Integer)
            _numpersonas = value
        End Set
    End Property

    Public Property Tipo_archivo As String
        Get
            Return _tipo_archivo
        End Get
        Set(value As String)
            _tipo_archivo = value
        End Set
    End Property
End Class
