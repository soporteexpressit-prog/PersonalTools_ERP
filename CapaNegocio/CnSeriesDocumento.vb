Imports CapaDatos
Imports CapaObjetos
Public Class CnSeriesDocumento
    Private cls As New CdSeriesDocumento
    Public Function Cn_MantmSeriesDoc(ByRef obj As CoSeriesDocumento) As String
        Return cls.Cd_MantmSeriesDoc("[v1_pa_mant_series_documentos]", obj)
    End Function
End Class
