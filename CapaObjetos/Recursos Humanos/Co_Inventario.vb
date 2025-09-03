Public Class Co_Inventario
    Private _codigo As Integer
    Private _descripcion As String
    Private _codnav As String
    Private _numdias As Integer
    Private _lista_item As String

    Public Property Codigo As Integer
        Get
            Return _codigo
        End Get
        Set(value As Integer)
            _codigo = value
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

    Public Property Codnav As String
        Get
            Return _codnav
        End Get
        Set(value As String)
            _codnav = value
        End Set
    End Property

    Public Property Numdias As Integer
        Get
            Return _numdias
        End Get
        Set(value As Integer)
            _numdias = value
        End Set
    End Property

    Public Property Lista_item As String
        Get
            Return _lista_item
        End Get
        Set(value As String)
            _lista_item = value
        End Set
    End Property
End Class
