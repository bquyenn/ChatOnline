<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmClient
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
        pnlLogin = New Panel()
        pnlRegister = New Panel()
        pnlMain = New Panel()

        picLoginLogo = New PictureBox()
        lblLoginTitle = New Label()
        lblLoginSub = New Label()
        lblLoginServer = New Label()
        lblLoginPort = New Label()
        txtServer = New TextBox()
        txtLoginPort = New TextBox()
        lblLoginUser = New Label()
        txtUsername = New TextBox()
        lblLoginPass = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lblLoginDivider = New Label()
        lnkRegister = New LinkLabel()

        lblRegTitle = New Label()
        lblRegSub = New Label()
        lblRegFullname = New Label()
        txtRegFullname = New TextBox()
        lblRegUser = New Label()
        txtRegUser = New TextBox()
        lblRegPass = New Label()
        txtRegPass = New TextBox()
        lblRegConfirm = New Label()
        txtRegConfirm = New TextBox()
        lblRegEmail = New Label()
        txtRegEmail = New TextBox()
        lblRegPhone = New Label()
        txtRegPhone = New TextBox()
        btnRegister = New Button()
        lnkBackLogin = New LinkLabel()

        pnlSidebar = New Panel()
        pnlSidebarHeader = New Panel()
        picMyAvatar = New PictureBox()
        lblMyName = New Label()
        lblMyStatus = New Label()
        btnLogout = New Button()
        pnlSearchBox = New Panel()
        lblSearchIcon = New Label()
        txtSearchUser = New TextBox()
        pnlUserList = New Panel()
        lstUsers = New ListBox()

        pnlChatArea = New Panel()
        pnlChatHeader = New Panel()
        picPartnerAvatar = New PictureBox()
        lblChatPartnerName = New Label()
        lblChatPartnerStatus = New Label()
        pnlMessages = New Panel()
        pnlInputArea = New Panel()
        txtMessage = New TextBox()
        btnSend = New Button()

        CType(picLoginLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(picMyAvatar, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(picPartnerAvatar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        ' ══ FORM ══
        Me.Text = "Chat Online"
        Me.ClientSize = New Size(900, 620)
        Me.MinimumSize = New Size(900, 620)
        Me.BackColor = Color.White
        Me.Font = New Font("Segoe UI", 9.5, FontStyle.Regular)
        Me.StartPosition = FormStartPosition.CenterScreen

        ' ══════════════════════════════
        '  PANEL LOGIN
        ' ══════════════════════════════
        pnlLogin.Dock = DockStyle.Fill
        pnlLogin.BackColor = Color.FromArgb(245, 246, 250)
        pnlLogin.Visible = True

        Dim pnlLoginCard As New Panel()
        pnlLoginCard.Size = New Size(400, 570)
        pnlLoginCard.BackColor = Color.White
        pnlLoginCard.Location = New Point(250, 20)

        picLoginLogo.Size = New Size(72, 72)
        picLoginLogo.Location = New Point(164, 26)
        picLoginLogo.BackColor = Color.FromArgb(0, 132, 255)
        picLoginLogo.SizeMode = PictureBoxSizeMode.CenterImage

        lblLoginTitle.Text = "Chat Online"
        lblLoginTitle.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        lblLoginTitle.ForeColor = Color.FromArgb(5, 5, 5)
        lblLoginTitle.AutoSize = False
        lblLoginTitle.Size = New Size(400, 40)
        lblLoginTitle.Location = New Point(0, 112)
        lblLoginTitle.TextAlign = ContentAlignment.MiddleCenter

        lblLoginSub.Text = "Dang nhap de tro chuyen"
        lblLoginSub.Font = New Font("Segoe UI", 10)
        lblLoginSub.ForeColor = Color.FromArgb(101, 103, 107)
        lblLoginSub.AutoSize = False
        lblLoginSub.Size = New Size(400, 22)
        lblLoginSub.Location = New Point(0, 156)
        lblLoginSub.TextAlign = ContentAlignment.MiddleCenter

        lblLoginServer.Text = "Dia chi Server"
        lblLoginServer.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblLoginServer.ForeColor = Color.FromArgb(101, 103, 107)
        lblLoginServer.AutoSize = False
        lblLoginServer.Size = New Size(240, 20)
        lblLoginServer.Location = New Point(30, 192)

        lblLoginPort.Text = "Cong (Port)"
        lblLoginPort.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblLoginPort.ForeColor = Color.FromArgb(101, 103, 107)
        lblLoginPort.AutoSize = False
        lblLoginPort.Size = New Size(110, 20)
        lblLoginPort.Location = New Point(280, 192)

        txtServer.Text = "127.0.0.1"
        txtServer.Location = New Point(30, 214)
        txtServer.Size = New Size(240, 30)
        txtServer.Font = New Font("Segoe UI", 11)
        txtServer.BorderStyle = BorderStyle.FixedSingle
        txtServer.BackColor = Color.White

        txtLoginPort.Text = "8888"
        txtLoginPort.Location = New Point(280, 214)
        txtLoginPort.Size = New Size(90, 30)
        txtLoginPort.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        txtLoginPort.BorderStyle = BorderStyle.FixedSingle
        txtLoginPort.BackColor = Color.White
        txtLoginPort.TextAlign = HorizontalAlignment.Center

        lblLoginUser.Text = "Ten dang nhap"
        lblLoginUser.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblLoginUser.ForeColor = Color.FromArgb(101, 103, 107)
        lblLoginUser.AutoSize = False
        lblLoginUser.Size = New Size(340, 20)
        lblLoginUser.Location = New Point(30, 258)

        txtUsername.Location = New Point(30, 280)
        txtUsername.Size = New Size(340, 30)
        txtUsername.Font = New Font("Segoe UI", 11)
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.BackColor = Color.White

        lblLoginPass.Text = "Mat khau"
        lblLoginPass.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblLoginPass.ForeColor = Color.FromArgb(101, 103, 107)
        lblLoginPass.AutoSize = False
        lblLoginPass.Size = New Size(340, 20)
        lblLoginPass.Location = New Point(30, 324)

        txtPassword.Location = New Point(30, 346)
        txtPassword.Size = New Size(340, 30)
        txtPassword.Font = New Font("Segoe UI", 11)
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.BackColor = Color.White
        txtPassword.PasswordChar = "*"c

        btnLogin.Text = "Dang nhap"
        btnLogin.Location = New Point(30, 394)
        btnLogin.Size = New Size(340, 44)
        btnLogin.BackColor = Color.FromArgb(0, 132, 255)
        btnLogin.ForeColor = Color.White
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnLogin.Cursor = Cursors.Hand

        lblLoginDivider.Text = "hoac"
        lblLoginDivider.Font = New Font("Segoe UI", 9)
        lblLoginDivider.ForeColor = Color.FromArgb(180, 180, 180)
        lblLoginDivider.AutoSize = False
        lblLoginDivider.Size = New Size(340, 24)
        lblLoginDivider.Location = New Point(30, 450)
        lblLoginDivider.TextAlign = ContentAlignment.MiddleCenter

        lnkRegister.Text = "Chua co tai khoan? Dang ky ngay"
        lnkRegister.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lnkRegister.LinkColor = Color.FromArgb(0, 132, 255)
        lnkRegister.ActiveLinkColor = Color.FromArgb(0, 100, 200)
        lnkRegister.AutoSize = False
        lnkRegister.Size = New Size(340, 28)
        lnkRegister.Location = New Point(30, 480)
        lnkRegister.TextAlign = ContentAlignment.MiddleCenter

        pnlLoginCard.Controls.Add(picLoginLogo)
        pnlLoginCard.Controls.Add(lblLoginTitle)
        pnlLoginCard.Controls.Add(lblLoginSub)
        pnlLoginCard.Controls.Add(lblLoginServer)
        pnlLoginCard.Controls.Add(lblLoginPort)
        pnlLoginCard.Controls.Add(txtServer)
        pnlLoginCard.Controls.Add(txtLoginPort)
        pnlLoginCard.Controls.Add(lblLoginUser)
        pnlLoginCard.Controls.Add(txtUsername)
        pnlLoginCard.Controls.Add(lblLoginPass)
        pnlLoginCard.Controls.Add(txtPassword)
        pnlLoginCard.Controls.Add(btnLogin)
        pnlLoginCard.Controls.Add(lblLoginDivider)
        pnlLoginCard.Controls.Add(lnkRegister)
        pnlLogin.Controls.Add(pnlLoginCard)

        ' ══════════════════════════════
        '  PANEL DANG KY
        ' ══════════════════════════════
        pnlRegister.Dock = DockStyle.Fill
        pnlRegister.BackColor = Color.FromArgb(245, 246, 250)
        pnlRegister.Visible = False

        Dim pnlRegCard As New Panel()
        pnlRegCard.Size = New Size(400, 590)
        pnlRegCard.BackColor = Color.White
        pnlRegCard.Location = New Point(250, 10)

        lblRegTitle.Text = "Tao tai khoan moi"
        lblRegTitle.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        lblRegTitle.ForeColor = Color.FromArgb(5, 5, 5)
        lblRegTitle.AutoSize = False
        lblRegTitle.Size = New Size(400, 36)
        lblRegTitle.Location = New Point(0, 20)
        lblRegTitle.TextAlign = ContentAlignment.MiddleCenter

        lblRegSub.Text = "Dien day du thong tin de dang ky"
        lblRegSub.Font = New Font("Segoe UI", 10)
        lblRegSub.ForeColor = Color.FromArgb(101, 103, 107)
        lblRegSub.AutoSize = False
        lblRegSub.Size = New Size(400, 22)
        lblRegSub.Location = New Point(0, 60)
        lblRegSub.TextAlign = ContentAlignment.MiddleCenter

        lblRegFullname.Text = "Ho va ten *"
        lblRegFullname.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblRegFullname.ForeColor = Color.FromArgb(101, 103, 107)
        lblRegFullname.AutoSize = False
        lblRegFullname.Size = New Size(340, 20)
        lblRegFullname.Location = New Point(30, 96)

        txtRegFullname.Location = New Point(30, 118)
        txtRegFullname.Size = New Size(340, 28)
        txtRegFullname.Font = New Font("Segoe UI", 10)
        txtRegFullname.BorderStyle = BorderStyle.FixedSingle
        txtRegFullname.BackColor = Color.White

        lblRegUser.Text = "Ten dang nhap *"
        lblRegUser.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblRegUser.ForeColor = Color.FromArgb(101, 103, 107)
        lblRegUser.AutoSize = False
        lblRegUser.Size = New Size(340, 20)
        lblRegUser.Location = New Point(30, 156)

        txtRegUser.Location = New Point(30, 178)
        txtRegUser.Size = New Size(340, 28)
        txtRegUser.Font = New Font("Segoe UI", 10)
        txtRegUser.BorderStyle = BorderStyle.FixedSingle
        txtRegUser.BackColor = Color.White

        lblRegPass.Text = "Mat khau * (it nhat 6 ky tu)"
        lblRegPass.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblRegPass.ForeColor = Color.FromArgb(101, 103, 107)
        lblRegPass.AutoSize = False
        lblRegPass.Size = New Size(340, 20)
        lblRegPass.Location = New Point(30, 216)

        txtRegPass.Location = New Point(30, 238)
        txtRegPass.Size = New Size(340, 28)
        txtRegPass.Font = New Font("Segoe UI", 10)
        txtRegPass.BorderStyle = BorderStyle.FixedSingle
        txtRegPass.BackColor = Color.White
        txtRegPass.PasswordChar = "*"c

        lblRegConfirm.Text = "Xac nhan mat khau *"
        lblRegConfirm.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblRegConfirm.ForeColor = Color.FromArgb(101, 103, 107)
        lblRegConfirm.AutoSize = False
        lblRegConfirm.Size = New Size(340, 20)
        lblRegConfirm.Location = New Point(30, 276)

        txtRegConfirm.Location = New Point(30, 298)
        txtRegConfirm.Size = New Size(340, 28)
        txtRegConfirm.Font = New Font("Segoe UI", 10)
        txtRegConfirm.BorderStyle = BorderStyle.FixedSingle
        txtRegConfirm.BackColor = Color.White
        txtRegConfirm.PasswordChar = "*"c

        lblRegEmail.Text = "Email"
        lblRegEmail.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblRegEmail.ForeColor = Color.FromArgb(101, 103, 107)
        lblRegEmail.AutoSize = False
        lblRegEmail.Size = New Size(340, 20)
        lblRegEmail.Location = New Point(30, 336)

        txtRegEmail.Location = New Point(30, 358)
        txtRegEmail.Size = New Size(340, 28)
        txtRegEmail.Font = New Font("Segoe UI", 10)
        txtRegEmail.BorderStyle = BorderStyle.FixedSingle
        txtRegEmail.BackColor = Color.White

        lblRegPhone.Text = "So dien thoai"
        lblRegPhone.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblRegPhone.ForeColor = Color.FromArgb(101, 103, 107)
        lblRegPhone.AutoSize = False
        lblRegPhone.Size = New Size(340, 20)
        lblRegPhone.Location = New Point(30, 396)

        txtRegPhone.Location = New Point(30, 418)
        txtRegPhone.Size = New Size(340, 28)
        txtRegPhone.Font = New Font("Segoe UI", 10)
        txtRegPhone.BorderStyle = BorderStyle.FixedSingle
        txtRegPhone.BackColor = Color.White

        btnRegister.Text = "Tao tai khoan"
        btnRegister.Location = New Point(30, 462)
        btnRegister.Size = New Size(340, 44)
        btnRegister.BackColor = Color.FromArgb(0, 132, 255)
        btnRegister.ForeColor = Color.White
        btnRegister.FlatStyle = FlatStyle.Flat
        btnRegister.FlatAppearance.BorderSize = 0
        btnRegister.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        btnRegister.Cursor = Cursors.Hand

        lnkBackLogin.Text = "Da co tai khoan? Dang nhap"
        lnkBackLogin.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lnkBackLogin.LinkColor = Color.FromArgb(0, 132, 255)
        lnkBackLogin.AutoSize = False
        lnkBackLogin.Size = New Size(340, 28)
        lnkBackLogin.Location = New Point(30, 518)
        lnkBackLogin.TextAlign = ContentAlignment.MiddleCenter

        pnlRegCard.Controls.Add(lblRegTitle)
        pnlRegCard.Controls.Add(lblRegSub)
        pnlRegCard.Controls.Add(lblRegFullname)
        pnlRegCard.Controls.Add(txtRegFullname)
        pnlRegCard.Controls.Add(lblRegUser)
        pnlRegCard.Controls.Add(txtRegUser)
        pnlRegCard.Controls.Add(lblRegPass)
        pnlRegCard.Controls.Add(txtRegPass)
        pnlRegCard.Controls.Add(lblRegConfirm)
        pnlRegCard.Controls.Add(txtRegConfirm)
        pnlRegCard.Controls.Add(lblRegEmail)
        pnlRegCard.Controls.Add(txtRegEmail)
        pnlRegCard.Controls.Add(lblRegPhone)
        pnlRegCard.Controls.Add(txtRegPhone)
        pnlRegCard.Controls.Add(btnRegister)
        pnlRegCard.Controls.Add(lnkBackLogin)
        pnlRegister.Controls.Add(pnlRegCard)

        ' ══════════════════════════════
        '  PANEL CHAT CHINH
        ' ══════════════════════════════
        pnlMain.Dock = DockStyle.Fill
        pnlMain.BackColor = Color.White
        pnlMain.Visible = False

        ' -- SIDEBAR --
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Width = 300
        pnlSidebar.BackColor = Color.White

        pnlSidebarHeader.Dock = DockStyle.Top
        pnlSidebarHeader.Height = 115
        pnlSidebarHeader.BackColor = Color.White

        picMyAvatar.Size = New Size(42, 42)
        picMyAvatar.Location = New Point(14, 14)
        picMyAvatar.BackColor = Color.FromArgb(0, 132, 255)
        picMyAvatar.SizeMode = PictureBoxSizeMode.CenterImage

        lblMyName.Text = "Dang tai..."
        lblMyName.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblMyName.ForeColor = Color.FromArgb(5, 5, 5)
        lblMyName.AutoSize = False
        lblMyName.Size = New Size(156, 22)
        lblMyName.Location = New Point(64, 14)

        lblMyStatus.Text = "Online"
        lblMyStatus.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblMyStatus.ForeColor = Color.FromArgb(49, 162, 76)
        lblMyStatus.AutoSize = False
        lblMyStatus.Size = New Size(156, 18)
        lblMyStatus.Location = New Point(64, 38)

        btnLogout.Text = "Xuat"
        btnLogout.Location = New Point(230, 18)
        btnLogout.Size = New Size(54, 28)
        btnLogout.BackColor = Color.White
        btnLogout.ForeColor = Color.FromArgb(101, 103, 107)
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(220, 220, 220)
        btnLogout.FlatAppearance.BorderSize = 1
        btnLogout.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnLogout.Cursor = Cursors.Hand

        pnlSearchBox.Location = New Point(14, 64)
        pnlSearchBox.Size = New Size(272, 34)
        pnlSearchBox.BackColor = Color.FromArgb(240, 242, 245)

        lblSearchIcon.Text = "?"
        lblSearchIcon.Location = New Point(8, 7)
        lblSearchIcon.AutoSize = True
        lblSearchIcon.Font = New Font("Segoe UI", 11)

        txtSearchUser.Location = New Point(28, 6)
        txtSearchUser.Size = New Size(238, 22)
        txtSearchUser.BorderStyle = BorderStyle.None
        txtSearchUser.BackColor = Color.FromArgb(240, 242, 245)
        txtSearchUser.Font = New Font("Segoe UI", 10)
        txtSearchUser.ForeColor = Color.FromArgb(5, 5, 5)

        pnlSearchBox.Controls.Add(lblSearchIcon)
        pnlSearchBox.Controls.Add(txtSearchUser)

        pnlSidebarHeader.Controls.Add(picMyAvatar)
        pnlSidebarHeader.Controls.Add(lblMyName)
        pnlSidebarHeader.Controls.Add(lblMyStatus)
        pnlSidebarHeader.Controls.Add(btnLogout)
        pnlSidebarHeader.Controls.Add(pnlSearchBox)

        pnlUserList.Dock = DockStyle.Fill
        pnlUserList.BackColor = Color.White

        lstUsers.Dock = DockStyle.Fill
        lstUsers.BorderStyle = BorderStyle.None
        lstUsers.BackColor = Color.White
        lstUsers.Font = New Font("Segoe UI", 10.5)
        lstUsers.ItemHeight = 58
        lstUsers.DrawMode = DrawMode.OwnerDrawFixed
        lstUsers.IntegralHeight = False

        pnlUserList.Controls.Add(lstUsers)
        pnlSidebar.Controls.Add(pnlUserList)
        pnlSidebar.Controls.Add(pnlSidebarHeader)

        Dim pnlDivider As New Panel()
        pnlDivider.Dock = DockStyle.Left
        pnlDivider.Width = 1
        pnlDivider.BackColor = Color.FromArgb(228, 230, 235)

        ' -- CHAT AREA --
        pnlChatArea.Dock = DockStyle.Fill
        pnlChatArea.BackColor = Color.White

        pnlChatHeader.Dock = DockStyle.Top
        pnlChatHeader.Height = 60
        pnlChatHeader.BackColor = Color.White

        picPartnerAvatar.Size = New Size(42, 42)
        picPartnerAvatar.Location = New Point(16, 9)
        picPartnerAvatar.BackColor = Color.FromArgb(240, 148, 251)
        picPartnerAvatar.SizeMode = PictureBoxSizeMode.CenterImage

        lblChatPartnerName.Text = "Chon nguoi de chat"
        lblChatPartnerName.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblChatPartnerName.ForeColor = Color.FromArgb(5, 5, 5)
        lblChatPartnerName.AutoSize = False
        lblChatPartnerName.Size = New Size(380, 24)
        lblChatPartnerName.Location = New Point(70, 9)

        lblChatPartnerStatus.Text = ""
        lblChatPartnerStatus.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblChatPartnerStatus.ForeColor = Color.FromArgb(49, 162, 76)
        lblChatPartnerStatus.AutoSize = False
        lblChatPartnerStatus.Size = New Size(280, 18)
        lblChatPartnerStatus.Location = New Point(70, 35)

        pnlChatHeader.Controls.Add(picPartnerAvatar)
        pnlChatHeader.Controls.Add(lblChatPartnerName)
        pnlChatHeader.Controls.Add(lblChatPartnerStatus)

        Dim pnlHeaderBorder As New Panel()
        pnlHeaderBorder.Dock = DockStyle.Top
        pnlHeaderBorder.Height = 1
        pnlHeaderBorder.BackColor = Color.FromArgb(228, 230, 235)

        pnlMessages.Dock = DockStyle.Fill
        pnlMessages.BackColor = Color.White
        pnlMessages.AutoScroll = True
        pnlMessages.Padding = New Padding(12, 10, 12, 6)

        Dim pnlInputBorder As New Panel()
        pnlInputBorder.Dock = DockStyle.Bottom
        pnlInputBorder.Height = 1
        pnlInputBorder.BackColor = Color.FromArgb(228, 230, 235)

        pnlInputArea.Dock = DockStyle.Bottom
        pnlInputArea.Height = 58
        pnlInputArea.BackColor = Color.White

        ' txtMessage dat TRUC TIEP vao pnlInputArea, bo pnlMsgBg trung gian
        txtMessage.Location = New Point(14, 12)
        txtMessage.Size = New Size(480, 32)
        txtMessage.BorderStyle = BorderStyle.FixedSingle
        txtMessage.BackColor = Color.FromArgb(240, 242, 245)
        txtMessage.Font = New Font("Segoe UI", 10.5)
        txtMessage.Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Top Or AnchorStyles.Bottom

        btnSend.Text = "Gui"
        btnSend.Location = New Point(506, 10)
        btnSend.Size = New Size(70, 36)
        btnSend.BackColor = Color.FromArgb(0, 132, 255)
        btnSend.ForeColor = Color.White
        btnSend.FlatStyle = FlatStyle.Flat
        btnSend.FlatAppearance.BorderSize = 0
        btnSend.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnSend.Cursor = Cursors.Hand
        btnSend.Anchor = AnchorStyles.Right Or AnchorStyles.Top

        pnlInputArea.Controls.Add(txtMessage)
        pnlInputArea.Controls.Add(btnSend)

        pnlChatArea.Controls.Add(pnlMessages)
        pnlChatArea.Controls.Add(pnlInputBorder)
        pnlChatArea.Controls.Add(pnlInputArea)
        pnlChatArea.Controls.Add(pnlHeaderBorder)
        pnlChatArea.Controls.Add(pnlChatHeader)

        pnlMain.Controls.Add(pnlChatArea)
        pnlMain.Controls.Add(pnlDivider)
        pnlMain.Controls.Add(pnlSidebar)

        ' Gan vao Form (thu tu quan trong)
        Me.Controls.Add(pnlMain)
        Me.Controls.Add(pnlRegister)
        Me.Controls.Add(pnlLogin)

        CType(picLoginLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(picMyAvatar, System.ComponentModel.ISupportInitialize).EndInit()
        CType(picPartnerAvatar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlLogin As Panel
    Friend WithEvents pnlRegister As Panel
    Friend WithEvents pnlMain As Panel
    Friend WithEvents picLoginLogo As PictureBox
    Friend WithEvents lblLoginTitle As Label
    Friend WithEvents lblLoginSub As Label
    Friend WithEvents lblLoginServer As Label
    Friend WithEvents lblLoginPort As Label
    Friend WithEvents txtServer As TextBox
    Friend WithEvents txtLoginPort As TextBox
    Friend WithEvents lblLoginUser As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblLoginPass As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblLoginDivider As Label
    Friend WithEvents lnkRegister As LinkLabel
    Friend WithEvents lblRegTitle As Label
    Friend WithEvents lblRegSub As Label
    Friend WithEvents lblRegFullname As Label
    Friend WithEvents txtRegFullname As TextBox
    Friend WithEvents lblRegUser As Label
    Friend WithEvents txtRegUser As TextBox
    Friend WithEvents lblRegPass As Label
    Friend WithEvents txtRegPass As TextBox
    Friend WithEvents lblRegConfirm As Label
    Friend WithEvents txtRegConfirm As TextBox
    Friend WithEvents lblRegEmail As Label
    Friend WithEvents txtRegEmail As TextBox
    Friend WithEvents lblRegPhone As Label
    Friend WithEvents txtRegPhone As TextBox
    Friend WithEvents btnRegister As Button
    Friend WithEvents lnkBackLogin As LinkLabel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlSidebarHeader As Panel
    Friend WithEvents picMyAvatar As PictureBox
    Friend WithEvents lblMyName As Label
    Friend WithEvents lblMyStatus As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlSearchBox As Panel
    Friend WithEvents lblSearchIcon As Label
    Friend WithEvents txtSearchUser As TextBox
    Friend WithEvents pnlUserList As Panel
    Friend WithEvents lstUsers As ListBox
    Friend WithEvents pnlChatArea As Panel
    Friend WithEvents pnlChatHeader As Panel
    Friend WithEvents picPartnerAvatar As PictureBox
    Friend WithEvents lblChatPartnerName As Label
    Friend WithEvents lblChatPartnerStatus As Label
    Friend WithEvents pnlMessages As Panel
    Friend WithEvents pnlInputArea As Panel
    Friend WithEvents txtMessage As TextBox
    Friend WithEvents btnSend As Button

End Class