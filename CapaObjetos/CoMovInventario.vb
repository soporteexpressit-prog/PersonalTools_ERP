Imports System.Runtime.Remoting.Metadata.W3cXsd2001

Public Class CoMovInventario
    Private _codigo As Integer
    Private _codtipodoc As Integer
    Private _codmm As Integer
    Private _codcp As Integer
    Private _codtipcamb As Integer
    Private _tipomovimiento As String
    Private _nrodoc As String
    Private _codalm As Integer
    Private _dniuser As String
    Private _fdocumento As Date
    Private _estado As String
    Private _igv As Integer
    Private _lista As String
    Private _msj As String
    Private _total As Decimal
    Private _subtotal As Decimal
    Private _saldoanterior As Decimal

    Private _numdocidentidad As String
    Private _proveedor As String
    Private _producto As String
    Private _f1 As Date
    Private _f2 As Date
    Private _todos As Integer
    Private _observacion As String
    Private _codalm_destino As Integer
    Private _codsede As Integer
    Private _codps As Integer
    Private _proyecto As String
    Private _concepto As String
    Private _archivo As Byte()
    Private _nombrearchivo As String
    Private _Codreturn As Integer
    Private _dniresponsable As String
    Private _tipocta As String
    Private _ruc As String

    Private _fpago As Date
    Private _codcm As Integer
    Private _codfp As Integer
    Private _nrodocreferencia As String
    Private _liquidado As String
    Private _codbanco As Integer
    Private _codcta_ingreso As Integer
    Private _coderror As Integer

    Private _inversion As String
    Private _igv_condicion As String
    Private _codgasto As Integer
    Private _codingreso As Integer
    Public Property CodTipoDoc As Integer
        Get
            Return _codtipodoc
        End Get
        Set(value As Integer)
            _codtipodoc = value
        End Set
    End Property

    Public Property CodMM As Integer
        Get
            Return _codmm
        End Get
        Set(value As Integer)
            _codmm = value
        End Set
    End Property

    Public Property CodCP As Integer
        Get
            Return _codcp
        End Get
        Set(value As Integer)
            _codcp = value
        End Set
    End Property

    Public Property CodTipoCambio As Integer
        Get
            Return _codtipcamb
        End Get
        Set(value As Integer)
            _codtipcamb = value
        End Set
    End Property

    Public Property TipoMovimiento As String
        Get
            Return _tipomovimiento
        End Get
        Set(value As String)
            _tipomovimiento = value
        End Set
    End Property

    Public Property NumeroDocumento As String
        Get
            Return _nrodoc
        End Get
        Set(value As String)
            _nrodoc = value
        End Set
    End Property

    Public Property CodAlmacen As Integer
        Get
            Return _codalm
        End Get
        Set(value As Integer)
            _codalm = value
        End Set
    End Property

    Public Property DNIUsuario As String
        Get
            Return _dniuser
        End Get
        Set(value As String)
            _dniuser = value
        End Set
    End Property

    Public Property FechaDocumento As Date
        Get
            Return _fdocumento
        End Get
        Set(value As Date)
            _fdocumento = value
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

    Public Property IGV As Integer
        Get
            Return _igv
        End Get
        Set(value As Integer)
            _igv = value
        End Set
    End Property

    Public Property Lista As String
        Get
            Return _lista
        End Get
        Set(value As String)
            _lista = value
        End Set
    End Property

    Public Property Mensaje As String
        Get
            Return _msj
        End Get
        Set(value As String)
            _msj = value
        End Set
    End Property

    Public Property Proveedor As String
        Get
            Return _proveedor
        End Get
        Set(value As String)
            _proveedor = value
        End Set
    End Property

    Public Property Producto As String
        Get
            Return _producto
        End Get
        Set(value As String)
            _producto = value
        End Set
    End Property

    Public Property F1 As Date
        Get
            Return _f1
        End Get
        Set(value As Date)
            _f1 = value
        End Set
    End Property

    Public Property F2 As Date
        Get
            Return _f2
        End Get
        Set(value As Date)
            _f2 = value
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

    Public Property Total As Decimal
        Get
            Return _total
        End Get
        Set(value As Decimal)
            _total = value
        End Set
    End Property

    Public Property Subtotal As Decimal
        Get
            Return _subtotal
        End Get
        Set(value As Decimal)
            _subtotal = value
        End Set
    End Property

    Public Property Numdocidentidad As String
        Get
            Return _numdocidentidad
        End Get
        Set(value As String)
            _numdocidentidad = value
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

    Public Property Codalm_destino As Integer
        Get
            Return _codalm_destino
        End Get
        Set(value As Integer)
            _codalm_destino = value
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

    Public Property Codsede As Integer
        Get
            Return _codsede
        End Get
        Set(value As Integer)
            _codsede = value
        End Set
    End Property

    Public Property Codps As Integer
        Get
            Return _codps
        End Get
        Set(value As Integer)
            _codps = value
        End Set
    End Property

    Public Property Proyecto As String
        Get
            Return _proyecto
        End Get
        Set(value As String)
            _proyecto = value
        End Set
    End Property

    Public Property Concepto As String
        Get
            Return _concepto
        End Get
        Set(value As String)
            _concepto = value
        End Set
    End Property

    Public Function GetArchivo() As Byte()
        Return _archivo
    End Function

    Public Sub SetArchivo(value As Byte())
        _archivo = value
    End Sub

    Public Property Nombrearchivo As String
        Get
            Return _nombrearchivo
        End Get
        Set(value As String)
            _nombrearchivo = value
        End Set
    End Property

    Public Property Codreturn As Integer
        Get
            Return _Codreturn
        End Get
        Set(value As Integer)
            _Codreturn = value
        End Set
    End Property

    Public Property Dniresponsable As String
        Get
            Return _dniresponsable
        End Get
        Set(value As String)
            _dniresponsable = value
        End Set
    End Property

    Public Property Tipocta As String
        Get
            Return _tipocta
        End Get
        Set(value As String)
            _tipocta = value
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

    Public Property Fpago As Date
        Get
            Return _fpago
        End Get
        Set(value As Date)
            _fpago = value
        End Set
    End Property

    Public Property Codcm As Integer
        Get
            Return _codcm
        End Get
        Set(value As Integer)
            _codcm = value
        End Set
    End Property

    Public Property Codfp As Integer
        Get
            Return _codfp
        End Get
        Set(value As Integer)
            _codfp = value
        End Set
    End Property

    Public Property Nrodocreferencia As String
        Get
            Return _nrodocreferencia
        End Get
        Set(value As String)
            _nrodocreferencia = value
        End Set
    End Property

    Public Property Liquidado As String
        Get
            Return _liquidado
        End Get
        Set(value As String)
            _liquidado = value
        End Set
    End Property

    Public Property Codbanco As Integer
        Get
            Return _codbanco
        End Get
        Set(value As Integer)
            _codbanco = value
        End Set
    End Property

    Public Property Codcta_ingreso As Integer
        Get
            Return _codcta_ingreso
        End Get
        Set(value As Integer)
            _codcta_ingreso = value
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

    Public Property Inversion As String
        Get
            Return _inversion
        End Get
        Set(value As String)
            _inversion = value
        End Set
    End Property

    Public Property Igv_condicion As String
        Get
            Return _igv_condicion
        End Get
        Set(value As String)
            _igv_condicion = value
        End Set
    End Property

    Public Property Codgasto As Integer
        Get
            Return _codgasto
        End Get
        Set(value As Integer)
            _codgasto = value
        End Set
    End Property

    Public Property Codingreso As Integer
        Get
            Return _codingreso
        End Get
        Set(value As Integer)
            _codingreso = value
        End Set
    End Property

    Public Property Saldoanterior As Decimal
        Get
            Return _saldoanterior
        End Get
        Set(value As Decimal)
            _saldoanterior = value
        End Set
    End Property
End Class
