Imports System.IO
Imports System.Text.RegularExpressions

Public Class ConversionQueue

    Private ReadOnly _checklistPath As String
    Private ReadOnly _sourceRoot As String
    Private ReadOnly _destinationRoot As String

    Private _lines As String()

    Public ReadOnly Property Items As New List(Of ConversionItem)

    Public Sub New(checklistPath As String,
                   sourceRoot As String,
                   destinationRoot As String)

        _checklistPath = checklistPath
        _sourceRoot = sourceRoot
        _destinationRoot = destinationRoot

    End Sub

    Public Sub Load()

        Items.Clear()

        _lines = File.ReadAllLines(_checklistPath)

        Dim pattern As New Regex(
            "^\s*-\s*\[(?<checked>[ xX])\]\s*`(?<path>[^`]+\.java)`\s*$")

        For i As Integer = 0 To _lines.Length - 1

            Dim match = pattern.Match(_lines(i))

            If Not match.Success Then Continue For

            Dim sourcePath = match.Groups("path").Value

            Dim relativePath = Path.GetRelativePath(
                _sourceRoot, sourcePath)

            If relativePath = ".." OrElse
                relativePath.StartsWith("..\") OrElse
                Path.IsPathRooted(relativePath) Then

                Throw New InvalidDataException(
                    $"Source file outside source root: {sourcePath}")

            End If

            Dim destinationPath = Path.Combine(
                _destinationRoot,
                Path.ChangeExtension(relativePath, ".cs"))

            Dim completed =
                match.Groups("checked").Value.ToLowerInvariant() = "x"

            Dim item As New ConversionItem With {
                .SourcePath = sourcePath,
                .DestinationPath = destinationPath,
                .Completed = completed,
                .LineIndex = i,
                .Status = If(completed, "Completed", "Pending")
            }

            ' Never trust a checked entry if the output is missing.
            If item.Completed AndAlso
                Not File.Exists(item.DestinationPath) Then

                item.Completed = False
                item.Status = "Pending"

                _lines(i) = Regex.Replace(
                    _lines(i), "\[[xX]\]", "[ ]", RegexOptions.None)

            End If

            Items.Add(item)

        Next

    End Sub

    Public Sub MarkCompleted(item As ConversionItem)

        If Not File.Exists(item.DestinationPath) Then
            Throw New FileNotFoundException(
                "Converted file does not exist.",
                item.DestinationPath)
        End If

        _lines(item.LineIndex) = Regex.Replace(
            _lines(item.LineIndex), "\[ \]", "[x]")

        Save()

        item.Completed = True
        item.Status = "Completed"

    End Sub

    Public Sub Save()

        Dim tempPath = _checklistPath & ".tmp"

        File.WriteAllLines(tempPath, _lines)
        File.Move(tempPath, _checklistPath, True)

    End Sub

    Public ReadOnly Property TotalCount As Integer
        Get
            Return Items.Count
        End Get
    End Property

    Public ReadOnly Property CompletedCount As Integer
        Get
            Return Items.LongCount(Function(c) c.Completed)
        End Get
    End Property

    Public ReadOnly Property PendingCount As Integer
        Get
            Return TotalCount - CompletedCount
        End Get
    End Property

    Public Function GetNext() As ConversionItem

        Return Items.FirstOrDefault(
            Function(c) Not c.Completed)

    End Function

End Class