Imports System.Threading

Public Class Form1
    Private _ollama As OllamaClient
    Private _queue As ConversionQueue
    Private _engine As ConversionEngine
    Private _cts As CancellationTokenSource
    Private _running As Boolean

    Private Const SourceRoot As String = "D:\localrepos\java\alpheusafpparser\src\main\java\com\mgz"

    Private Const DestinationRoot As String = "D:\localrepos\java\alpheusafpparser\csharp\AfpParser"

    Private Const ChecklistPath As String = "D:\localrepos\java\alpheusafpparser\structure\conversion_checklist_v2.md"

    Private Async Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Await LoadModelsAsync()

        lstStatus.ShowItemToolTips = True

        LoadConversionQueue()

        btnStart.Enabled =
            _queue IsNot Nothing AndAlso
            _queue.PendingCount > 0 AndAlso
            cboModel.SelectedIndex >= 0
    End Sub

    Private Async Function LoadModelsAsync() As Task

        cboModel.Items.Clear()
        btnStart.Enabled = False

        Try
            _ollama?.Dispose()
            _ollama = New OllamaClient(txtEndpoint.Text)

            Log($"Connecting to {txtEndpoint.Text}")

            Dim models = Await _ollama.GetModelsAsync()

            cboModel.Items.AddRange(models.ToArray())

            If cboModel.Items.Count > 0 Then
                cboModel.SelectedIndex = 0
                btnStart.Enabled = True
            End If

            Log($"Retrieved {models.Count} models.")

        Catch ex As Exception
            Log($"ERROR: {ex.Message}", Color.Red)
        End Try

    End Function

    Private Sub Log(message As String,
                    Optional textColor As Color = Nothing)

        If InvokeRequired Then
            Invoke(Sub() Log(message, textColor))
            Return
        End If

        rtbLog.SelectionStart = rtbLog.TextLength
        rtbLog.SelectionLength = 0

        rtbLog.SelectionColor =
            If(textColor.IsEmpty, rtbLog.ForeColor, textColor)

        rtbLog.AppendText(
            $"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}")

        rtbLog.SelectionColor = rtbLog.ForeColor
        rtbLog.ScrollToCaret()

    End Sub

    Private Async Sub txtEndpoint_KeyDown(
        sender As Object,
        e As KeyEventArgs
    ) Handles txtEndpoint.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            Await LoadModelsAsync()
        End If

    End Sub

    Private Sub Form1_FormClosing(
    sender As Object,
    e As FormClosingEventArgs
) Handles MyBase.FormClosing

        If _running Then

            e.Cancel = True
            _cts?.Cancel()

            Log("Stopping conversion. Close again when stopped.")

        End If

    End Sub

    Private Sub Form1_FormClosed(
        sender As Object,
        e As FormClosedEventArgs
    ) Handles MyBase.FormClosed

        _ollama?.Dispose()

    End Sub

    Private Sub LoadConversionQueue()

        Try

            _queue = New ConversionQueue(
                ChecklistPath,
                SourceRoot,
                DestinationRoot)

            _queue.Load()

            lstStatus.BeginUpdate()

            Try

                lstStatus.Items.Clear()

                For Each item In _queue.Items

                    Dim row As New ListViewItem(item.FileName)

                    row.SubItems.Add(item.Status)
                    row.SubItems.Add("-")

                    row.Tag = item
                    row.ToolTipText = item.SourcePath

                    If item.Completed Then
                        row.ForeColor = Color.ForestGreen
                    End If

                    lstStatus.Items.Add(row)

                Next

            Finally

                lstStatus.EndUpdate()

            End Try

            UpdateProgress()

            Log($"Loaded {_queue.TotalCount} source files.")
            Log($"Completed: {_queue.CompletedCount}")
            Log($"Pending: {_queue.PendingCount}")

        Catch ex As Exception

            _queue = Nothing
            btnStart.Enabled = False

            Log($"Failed to load checklist: {ex.Message}", Color.Red)

        End Try

    End Sub

    Private Sub UpdateProgress()

        If _queue Is Nothing Then Return

        pbProgress.Maximum = _queue.TotalCount
        pbProgress.Value = _queue.CompletedCount

        lblProgress.Text =
            $"{_queue.CompletedCount} / {_queue.TotalCount}"

    End Sub

    Private Sub UpdateItemStatus(item As ConversionItem)

        For Each row As ListViewItem In lstStatus.Items

            If row.Tag IsNot item Then Continue For

            row.SubItems(1).Text = item.Status

            row.SubItems(2).Text =
                If(item.Duration = TimeSpan.Zero,
                   "-",
                   $"{item.Duration.TotalSeconds:F1}s")

            Select Case item.Status

                Case "Completed"
                    row.ForeColor = Color.ForestGreen

                Case "Converting"
                    row.ForeColor = Color.RoyalBlue

                Case "Failed"
                    row.ForeColor = Color.Red

                Case Else
                    row.ForeColor = lstStatus.ForeColor

            End Select

            row.EnsureVisible()

            Exit For

        Next

        UpdateProgress()

    End Sub

    Private Async Sub btnStart_Click(
    sender As Object,
    e As EventArgs
) Handles btnStart.Click

        Await StartConversionAsync()

    End Sub

    Private Async Function StartConversionAsync() As Task

        If _running Then Return
        If _queue Is Nothing Then Return
        If _ollama Is Nothing Then Return
        If cboModel.SelectedIndex < 0 Then Return
        If _queue.PendingCount = 0 Then Return

        _running = True
        _cts = New CancellationTokenSource()

        SetRunningState(True)

        Try

            _engine = New ConversionEngine(_ollama, _queue)

            AddHandler _engine.ItemUpdated,
                AddressOf UpdateItemStatus

            AddHandler _engine.LogMessage,
                AddressOf EngineLog

            Log($"Using model: {cboModel.Text}")
            Log("Conversion started.")

            Await _engine.RunAsync(
                cboModel.Text, _cts.Token)

        Catch ex As Exception

            Log($"ERROR: {ex.Message}", Color.Red)

        Finally

            _running = False

            _cts.Dispose()
            _cts = Nothing

            SetRunningState(False)

            Log("Conversion stopped.")

        End Try

    End Function

    Private Sub EngineLog(message As String)

        Log(message,
            If(message.StartsWith("ERROR:"),
               Color.Red,
               Color.Empty))

    End Sub

    Private Sub btnStop_Click(
    sender As Object,
    e As EventArgs
) Handles btnStop.Click

        btnStop.Enabled = False

        Log("Cancellation requested.")

        _cts?.Cancel()

    End Sub

    Private Async Sub btnRetry_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRetry.Click

        Await StartConversionAsync()

    End Sub

    Private Sub SetRunningState(running As Boolean)

        Dim hasPending =
            _queue IsNot Nothing AndAlso
            _queue.PendingCount > 0

        btnStart.Enabled =
            Not running AndAlso
            hasPending AndAlso
            cboModel.SelectedIndex >= 0

        btnStop.Enabled = running

        btnRetry.Enabled =
            Not running AndAlso
            hasPending AndAlso
            cboModel.SelectedIndex >= 0 AndAlso
            _queue.GetNext()?.Status = "Failed"

        cboModel.Enabled = Not running
        txtEndpoint.Enabled = Not running

    End Sub
End Class
