Public Class DataReaderAdapter
    Inherits System.Data.Common.DataAdapter
    Public Function FillFromReader(dataTable As DataTable, dataReader As IDataReader) As Integer
        Return Me.Fill(dataTable, dataReader)
    End Function
End Class
