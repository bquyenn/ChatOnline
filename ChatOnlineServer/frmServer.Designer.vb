<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmServer
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlTop = New Panel()
        pnlLeft = New Panel()
        pnlRight = New Panel()

        lblTitle = New Label()
        lblPortLabel = New Label()
        txtPort = New TextBox()
        btnStart = New Button()
        btnStop = New Button()
        lblOnlineLabel = New Label()
        lblOnlineCount = New Label()
        lblLogTitle = New Label()
        txtLog = New RichTextBox()

        lblSearchTitle = New Label()
        txtSearch = New TextBox()
        btnSearch = New Button()
        btnRefresh = New Button()
        btnEdit = New Button()
        btnDelete = New Button()
        dgvUsers = New DataGridView()

        pnlTop.SuspendLayout()
        pnlLeft.SuspendLayout()
        pnlRight.SuspendLayout()
        CType(dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' FORM
        Me.Text = "ChatOnline Server - Quan tri"
        Me.ClientSize = New Size(900, 600)
        Me.MinimumSize = New Size(900, 600)
        Me.BackColor = Color.FromArgb(26, 35, 50)
        Me.Font = New Font("Segoe UI", 9.5, FontStyle.Regular)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' PANEL TOP
        pnlTop.Dock = DockStyle.Top
        pnlTop.Height = 46
        pnlTop.BackColor = Color.FromArgb(20, 29, 43)

        lblTitle.Text = "  ChatOnline Server  -  Quan tri he thong"
        lblTitle.ForeColor = Color.FromArgb(160, 180, 200)
        lblTitle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblTitle.Dock = DockStyle.Fill
        lblTitle.TextAlign = ContentAlignment.MiddleLeft
        pnlTop.Controls.Add(lblTitle)

        ' PANEL LEFT (240px)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Width = 240
        pnlLeft.BackColor = Color.FromArgb(26, 35, 50)

        lblPortLabel.Text = "CONG KET NOI"
        lblPortLabel.ForeColor = Color.FromArgb(122, 144, 168)
        lblPortLabel.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblPortLabel.AutoSize = False
        lblPortLabel.Size = New Size(208, 20)
        lblPortLabel.Location = New Point(16, 20)

        txtPort.Text = "8888"
        txtPort.Location = New Point(16, 44)
        txtPort.Size = New Size(208, 28)
        txtPort.BackColor = Color.FromArgb(36, 52, 71)
        txtPort.ForeColor = Color.White
        txtPort.BorderStyle = BorderStyle.FixedSingle
        txtPort.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        txtPort.TextAlign = HorizontalAlignment.Center

        btnStart.Text = "Khoi dong Server"
        btnStart.Location = New Point(16, 86)
        btnStart.Size = New Size(208, 38)
        btnStart.BackColor = Color.FromArgb(0, 180, 140)
        btnStart.ForeColor = Color.White
        btnStart.FlatStyle = FlatStyle.Flat
        btnStart.FlatAppearance.BorderSize = 0
        btnStart.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnStart.Cursor = Cursors.Hand

        btnStop.Text = "Dung Server"
        btnStop.Location = New Point(16, 132)
        btnStop.Size = New Size(208, 38)
        btnStop.BackColor = Color.FromArgb(42, 63, 92)
        btnStop.ForeColor = Color.FromArgb(228, 30, 63)
        btnStop.FlatStyle = FlatStyle.Flat
        btnStop.FlatAppearance.BorderColor = Color.FromArgb(228, 30, 63)
        btnStop.FlatAppearance.BorderSize = 1
        btnStop.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnStop.Cursor = Cursors.Hand
        btnStop.Enabled = False

        lblOnlineLabel.Text = "DANG ONLINE"
        lblOnlineLabel.ForeColor = Color.FromArgb(122, 144, 168)
        lblOnlineLabel.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblOnlineLabel.AutoSize = False
        lblOnlineLabel.Size = New Size(208, 20)
        lblOnlineLabel.Location = New Point(16, 192)

        lblOnlineCount.Text = "0"
        lblOnlineCount.ForeColor = Color.FromArgb(0, 212, 170)
        lblOnlineCount.Font = New Font("Segoe UI", 32, FontStyle.Bold)
        lblOnlineCount.AutoSize = False
        lblOnlineCount.Size = New Size(208, 52)
        lblOnlineCount.Location = New Point(16, 216)
        lblOnlineCount.TextAlign = ContentAlignment.MiddleCenter
        lblOnlineCount.BackColor = Color.FromArgb(36, 52, 71)

        lblLogTitle.Text = "NHAT KY HOAT DONG"
        lblLogTitle.ForeColor = Color.FromArgb(122, 144, 168)
        lblLogTitle.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        lblLogTitle.AutoSize = False
        lblLogTitle.Size = New Size(208, 20)
        lblLogTitle.Location = New Point(16, 286)

        txtLog.Location = New Point(16, 310)
        txtLog.Size = New Size(208, 230)
        txtLog.BackColor = Color.FromArgb(13, 21, 32)
        txtLog.ForeColor = Color.FromArgb(0, 212, 170)
        txtLog.ReadOnly = True
        txtLog.BorderStyle = BorderStyle.None
        txtLog.Font = New Font("Consolas", 9)
        txtLog.ScrollBars = RichTextBoxScrollBars.Vertical

        pnlLeft.Controls.Add(lblPortLabel)
        pnlLeft.Controls.Add(txtPort)
        pnlLeft.Controls.Add(btnStart)
        pnlLeft.Controls.Add(btnStop)
        pnlLeft.Controls.Add(lblOnlineLabel)
        pnlLeft.Controls.Add(lblOnlineCount)
        pnlLeft.Controls.Add(lblLogTitle)
        pnlLeft.Controls.Add(txtLog)

        ' PANEL RIGHT
        pnlRight.Dock = DockStyle.Fill
        pnlRight.BackColor = Color.FromArgb(26, 35, 50)

        lblSearchTitle.Text = "Quan ly nguoi dung"
        lblSearchTitle.ForeColor = Color.White
        lblSearchTitle.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblSearchTitle.AutoSize = False
        lblSearchTitle.Size = New Size(620, 30)
        lblSearchTitle.Location = New Point(16, 16)

        txtSearch.Location = New Point(16, 56)
        txtSearch.Size = New Size(260, 28)
        txtSearch.BackColor = Color.FromArgb(36, 52, 71)
        txtSearch.ForeColor = Color.White
        txtSearch.BorderStyle = BorderStyle.FixedSingle
        txtSearch.Font = New Font("Segoe UI", 10)

        btnSearch.Text = "Tim kiem"
        btnSearch.Location = New Point(286, 56)
        btnSearch.Size = New Size(90, 28)
        btnSearch.BackColor = Color.FromArgb(0, 132, 255)
        btnSearch.ForeColor = Color.White
        btnSearch.FlatStyle = FlatStyle.Flat
        btnSearch.FlatAppearance.BorderSize = 0
        btnSearch.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnSearch.Cursor = Cursors.Hand

        btnRefresh.Text = "Lam moi"
        btnRefresh.Location = New Point(386, 56)
        btnRefresh.Size = New Size(90, 28)
        btnRefresh.BackColor = Color.FromArgb(36, 52, 71)
        btnRefresh.ForeColor = Color.FromArgb(0, 212, 170)
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(0, 212, 170)
        btnRefresh.FlatAppearance.BorderSize = 1
        btnRefresh.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnRefresh.Cursor = Cursors.Hand

        btnEdit.Text = "Sua"
        btnEdit.Location = New Point(486, 56)
        btnEdit.Size = New Size(80, 28)
        btnEdit.BackColor = Color.FromArgb(36, 52, 71)
        btnEdit.ForeColor = Color.FromArgb(160, 180, 200)
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.FlatAppearance.BorderColor = Color.FromArgb(58, 80, 112)
        btnEdit.FlatAppearance.BorderSize = 1
        btnEdit.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnEdit.Cursor = Cursors.Hand

        btnDelete.Text = "Xoa"
        btnDelete.Location = New Point(576, 56)
        btnDelete.Size = New Size(80, 28)
        btnDelete.BackColor = Color.FromArgb(36, 52, 71)
        btnDelete.ForeColor = Color.FromArgb(228, 30, 63)
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.FlatAppearance.BorderColor = Color.FromArgb(228, 30, 63)
        btnDelete.FlatAppearance.BorderSize = 1
        btnDelete.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnDelete.Cursor = Cursors.Hand

        ' DataGridView
        dgvUsers.Location = New Point(16, 96)
        dgvUsers.Size = New Size(640, 450)
        dgvUsers.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        dgvUsers.ReadOnly = True
        dgvUsers.AllowUserToAddRows = False
        dgvUsers.AllowUserToDeleteRows = False
        dgvUsers.MultiSelect = False
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUsers.RowHeadersVisible = False
        dgvUsers.BorderStyle = BorderStyle.None
        dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvUsers.BackgroundColor = Color.FromArgb(36, 52, 71)
        dgvUsers.GridColor = Color.FromArgb(30, 47, 68)
        dgvUsers.DefaultCellStyle.BackColor = Color.FromArgb(26, 35, 50)
        dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(160, 180, 200)
        dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 100, 200)
        dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White
        dgvUsers.DefaultCellStyle.Font = New Font("Segoe UI", 10)
        dgvUsers.DefaultCellStyle.Padding = New Padding(4, 6, 4, 6)
        dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(36, 52, 71)
        dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(122, 144, 168)
        dgvUsers.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(36, 52, 71)
        dgvUsers.ColumnHeadersHeight = 36
        dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvUsers.RowTemplate.Height = 38
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvUsers.EnableHeadersVisualStyles = False

        pnlRight.Controls.Add(lblSearchTitle)
        pnlRight.Controls.Add(txtSearch)
        pnlRight.Controls.Add(btnSearch)
        pnlRight.Controls.Add(btnRefresh)
        pnlRight.Controls.Add(btnEdit)
        pnlRight.Controls.Add(btnDelete)
        pnlRight.Controls.Add(dgvUsers)

        ' Them vao Form (thu tu quan trong)
        Me.Controls.Add(pnlRight)
        Me.Controls.Add(pnlLeft)
        Me.Controls.Add(pnlTop)

        pnlTop.ResumeLayout(False)
        pnlLeft.ResumeLayout(False)
        pnlRight.ResumeLayout(False)
        CType(dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTop As Panel
    Friend WithEvents pnlLeft As Panel
    Friend WithEvents pnlRight As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblPortLabel As Label
    Friend WithEvents txtPort As TextBox
    Friend WithEvents btnStart As Button
    Friend WithEvents btnStop As Button
    Friend WithEvents lblOnlineLabel As Label
    Friend WithEvents lblOnlineCount As Label
    Friend WithEvents lblLogTitle As Label
    Friend WithEvents txtLog As RichTextBox
    Friend WithEvents lblSearchTitle As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnRefresh As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents dgvUsers As DataGridView

End Class