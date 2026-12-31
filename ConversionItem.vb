Public Class ConversionItem

    Public Property SourcePath As String
    Public Property DestinationPath As String
    Public Property Completed As Boolean
    Public Property LineIndex As Integer

    Public Property Status As String = "Pending"
    Public Property Duration As TimeSpan
    Public Property Attempts As Integer
    Public Property ErrorMessage As String

    Public ReadOnly Property FileName As String
        Get
            Return IO.Path.GetFileName(SourcePath)
        End Get
    End Property

End Class