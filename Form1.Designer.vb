<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        TableLayoutPanel1 = New TableLayoutPanel()
        Label2 = New Label()
        cboModel = New ComboBox()
        Label1 = New Label()
        txtEndpoint = New TextBox()
        btnRetry = New Button()
        Label3 = New Label()
        lblProgress = New Label()
        pbProgress = New ProgressBar()
        lstStatus = New ListView()
        ch1 = New ColumnHeader()
        ch2 = New ColumnHeader()
        ch3 = New ColumnHeader()
        rtbLog = New RichTextBox()
        btnStart = New Button()
        btnStop = New Button()
        TableLayoutPanel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 3
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333359F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333359F))
        TableLayoutPanel1.Controls.Add(Label2, 0, 2)
        TableLayoutPanel1.Controls.Add(cboModel, 0, 3)
        TableLayoutPanel1.Controls.Add(Label1, 0, 0)
        TableLayoutPanel1.Controls.Add(txtEndpoint, 0, 1)
        TableLayoutPanel1.Controls.Add(btnRetry, 2, 8)
        TableLayoutPanel1.Controls.Add(Label3, 0, 4)
        TableLayoutPanel1.Controls.Add(lblProgress, 2, 4)
        TableLayoutPanel1.Controls.Add(pbProgress, 0, 5)
        TableLayoutPanel1.Controls.Add(lstStatus, 0, 6)
        TableLayoutPanel1.Controls.Add(rtbLog, 0, 7)
        TableLayoutPanel1.Controls.Add(btnStart, 0, 8)
        TableLayoutPanel1.Controls.Add(btnStop, 1, 8)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(0, 0)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 9
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 24F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 28F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 24F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 28F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 24F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 24F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 150F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 150F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 60F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Absolute, 20F))
        TableLayoutPanel1.Size = New Size(794, 521)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        TableLayoutPanel1.SetColumnSpan(Label2, 3)
        Label2.Dock = DockStyle.Fill
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(3, 52)
        Label2.Name = "Label2"
        Label2.Size = New Size(788, 24)
        Label2.TabIndex = 2
        Label2.Text = "Model"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cboModel
        ' 
        TableLayoutPanel1.SetColumnSpan(cboModel, 3)
        cboModel.Dock = DockStyle.Fill
        cboModel.FormattingEnabled = True
        cboModel.Location = New Point(3, 79)
        cboModel.Name = "cboModel"
        cboModel.Size = New Size(788, 23)
        cboModel.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        TableLayoutPanel1.SetColumnSpan(Label1, 3)
        Label1.Dock = DockStyle.Fill
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(3, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(788, 24)
        Label1.TabIndex = 1
        Label1.Text = "Ollama endpoint"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtEndpoint
        ' 
        TableLayoutPanel1.SetColumnSpan(txtEndpoint, 3)
        txtEndpoint.Dock = DockStyle.Fill
        txtEndpoint.Location = New Point(3, 27)
        txtEndpoint.Name = "txtEndpoint"
        txtEndpoint.Size = New Size(788, 23)
        txtEndpoint.TabIndex = 0
        txtEndpoint.Text = "http://localhost:11434"
        ' 
        ' btnRetry
        ' 
        btnRetry.Dock = DockStyle.Fill
        btnRetry.Enabled = False
        btnRetry.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnRetry.Location = New Point(548, 462)
        btnRetry.Margin = New Padding(20, 10, 20, 10)
        btnRetry.Name = "btnRetry"
        btnRetry.Size = New Size(226, 49)
        btnRetry.TabIndex = 10
        btnRetry.Text = "Retry"
        btnRetry.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        TableLayoutPanel1.SetColumnSpan(Label3, 2)
        Label3.Dock = DockStyle.Fill
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(3, 104)
        Label3.Name = "Label3"
        Label3.Size = New Size(522, 24)
        Label3.TabIndex = 4
        Label3.Text = "Conversion progress"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblProgress
        ' 
        lblProgress.AutoSize = True
        lblProgress.Dock = DockStyle.Fill
        lblProgress.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblProgress.Location = New Point(531, 104)
        lblProgress.Name = "lblProgress"
        lblProgress.Size = New Size(260, 24)
        lblProgress.TabIndex = 11
        lblProgress.Text = "0 / 218"
        lblProgress.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' pbProgress
        ' 
        TableLayoutPanel1.SetColumnSpan(pbProgress, 3)
        pbProgress.Dock = DockStyle.Fill
        pbProgress.Location = New Point(3, 131)
        pbProgress.Maximum = 218
        pbProgress.Name = "pbProgress"
        pbProgress.Size = New Size(788, 18)
        pbProgress.Step = 1
        pbProgress.Style = ProgressBarStyle.Continuous
        pbProgress.TabIndex = 5
        ' 
        ' lstStatus
        ' 
        lstStatus.Columns.AddRange(New ColumnHeader() {ch1, ch2, ch3})
        TableLayoutPanel1.SetColumnSpan(lstStatus, 3)
        lstStatus.Dock = DockStyle.Fill
        lstStatus.GridLines = True
        lstStatus.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lstStatus.Location = New Point(3, 155)
        lstStatus.Name = "lstStatus"
        lstStatus.Size = New Size(788, 144)
        lstStatus.TabIndex = 6
        lstStatus.UseCompatibleStateImageBehavior = False
        lstStatus.View = View.Details
        ' 
        ' ch1
        ' 
        ch1.Text = "File"
        ch1.Width = 400
        ' 
        ' ch2
        ' 
        ch2.Text = "Status"
        ch2.Width = 200
        ' 
        ' ch3
        ' 
        ch3.Text = "Time"
        ch3.TextAlign = HorizontalAlignment.Right
        ch3.Width = 160
        ' 
        ' rtbLog
        ' 
        rtbLog.BorderStyle = BorderStyle.FixedSingle
        TableLayoutPanel1.SetColumnSpan(rtbLog, 3)
        rtbLog.Dock = DockStyle.Fill
        rtbLog.Location = New Point(3, 305)
        rtbLog.Name = "rtbLog"
        rtbLog.ReadOnly = True
        rtbLog.Size = New Size(788, 144)
        rtbLog.TabIndex = 7
        rtbLog.Text = ""
        ' 
        ' btnStart
        ' 
        btnStart.Dock = DockStyle.Fill
        btnStart.Enabled = False
        btnStart.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStart.Location = New Point(20, 462)
        btnStart.Margin = New Padding(20, 10, 20, 10)
        btnStart.Name = "btnStart"
        btnStart.Size = New Size(224, 49)
        btnStart.TabIndex = 8
        btnStart.Text = "Start"
        btnStart.UseVisualStyleBackColor = True
        ' 
        ' btnStop
        ' 
        btnStop.Dock = DockStyle.Fill
        btnStop.Enabled = False
        btnStop.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStop.Location = New Point(284, 462)
        btnStop.Margin = New Padding(20, 10, 20, 10)
        btnStop.Name = "btnStop"
        btnStop.Size = New Size(224, 49)
        btnStop.TabIndex = 9
        btnStop.Text = "Stop"
        btnStop.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(794, 521)
        Controls.Add(TableLayoutPanel1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        MaximumSize = New Size(810, 560)
        MinimumSize = New Size(810, 560)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Java to C# Converter"
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label2 As Label
    Friend WithEvents cboModel As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents pbProgress As ProgressBar
    Friend WithEvents lstStatus As ListView
    Friend WithEvents rtbLog As RichTextBox
    Friend WithEvents btnStart As Button
    Friend WithEvents btnStop As Button
    Friend WithEvents btnRetry As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtEndpoint As TextBox
    Friend WithEvents lblProgress As Label
    Friend WithEvents ch1 As ColumnHeader
    Friend WithEvents ch2 As ColumnHeader
    Friend WithEvents ch3 As ColumnHeader

End Class
