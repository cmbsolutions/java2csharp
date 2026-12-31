Imports System.IO
Imports System.Net.Http
Imports System.Net.Http.Json
Imports System.Text
Imports System.Text.Json
Imports System.Threading

Public Class OllamaClient
    Implements IDisposable

    Private ReadOnly _client As HttpClient

    Public Sub New(endpoint As String)
        _client = New HttpClient With {
            .BaseAddress = New Uri(endpoint.TrimEnd("/"c) & "/"),
            .Timeout = Timeout.InfiniteTimeSpan
        }
    End Sub

    Public Async Function GetModelsAsync(
        Optional ct As CancellationToken = Nothing
    ) As Task(Of List(Of String))

        Using response = Await _client.GetAsync("api/tags", ct)

            response.EnsureSuccessStatusCode()

            Dim json = Await response.Content.ReadAsStringAsync(ct)

            Using doc = JsonDocument.Parse(json)

                Return doc.RootElement.
                    GetProperty("models").
                    EnumerateArray().
                    Select(Function(m) m.GetProperty("name").GetString()).
                    OrderBy(Function(m) m).
                    ToList()

            End Using

        End Using

    End Function

    Public Sub Dispose() Implements IDisposable.Dispose
        _client.Dispose()
    End Sub

    Public Async Function ConvertAsync(
    model As String,
    javaSource As String,
    Optional onChunk As Action(Of String) = Nothing,
    Optional ct As CancellationToken = Nothing
) As Task(Of String)

        Dim payload = New With {
            .model = model,
            .stream = True,
            .messages = {
                New With {
                    .role = "system",
                    .content = ConversionPrompt.SystemPrompt
                },
                New With {
                    .role = "user",
                    .content = javaSource
                }
            },
            .options = New With {
                .temperature = 0.1,
                .num_ctx = 65536,
                .num_predict = 12288
            },
            .keep_alive = "10m"
        }

        Using request As New HttpRequestMessage(
            HttpMethod.Post, "api/chat")

            request.Content = JsonContent.Create(payload)

            Using response = Await _client.SendAsync(
                request,
                HttpCompletionOption.ResponseHeadersRead,
                ct).ConfigureAwait(False)

                response.EnsureSuccessStatusCode()

                Using responseStream =
                    Await response.Content.ReadAsStreamAsync(ct).
                        ConfigureAwait(False)

                    Using reader As New StreamReader(responseStream)

                        Dim result As New StringBuilder
                        Dim completed As Boolean = False

                        While True

                            ct.ThrowIfCancellationRequested()

                            Dim line = Await reader.ReadLineAsync(ct).ConfigureAwait(False)

                            If line Is Nothing Then
                                Exit While
                            End If

                            If String.IsNullOrWhiteSpace(line) Then
                                Continue While
                            End If

                            Using doc = JsonDocument.Parse(line)

                                Dim root = doc.RootElement

                                Dim errorElement As JsonElement

                                If root.TryGetProperty(
                                    "error", errorElement) Then

                                    Throw New InvalidOperationException(
                                        errorElement.GetString())

                                End If

                                Dim message As JsonElement
                                Dim content As JsonElement

                                If root.TryGetProperty(
                                    "message", message) AndAlso
                                    message.TryGetProperty(
                                    "content", content) Then

                                    Dim chunk = content.GetString()

                                    If Not String.IsNullOrEmpty(chunk) Then

                                        result.Append(chunk)
                                        onChunk?.Invoke(chunk)

                                    End If

                                End If

                                Dim done As JsonElement

                                If root.TryGetProperty("done", done) AndAlso
                                    done.GetBoolean() Then

                                    Dim reason As JsonElement

                                    If root.TryGetProperty(
                                        "done_reason", reason) AndAlso
                                        reason.GetString() = "length" Then

                                        Throw New InvalidOperationException(
                                            "Conversion truncated: token limit reached.")

                                    End If

                                    completed = True
                                    Exit While

                                End If

                            End Using

                        End While

                        If Not completed Then
                            Throw New IOException(
                                "Ollama response ended prematurely.")
                        End If

                        If result.Length = 0 Then
                            Throw New InvalidOperationException(
                                "Ollama returned an empty conversion.")
                        End If

                        Return result.ToString()

                    End Using

                End Using

            End Using

        End Using

    End Function

End Class