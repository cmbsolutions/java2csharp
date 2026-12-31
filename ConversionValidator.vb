Imports Microsoft.CodeAnalysis
Imports Microsoft.CodeAnalysis.CSharp

Public Class ConversionValidator

    Public Shared Function Validate(
        source As String,
        ByRef errors As List(Of String)
    ) As Boolean

        errors = New List(Of String)

        If String.IsNullOrWhiteSpace(source) Then

            errors.Add("Generated source is empty.")
            Return False

        End If

        Dim tree = CSharpSyntaxTree.ParseText(
            source,
            New CSharpParseOptions(LanguageVersion.Latest))

        For Each diagnostic In tree.GetDiagnostics()

            If diagnostic.Severity = DiagnosticSeverity.Error Then

                Dim position =
                    diagnostic.Location.GetLineSpan().
                        StartLinePosition

                errors.Add(
                    $"Line {position.Line + 1}, " &
                    $"Column {position.Character + 1}: " &
                    diagnostic.GetMessage())

            End If

        Next

        Dim root = tree.GetCompilationUnitRoot()

        If root.Members.Count = 0 Then
            errors.Add("No source members found.")
        End If

        Return errors.Count = 0

    End Function

    Public Shared Function CleanOutput(source As String) As String

        source = source.Trim()

        If source.StartsWith("```") Then

            Dim firstLineEnd = source.IndexOf(ChrW(10))

            If firstLineEnd >= 0 Then
                source = source.Substring(firstLineEnd + 1)
            End If

            If source.EndsWith("```") Then
                source = source.Substring(0, source.Length - 3)
            End If

        End If

        Return source.Trim()

    End Function
End Class