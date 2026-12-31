Imports System.IO
Imports System.Threading

Public Class ConversionEngine

    Private ReadOnly _ollama As OllamaClient
    Private ReadOnly _queue As ConversionQueue

    Public Event ItemUpdated(item As ConversionItem)
    Public Event LogMessage(message As String)
    Public Event OutputReceived(chunk As String)

    Public Sub New(ollama As OllamaClient,
                   queue As ConversionQueue)

        _ollama = ollama
        _queue = queue

    End Sub

    Public Async Function RunAsync(
        model As String,
        ct As CancellationToken
    ) As Task

        While Not ct.IsCancellationRequested

            Dim item = _queue.GetNext()

            If item Is Nothing Then
                RaiseEvent LogMessage("All files converted.")
                Exit While
            End If

            If Not Await ConvertItemAsync(item, model, ct) Then
                Exit While
            End If

        End While

    End Function

    Private Async Function ConvertItemAsync(
        item As ConversionItem,
        model As String,
        ct As CancellationToken
    ) As Task(Of Boolean)

        Dim sw = Stopwatch.StartNew()

        item.Status = "Converting"
        item.Attempts += 1
        item.ErrorMessage = Nothing
        item.Duration = TimeSpan.Zero

        RaiseEvent ItemUpdated(item)
        RaiseEvent LogMessage($"Converting {item.FileName}")

        Try

            Dim javaSource = Await File.ReadAllTextAsync(
                item.SourcePath, ct)

            Dim csharpSource = Await _ollama.ConvertAsync(
                model,
                javaSource,
                Sub(chunk) RaiseEvent OutputReceived(chunk),
                ct)

            ct.ThrowIfCancellationRequested()

            csharpSource =
                ConversionValidator.CleanOutput(csharpSource)

            Dim errors As List(Of String) = Nothing

            If Not ConversionValidator.Validate(
                csharpSource, errors) Then

                ' Preserve failed output for inspection.
                Dim failedPath = item.DestinationPath & ".failed"

                Directory.CreateDirectory(
                    Path.GetDirectoryName(failedPath))

                Await File.WriteAllTextAsync(
                    failedPath, csharpSource, ct)

                Throw New InvalidDataException(
                    String.Join(Environment.NewLine, errors))

            End If

            Directory.CreateDirectory(
                Path.GetDirectoryName(item.DestinationPath))

            ' Write to a temporary file first.
            Dim tempPath = item.DestinationPath & ".tmp"

            Await File.WriteAllTextAsync(
                tempPath, csharpSource, ct)

            ct.ThrowIfCancellationRequested()

            File.Move(tempPath, item.DestinationPath, True)

            ' Only mark completed after the output is saved.
            _queue.MarkCompleted(item)

            RaiseEvent LogMessage(
                $"Saved {Path.GetFileName(item.DestinationPath)}")

            Return True

        Catch ex As OperationCanceledException When ct.IsCancellationRequested

            item.Status = "Pending"

            RaiseEvent LogMessage(
                $"Conversion cancelled: {item.FileName}")

            Return False

        Catch ex As Exception

            item.Status = "Failed"
            item.ErrorMessage = ex.Message

            RaiseEvent LogMessage($"ERROR: {ex.Message}")

            Return False

        Finally

            sw.Stop()
            item.Duration = sw.Elapsed

            RaiseEvent ItemUpdated(item)

        End Try

    End Function

End Class