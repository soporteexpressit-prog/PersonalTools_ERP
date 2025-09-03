Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinEditors
Imports Infragistics.Win.UltraWinGrid
Imports Infragistics.Win.UltraWinGrid.ExcelExport

Public Class basicas
    'CONFIGURACION DE ESTANDARES GLOBALES'

    Public Shared Function Filtrar_Tabla(tabla As UltraGrid, filtrar As Boolean) As Integer
        'Configuracion para realizar un filtro estandar para todas las grillas que invoquemos
        If (filtrar) Then
            tabla.DisplayLayout.Override.AllowRowFiltering = DefaultableBoolean.True
            tabla.DisplayLayout.Override.FilterUIType = FilterUIType.FilterRow
            'tabla.DisplayLayout.Override.AllowRowSummaries = DefaultableBoolean.True
        Else
            Dim band As UltraGridBand
            For Each band In tabla.DisplayLayout.Bands
                ' ya que todas las filas de una banda tienen los mismos filtros en RowFilterMode.AllRowsInBand this
                ' limpiará los filtros
                band.ColumnFilters.ClearAllFilters()
            Next
            tabla.DisplayLayout.Override.AllowRowFiltering = DefaultableBoolean.False
            'tabla.DisplayLayout.Override.AllowRowSummaries = DefaultableBoolean.False
            'tabla.DisplayLayout.Override.SummaryDisplayArea = SummaryDisplayAreas.tr
        End If
        Return 0
    End Function
    Public Shared Function ListarTiposDocumentos(cbx As UltraCombo)
        Dim cn_areas As New CnAreas

        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarTiposDocumentos()
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Tipos Documentos"
        With cbx
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
        Return 0
    End Function
    Public Shared Function ConsultarCuentaxCodigo(txt As UltraTextEditor, txtdescripcion As UltraTextEditor)
        Dim cn_areas As New CnAreas
        Dim obj As New CoAreas
        obj.Cod = txt.Text

        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarCuentaContable(obj)
        tb.TableName = "tmp"
        txt.AccessibleDescription = tb.Rows(0)(0)
        txt.Text = tb.Rows(0)(1)
        txtdescripcion.Text = tb.Rows(0)(2)
        Return 0
    End Function
    Public Shared Function ListarTiposDoc(cbx As UltraCombo)
        Dim cn_areas As New CnAreas
        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarTiposDoc()
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Tipos Documentos"
        With cbx
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
        Return 0
    End Function
    Public Shared Function ListarSede(cbx As UltraCombo)

        Dim cn_areas As New CnAreas
        Dim obj As New CoAreas
        obj.Ruc = FI_RucEmpresa

        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarSedes(obj)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Sede"
        With cbx
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
        Return 0
    End Function
    Public Shared Function ListarTipoCambio(cbx As UltraCombo)

        Dim cn_areas As New CnAreas
        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarTipoCambio()
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Tipo Cambio"
        With cbx
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
        Return 0
    End Function
    Public Shared Function ObtenerSaldoAnteriorCaja(codmoneda As Integer) As Decimal

        Dim cn_areas As New CnAreas
        Dim obj As New CoAreas
        obj.Cod = codmoneda
        Return cn_areas.Cn_ObtenerSaldoCajaAnterior(obj)
    End Function
    Public Shared Function ListarMoneda(cbx As UltraCombo)

        Dim cn_areas As New CnAreas
        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarMoneda()
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Moneda"
        With cbx
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
        Return 0
    End Function
    Public Shared Function ExportarExcel(folder As FolderBrowserDialog, nombre As String, dtg As UltraGrid) As String

        If (dtg.Rows.Count = 0) Then
            msj_advert("No existen Registros vuelva a Buscar por Favor")
            Return ""
        Else
            If folder.ShowDialog() = 1 Then
                Dim ridToToExcel = New UltraGridExcelExporter()
                Dim ruta As String = folder.SelectedPath & "\" & nombre & "" & Now.Date.ToShortDateString.Replace("/", "_") & "_" & "" & Now.Hour.ToString & "" & Now.Minute.ToString & "" & Now.Second.ToString & ".xlsx"
                ridToToExcel.Export(dtg, ruta)
                msj_ok("Documento Exportado Correctamente")
                System.Diagnostics.Process.Start(ruta)
            End If
        End If
        Return ""
    End Function
    Public Shared Function FormatearComoDecimal(valor As String) As String
        Return String.Format(CultureInfo.InvariantCulture, "{0:F2}", Decimal.Parse(valor))
    End Function
    Public Shared Function ObtenerSaldoCaja(txt As TextBox, codsede As Integer, codtipocambio As Integer)

        Dim cn_areas As New CnAreas
        Dim obj As New CoAreas
        obj.Codsede = codsede
        obj.Codtipocambio = codtipocambio
        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarSaldoCaja(obj)
        If (tb.Rows.Count = 0) Then
            VP_CodCm = 0
            txt.Text = "0"
        Else
            VP_CodCm = tb.Rows(0)(0)
            txt.Text = FormatearComoDecimal(tb.Rows(0)(1))
        End If
        Return 0
    End Function
    Public Shared Function ListarFormaPago(cbx As UltraCombo)

        Dim cn_areas As New CnAreas
        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarFormaPago()
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Forma Pago"
        With cbx
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
        Return 0
    End Function
    Public Shared Function ListarBanco(cbx As UltraCombo, codmoneda As Integer)

        Dim cn_areas As New CnAreas
        Dim tb As New DataTable
        tb = cn_areas.Cn_v1_ConsultarBancosxMoneda(codmoneda)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Banco"
        With cbx
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
        Return 0
    End Function
    Public Shared Function FormatoCampoActivo(campo As TextBox) As Integer
        'Confirguramos en estilo para nuestra casilla de texto cuando esta activa
        campo.SelectAll()
        campo.BackColor = Color.Khaki
        campo.ForeColor = Color.Black
        Return 0
    End Function
    Public Shared Function FormatoCampoInactivo(campo As TextBox) As Integer
        'Confirguramos en estilo para nuestra casilla de texto cuando esta inactivo
        campo.BackColor = Color.White
        campo.ForeColor = Color.Black
        Return 0
    End Function

    Public Shared Sub ValidarNumeros(e As KeyPressEventArgs)
        'Validamos para ingresar solo numeros
        If InStr("0123456789" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    Public Shared Sub ValidarNumerosTarjetas(e As KeyPressEventArgs)
        'Validamos para ingresar solo numeros
        If InStr("0123456789-" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    Public Shared Sub ValidarLetras(e As KeyPressEventArgs)
        'Validamos para ingresar solo letras
        If InStr("qwertyuiopñlkjhgfdsazxcvbnmQWERTYUIOPÑLKJHGFDSAZXCVBNM,.áó-_ " & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    Public Shared Sub ValidarLetrasCasoSql(e As KeyPressEventArgs)
        'Validamos para ingresar solo letras
        If InStr("1234567890qwertyuiopasdfghjklñzxcvbnm -QWERTYUIOPÑLKJHGFDSAZXCVBNM" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    Public Shared Sub ValidarLetras_sincoma(e As KeyPressEventArgs)
        'Validamos para ingresar solo letras
        If InStr("qwertyuiopñlkjhgfdsazxcvbnmQWERTYU1234567890IOPÑLKJHGFDSAZXCVBNM.áó_ " & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    Public Shared Sub ValidarLetrasyNumeros(e As KeyPressEventArgs)
        'Validamos para ingresar solo letras y numeros
        If InStr("qwertyuiopñlkjhgfdsazxcvbnmQWERTYUIOPÑLKJHGFDSAZXCVBNM,.áó-_ 0123456789" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Public Shared Sub ValidarNumerosDecimales(e As KeyPressEventArgs)
        'Validamos para ingresar solo los numeros decimales
        If InStr("0123456789.," & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    Public Shared Sub ValidarNumerosDecimalessin_coma(e As KeyPressEventArgs)
        'Validamos para ingresar solo los numeros decimales
        If InStr("0123456789." & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Public Shared Function Ruta_Reporte(nombres As String) As String
        'Indicamos la ruta donde se encuestran todos nuestros reportes
        Dim s As String = Application.StartupPath & "\Reportes\" & nombres
        Return s
    End Function
    Public Shared Sub controlException(modulo As [String], ex As Exception)

        'Nuestro control de excepciones nos ayuda a poder controlar si se genera algun error de codigo en el sistema,para que el sistema'
        'no se cierre automaticamente'
        Dim mensaje As String = "Excepción: " & ex.Message & vbCr & "Módulo: " & modulo & vbCr & "Método: " & ex.TargetSite.Name & vbCr & "Por favor notifique al Área de Sistemas" & vbCr & "Por favor indique en su mensaje la información mostrada en éste formulario " & vbCr & "así como una explicación de que acciones previas provocaron ésta exceptión"
        mensaje = mensaje.ToUpper
        Dim titulo As String = "Excepción inesperada en el Sistema"
        titulo = titulo.ToUpper
        MessageBox.Show(mensaje, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)


    End Sub

    Public Shared Sub Formato_Tablas_Grid_TablasMaestrasSSGG(nombre As UltraGrid)
        'Le brindamos el formato que necesitamos para nuestra grilla de Tablas Maestros de SSGG

        nombre.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular, GraphicsUnit.Point, CType(0, Byte))
        With nombre.DisplayLayout
            .Appearance.TextVAlign = VAlign.Middle
            .Override.AllowDelete = DefaultableBoolean.False
            .EmptyRowSettings.ShowEmptyRows = True
            .RowConnectorColor = Color.Red
            .RowConnectorStyle = RowConnectorStyle.Dashed
            .Override.AllowColSizing = AllowColSizing.Free
            .Override.AllowUpdate = DefaultableBoolean.True
            .Override.AllowMultiCellOperations = AllowMultiCellOperation.CopyWithHeaders
            With .Appearance
                .ImageHAlign = HAlign.Default
                .ImageVAlign = VAlign.Middle
                .TextHAlign = HAlign.Left
                .TextVAlign = VAlign.Middle
                .BackColor = Color.White
                .BorderColor = Color.Gainsboro
                .BorderColor2 = Color.Gainsboro
                .ForeColor = Color.Black
            End With
            With .GroupByBox
                .BorderStyle = UIElementBorderStyle.Solid
                .Hidden = True
                With .Appearance
                    .BackColor = Color.White
                    .BackColor2 = Color.White
                    .BackGradientStyle = GradientStyle.Vertical
                    .BorderColor = SystemColors.Window
                End With
            End With
            With .Override
                With .HeaderAppearance
                    .TextHAlignAsString = "Center"
                    .TextVAlignAsString = "Middle"
                End With
                With .RowAppearance
                    .BackColor = SystemColors.Window
                    .BorderColor = Color.Silver
                End With
                With .SelectedRowAppearance
                    .ForeColor = Color.Black
                    .FontData.Bold = DefaultableBoolean.True
                    .BackColor = Color.LightYellow
                    .BackColor2 = Color.LightYellow
                    .FontData.BoldAsString = "true"
                    .FontData.Name = "Segoe UI"
                    .FontData.SizeInPoints = 8.0!
                    .ForeColor = Color.Black
                    .TextVAlignAsString = "Middle"
                End With
                With .ActiveRowAppearance
                    .ForeColor = Color.Black
                    .FontData.Bold = DefaultableBoolean.True
                    .BackColor = Color.LightYellow
                    .BackColor2 = Color.LightYellow
                    .FontData.BoldAsString = "true"
                    .FontData.Name = "Segoe UI"
                    .FontData.SizeInPoints = 8.0!
                    .ForeColor = Color.Black
                    .TextVAlignAsString = "Middle"
                End With
                With .ActiveCellAppearance
                    .ForeColor = Color.Black
                    .FontData.Bold = DefaultableBoolean.True
                    .BackColor = Color.LightYellow
                    .BackColor2 = Color.LightYellow
                    .FontData.BoldAsString = "true"
                    .FontData.Name = "Segoe UI"
                    .FontData.SizeInPoints = 8.0!
                    .ForeColor = Color.Black
                    .TextVAlignAsString = "Middle"
                End With
                With .RowPreviewAppearance
                    .ForeColor = Color.Black
                    .FontData.Bold = DefaultableBoolean.True
                    .BackColor = Color.LightYellow
                    .BackColor2 = Color.LightYellow
                    .FontData.BoldAsString = "true"
                    .FontData.Name = "Segoe UI"
                    .FontData.SizeInPoints = 8.0!
                    .ForeColor = Color.Black
                    .TextVAlignAsString = "Middle"
                End With
            End With
        End With
    End Sub

    Public Shared Sub Formato_Tablas_Grid(nombre As UltraGrid)
        Dim color_marron As Color
        color_marron = Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))

        Dim color_crema As Color
        color_crema = Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))


        Dim color_seleccion As Color
        color_seleccion = Color.FromArgb(150, 133, 193, 233)

        nombre.Font = New Font("Segoe UI", 8.5!, FontStyle.Regular, GraphicsUnit.Point, CType(0, Byte))
        With nombre.DisplayLayout
            .Appearance.TextVAlign = VAlign.Middle
            .Override.AllowDelete = DefaultableBoolean.False
            .EmptyRowSettings.ShowEmptyRows = True

            .RowConnectorColor = Color.Red
            .RowConnectorStyle = RowConnectorStyle.Dashed

            .Override.AllowUpdate = DefaultableBoolean.True
            .Override.CellClickAction = CellClickAction.CellSelect
            .Override.AllowMultiCellOperations = AllowMultiCellOperation.Copy
            .Override.ColumnAutoSizeMode = ColumnAutoSizeMode.AllRowsInBand

            .ScrollStyle = ScrollStyle.Immediate
            With .Appearance
                .ImageHAlign = HAlign.Default
                .ImageVAlign = VAlign.Middle
                .TextHAlign = HAlign.Left
                .TextVAlign = VAlign.Middle
                .BackColor = color_crema
                .BackColor2 = color_crema
                .BorderColor = Color.Gainsboro
                .BorderColor2 = Color.Gainsboro
                .ForeColor = Color.Black
            End With
            With .GroupByBox
                .BorderStyle = UIElementBorderStyle.Solid
                .Hidden = True
                With .Appearance
                    .BackColor = Color.White
                    .BackColor2 = Color.White
                    .BackGradientStyle = GradientStyle.Vertical
                    .BorderColor = SystemColors.Window
                End With
            End With
            With .Override
                With .HeaderAppearance
                    .TextHAlignAsString = "Center"
                    .TextVAlignAsString = "Middle"
                    .BackColor = color_crema
                    .BackColor2 = color_crema
                    .ForeColor = Color.Black
                End With
                With .RowAppearance
                    .BackColor = SystemColors.Window
                    .BorderColor = Color.Silver
                End With
                With .SelectedRowAppearance
                    .TextVAlignAsString = "Middle"
                    .BackColor = color_seleccion
                    .BackColor2 = color_seleccion
                    .ForeColor = Color.Black
                End With
                With .FilterCellAppearance
                    .TextVAlignAsString = "Middle"
                End With

                With .ActiveCellAppearance
                    .TextVAlignAsString = "Middle"
                    .BackColor = color_seleccion
                    .BackColor2 = color_seleccion
                    .ForeColor = Color.Black
                End With
                With .ActiveRowAppearance
                    .TextVAlignAsString = "Middle"
                    .BackColor = color_seleccion
                    .BackColor2 = color_seleccion
                    .ForeColor = Color.Black
                End With
                With .RowPreviewAppearance
                    .TextVAlignAsString = "Middle"
                End With
            End With
        End With
    End Sub
    Public Shared Sub Formato_Tablas_Grid_Pivot(nombre As UltraGrid)
        Dim color_marron As Color
        color_marron = Color.FromArgb(CType(CType(84, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(50, Byte), Integer))

        Dim color_crema As Color
        color_crema = Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        nombre.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point, CType(0, Byte))
        With nombre.DisplayLayout
            .Appearance.TextVAlign = VAlign.Middle
            .Override.AllowDelete = DefaultableBoolean.False
            .EmptyRowSettings.ShowEmptyRows = False

            .RowConnectorColor = Color.Red
            .RowConnectorStyle = RowConnectorStyle.Dashed

            '.Override.AllowColSizing = AllowColSizing.Free
            .Override.AllowUpdate = DefaultableBoolean.True
            .Override.CellClickAction = CellClickAction.CellSelect
            .Override.AllowMultiCellOperations = AllowMultiCellOperation.Copy
            .Override.ColumnAutoSizeMode = ColumnAutoSizeMode.AllRowsInBand

            .ScrollStyle = ScrollStyle.Immediate
            With .Appearance
                .ImageHAlign = HAlign.Default
                .ImageVAlign = VAlign.Middle
                .TextHAlign = HAlign.Left
                .TextVAlign = VAlign.Middle
                '.BackColor = Color.Transparent
                '.BorderColor = Color.Black
                '.BorderColor2 = Color.Black
                .ForeColor = Color.Black
            End With

            With .GroupByBox
                .BorderStyle = UIElementBorderStyle.Solid
                .Hidden = True
                With .Appearance
                    '.BackColor = Color.Transparent
                    '.BackColor2 = Color.Transparent
                    .BackGradientStyle = GradientStyle.Vertical
                    '.BorderColor = Color.Black
                    '.BorderColor2 = Color.Black
                End With
            End With
            With .Override
                With .HeaderAppearance
                    .TextHAlignAsString = "Center"
                    .TextVAlignAsString = "Middle"
                    .BackColor = Color.White
                    .BackColor2 = Color.White
                    .ForeColor = Color.Black
                End With
                With .RowAppearance
                    .BackColor = SystemColors.Window
                    .BorderColor = Color.Silver
                End With
                With .SelectedRowAppearance
                    .TextVAlignAsString = "Middle"
                    .BackColor = Color.Khaki
                    .BackColor2 = Color.Khaki
                    .ForeColor = Color.Black
                    .FontData.BoldAsString = "true"
                    .FontData.Name = "Segoe UI"
                    .FontData.SizeInPoints = 9.0!
                End With
                With .FilterCellAppearance
                    .TextVAlignAsString = "Middle"
                End With

                With .ActiveCellAppearance
                    .TextVAlignAsString = "Middle"
                    .BackColor = Color.Khaki
                    .BackColor2 = Color.Khaki
                    .ForeColor = Color.Black
                    .FontData.BoldAsString = "true"
                    .FontData.Name = "Segoe UI"
                    .FontData.SizeInPoints = 9.0!
                End With
                With .ActiveRowAppearance
                    .TextVAlignAsString = "Middle"
                    .BackColor = Color.Khaki
                    .BackColor2 = Color.Khaki
                    .ForeColor = Color.Black
                    .FontData.BoldAsString = "true"
                    .FontData.Name = "Segoe UI"
                    .FontData.SizeInPoints = 9.0!

                End With
                With .RowPreviewAppearance
                    .TextVAlignAsString = "Middle"
                End With
            End With
        End With
    End Sub
    Public Shared Sub TablaAutoTamañoColumna(tabla As UltraGrid)
        tabla.DisplayLayout.AutoFitStyle = AutoFitStyle.ResizeAllColumns
        tabla.DisplayLayout.AutoFitStyle = AutoFitStyle.ExtendLastColumn
        tabla.DisplayLayout.PerformAutoResizeColumns(True, PerformAutoSizeType.AllRowsInBand)
    End Sub
    Public Shared Sub Totales_Formato(tabla As UltraGrid, e As InitializeLayoutEventArgs, indice_columna As Integer)
        If (tabla.Rows.Count > 0) Then
            e.Layout.Bands(0).Summaries.Clear()
            Dim gridband As UltraGridBand
            gridband = tabla.DisplayLayout.Bands(0)
            gridband.Summaries.Add(SummaryType.Count, gridband.Columns(indice_columna)).DisplayFormat = "{0:###.##}"
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Left
            e.Layout.Bands(0).SummaryFooterCaption = "N° Registros :"
            e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterSpacingAfter = 5
            e.Layout.Override.SummaryFooterSpacingBefore = 5
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        End If
    End Sub
    Public Shared Sub SumarTotales_Formato(tabla As UltraGrid, e As InitializeLayoutEventArgs, indice_columna As Integer)

        If (tabla.Rows.Count > 0) Then

            Dim gridband As UltraGridBand
            gridband = tabla.DisplayLayout.Bands(0)
            gridband.Summaries.Add(SummaryType.Sum, gridband.Columns(indice_columna)).DisplayFormat = "{0:###,###.##}"
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Right
            e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            e.Layout.Override.GroupBySummaryValueAppearance.TextVAlign = HAlign.Right


            e.Layout.Bands(0).SummaryFooterCaption = "Total :"
            e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterCaptionAppearance.TextHAlign = HAlign.Left
            e.Layout.Override.SummaryFooterAppearance.TextHAlign = HAlign.Left
            e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterSpacingAfter = 5
            e.Layout.Override.SummaryFooterSpacingBefore = 5

            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        End If
    End Sub
    Public Shared Sub SumarTotales_FormatoPivot(tabla As UltraGrid, e As InitializeLayoutEventArgs, indice_columna As Integer)

        If (tabla.Rows.Count > 0) Then

            Dim gridband As UltraGridBand
            gridband = tabla.DisplayLayout.Bands(0)
            gridband.Summaries.Add(SummaryType.Sum, gridband.Columns(indice_columna)).DisplayFormat = "{0:###,###.##}"
            ' e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Gray
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Gray
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.White
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryFooterCaptionAppearance.TextHAlign = HAlign.Left
            e.Layout.Override.SummaryFooterAppearance.TextHAlign = HAlign.Left
            e.Layout.Bands(0).SummaryFooterCaption = "Total :"
            e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterSpacingAfter = 5
            e.Layout.Override.SummaryFooterSpacingBefore = 5
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        End If
    End Sub

    Public Shared Sub Totales_FormatoPivot(tabla As UltraGrid, e As InitializeLayoutEventArgs, indice_columna As Integer)

        If (tabla.Rows.Count > 0) Then

            Dim gridband As UltraGridBand
            gridband = tabla.DisplayLayout.Bands(0)
            gridband.Summaries.Add(SummaryType.Count, gridband.Columns(indice_columna)).DisplayFormat = "{0:###,###.##}"
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.TopFixed
            e.Layout.Override.GroupBySummaryDisplayStyle = GroupBySummaryDisplayStyle.SummaryCells
            e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.GroupBySummaryValueAppearance.BackColor = Color.Khaki
            e.Layout.Override.GroupBySummaryValueAppearance.ForeColor = Color.Black
            e.Layout.Override.GroupBySummaryValueAppearance.TextHAlign = HAlign.Left
            e.Layout.Bands(0).SummaryFooterCaption = "Total :"
            e.Layout.Override.SummaryFooterCaptionAppearance.FontData.Bold = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True
            e.Layout.Override.SummaryFooterSpacingAfter = 5
            e.Layout.Override.SummaryFooterSpacingBefore = 5
            e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        End If
    End Sub


    Public Shared Sub EstiloRojo(dtgListado As UltraGrid, index As Integer, i As Integer)
        With dtgListado.Rows(index).Cells(i)
            .SelectedAppearance.BackColor = Color.DarkRed
            .SelectedAppearance.FontData.Bold = DefaultableBoolean.True
            .SelectedAppearance.ForeColor = Color.White
            .Appearance.BackColor = Color.DarkRed
            .Appearance.FontData.Bold = DefaultableBoolean.True
            .Appearance.ForeColor = Color.White
            .ActiveAppearance.BackColor = Color.DarkRed
            .ActiveAppearance.FontData.Bold = DefaultableBoolean.True
            .ActiveAppearance.ForeColor = Color.White
        End With
    End Sub
    Public Shared Sub EstiloVerde(dtgListado As UltraGrid, index As Integer, i As Integer)
        With dtgListado.Rows(index).Cells(i)
            .SelectedAppearance.BackColor = Color.Green
            .SelectedAppearance.FontData.Bold = DefaultableBoolean.True
            .SelectedAppearance.ForeColor = Color.White
            .Appearance.BackColor = Color.Green
            .Appearance.FontData.Bold = DefaultableBoolean.True
            .Appearance.ForeColor = Color.White
            .ActiveAppearance.BackColor = Color.Green
            .ActiveAppearance.FontData.Bold = DefaultableBoolean.True
            .ActiveAppearance.ForeColor = Color.White
        End With
    End Sub
    Public Shared Sub EstiloNaranja(dtgListado As UltraGrid, index As Integer, i As Integer)
        With dtgListado.Rows(index).Cells(i)
            .SelectedAppearance.BackColor = Color.Orange
            .SelectedAppearance.FontData.Bold = DefaultableBoolean.True
            .SelectedAppearance.ForeColor = Color.White
            .Appearance.BackColor = Color.Orange
            .Appearance.FontData.Bold = DefaultableBoolean.True
            .Appearance.ForeColor = Color.White
            .ActiveAppearance.BackColor = Color.Orange
            .ActiveAppearance.FontData.Bold = DefaultableBoolean.True
            .ActiveAppearance.ForeColor = Color.White
        End With
    End Sub

    Public Shared Sub EstiloNegro(dtgListado As UltraGrid, index As Integer, i As Integer)
        With dtgListado.Rows(index).Cells(i)
            .SelectedAppearance.BackColor = Color.Black
            .SelectedAppearance.FontData.Bold = DefaultableBoolean.True
            .SelectedAppearance.ForeColor = Color.White
            .Appearance.BackColor = Color.Black
            .Appearance.FontData.Bold = DefaultableBoolean.True
            .Appearance.ForeColor = Color.White
            .ActiveAppearance.BackColor = Color.Black
            .ActiveAppearance.FontData.Bold = DefaultableBoolean.True
            .ActiveAppearance.ForeColor = Color.White
        End With
    End Sub
    Public Shared Sub EstiloKhaki(dtgListado As UltraGrid, index As Integer, i As Integer)
        With dtgListado.Rows(index).Cells(i)
            .SelectedAppearance.BackColor = Color.Khaki
            .SelectedAppearance.FontData.Bold = DefaultableBoolean.True
            .SelectedAppearance.ForeColor = Color.Black
            .Appearance.BackColor = Color.Khaki
            .Appearance.FontData.Bold = DefaultableBoolean.True
            .Appearance.ForeColor = Color.Black
            .ActiveAppearance.BackColor = Color.Khaki
            .ActiveAppearance.FontData.Bold = DefaultableBoolean.True
            .ActiveAppearance.ForeColor = Color.Black
        End With
    End Sub
End Class
