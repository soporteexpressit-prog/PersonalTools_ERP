Imports System.IO
Imports System.Windows.Forms

Public Class v1_FrmVisroDocumento
    Public exstension As String
    Public archivo As Byte()
    Dim tempFilePath As String
    Private Sub FrmVisorDocumento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If archivo IsNot Nothing AndAlso archivo.Length > 0 Then
            Dim appDirectory As String = Application.StartupPath
            tempFilePath = Path.Combine(appDirectory, "documento" & exstension)
            File.WriteAllBytes(tempFilePath, archivo)
            WebBrowser1.Navigate(New Uri(tempFilePath))
        Else
            MessageBox.Show("No se encontró el archivo PDF en la base de datos.")
        End If
    End Sub

End Class
