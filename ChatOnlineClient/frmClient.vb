' ============================================
' frmClient.vb - .NET Framework 4.8
' ============================================

Imports System.Net.Sockets
Imports System.Threading
Imports System.Text
Imports System.Drawing
Imports System.Drawing.Drawing2D

Public Class frmClient

    Private _client As TcpClient
    Private _stream As NetworkStream

    Public myUserID As Integer = -1
    Public myFullName As String = ""

    Private chatWithID As Integer = -1
    Private chatWithName As String = ""

    Private WithEvents timerRefresh As New System.Windows.Forms.Timer()

    Private Structure UserItem
        Dim UserID As Integer
        Dim FullName As String
        Dim Status As String
    End Structure
    Private userItems As New List(Of UserItem)()

    Private avatarColors() As Color = {
        Color.FromArgb(0, 132, 255),
        Color.FromArgb(240, 93, 94),
        Color.FromArgb(67, 183, 100),
        Color.FromArgb(255, 167, 38),
        Color.FromArgb(171, 71, 188),
        Color.FromArgb(0, 188, 212),
        Color.FromArgb(255, 87, 34)
    }

    Private Sub frmClient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RoundPic(picLoginLogo, 18)
        RoundPic(picMyAvatar, 21)
        RoundPic(picPartnerAvatar, 21)
        DrawLogo(picLoginLogo)
        txtMessage.Text = ""
        txtMessage.ForeColor = Color.FromArgb(5, 5, 5)
        txtSearchUser.Text = "Tim kiem..."
        txtSearchUser.ForeColor = Color.FromArgb(160, 160, 160)
        AddHandler txtSearchUser.Enter, Sub(s, ev)
                                            If txtSearchUser.Text = "Tim kiem..." Then
                                                txtSearchUser.Text = ""
                                                txtSearchUser.ForeColor = Color.FromArgb(5, 5, 5)
                                            End If
                                        End Sub
        AddHandler txtSearchUser.Leave, Sub(s, ev)
                                            If String.IsNullOrWhiteSpace(txtSearchUser.Text) Then
                                                txtSearchUser.Text = "Tim kiem..."
                                                txtSearchUser.ForeColor = Color.FromArgb(160, 160, 160)
                                            End If
                                        End Sub
        timerRefresh.Interval = 12000
        timerRefresh.Start()
    End Sub

    Private Sub timerRefresh_Tick(sender As Object, e As EventArgs) Handles timerRefresh.Tick
        If myUserID > 0 Then Send("GETUSERS|" & myUserID)
    End Sub

    Private Function ConnectToServer() As Boolean
        Try
            _client = New TcpClient()
            _client.Connect(txtServer.Text.Trim(), CInt(txtLoginPort.Text.Trim()))
            _stream = _client.GetStream()
            Dim t As New Thread(AddressOf ReceiveLoop)
            t.IsBackground = True
            t.Start()
            Return True
        Catch ex As Exception
            MessageBox.Show("Khong ket noi duoc!" & Environment.NewLine & ex.Message,
                            "Loi ket noi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub Send(message As String)
        Try
            If _stream Is Nothing Then Return
            Dim data = Encoding.UTF8.GetBytes(message)
            _stream.Write(data, 0, data.Length)
        Catch
        End Try
    End Sub

    Private Sub ReceiveLoop()
        Dim buffer(65535) As Byte
        While _client IsNot Nothing AndAlso _client.Connected
            Try
                Dim bytes = _stream.Read(buffer, 0, buffer.Length)
                If bytes = 0 Then Exit While
                ProcessMsg(Encoding.UTF8.GetString(buffer, 0, bytes))
            Catch
                Exit While
            End Try
        End While
    End Sub

    Private Sub ProcessMsg(msg As String)
        Dim parts = msg.Split("|"c)
        Select Case parts(0).ToUpper()
            Case "LOGIN_OK"
                myUserID = CInt(parts(1))
                myFullName = parts(2)
                OnLoginOK()
            Case "LOGIN_FAIL"
                ShowMsg(parts(1), True)
                UI(Sub()
                       btnLogin.Text = "Dang nhap"
                       btnLogin.Enabled = True
                   End Sub)
            Case "REGISTER_OK"
                ShowMsg("Dang ky thanh cong! Vui long dang nhap.", False)
                UI(Sub() ShowPanel(pnlLogin))
            Case "REGISTER_FAIL"
                ShowMsg(parts(1), True)
            Case "USERS"
                If msg.Length > 6 Then LoadUsers(msg.Substring(6))
            Case "MESSAGES"
                If msg.Length > 9 Then LoadMessages(msg.Substring(9))
            Case "NEWMSG"
                If parts.Length >= 4 Then
                    Dim sid = CInt(parts(1))
                    Dim content = parts(2)
                    Dim time = parts(3)
                    If sid = chatWithID Then
                        AddBubble(chatWithName, content, time, False)
                    End If
                End If
            Case "LOGOUT_OK"
                Application.Exit()
        End Select
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim u = txtUsername.Text.Trim()
        Dim p = txtPassword.Text
        If String.IsNullOrEmpty(u) Then ShowMsg("Nhap ten dang nhap!", True) : Return
        If String.IsNullOrEmpty(p) Then ShowMsg("Nhap mat khau!", True) : Return
        btnLogin.Text = "Dang ket noi..."
        btnLogin.Enabled = False
        If Not ConnectToServer() Then
            btnLogin.Text = "Dang nhap"
            btnLogin.Enabled = True
            Return
        End If
        Send("LOGIN|" & u & "|" & p)
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then btnLogin.PerformClick()
    End Sub

    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown
        If e.KeyCode = Keys.Enter Then txtPassword.Focus()
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim fn = txtRegFullname.Text.Trim()
        Dim un = txtRegUser.Text.Trim()
        Dim pw = txtRegPass.Text
        Dim cf = txtRegConfirm.Text
        If String.IsNullOrEmpty(fn) Then ShowMsg("Nhap ho ten!", True) : Return
        If String.IsNullOrEmpty(un) Then ShowMsg("Nhap ten dang nhap!", True) : Return
        If pw.Length < 6 Then ShowMsg("Mat khau phai co it nhat 6 ky tu!", True) : Return
        If pw <> cf Then ShowMsg("Mat khau xac nhan khong khop!", True) : Return
        If Not ConnectToServer() Then Return
        Send("REGISTER|" & un & "|" & pw & "|" & fn & "|" &
             txtRegEmail.Text.Trim() & "|" & txtRegPhone.Text.Trim())
    End Sub

    ' ════════════════════
    '  GUI TIN NHAN
    ' ════════════════════
    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        DoSend()
    End Sub

    Private Sub txtMessage_KeyDown(sender As Object, e As KeyEventArgs) Handles txtMessage.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            e.SuppressKeyPress = True
            DoSend()
        End If
    End Sub

    Private Sub DoSend()
        Dim content As String = txtMessage.Text.Trim()
        If String.IsNullOrEmpty(content) Then Return
        If chatWithID = -1 Then
            ShowMsg("Vui long chon nguoi de chat truoc!", False)
            Return
        End If
        Dim timeStr As String = DateTime.Now.ToString("HH:mm")
        AddBubble("Ban", content, timeStr, True)
        txtMessage.Text = ""
        txtMessage.Focus()
        Send("SEND|" & myUserID & "|" & chatWithID & "|" & content)
    End Sub

    Private Sub lstUsers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstUsers.SelectedIndexChanged
        Dim idx = lstUsers.SelectedIndex
        If idx < 0 OrElse idx >= userItems.Count Then Return
        Dim u = userItems(idx)
        chatWithID = u.UserID
        chatWithName = u.FullName
        lblChatPartnerName.Text = u.FullName
        If u.Status = "online" Then
            lblChatPartnerStatus.Text = "Dang hoat dong"
            lblChatPartnerStatus.ForeColor = Color.FromArgb(49, 162, 76)
        Else
            lblChatPartnerStatus.Text = "Offline"
            lblChatPartnerStatus.ForeColor = Color.FromArgb(154, 160, 166)
        End If
        Dim ci = Math.Abs(u.UserID) Mod avatarColors.Length
        picPartnerAvatar.BackColor = avatarColors(ci)
        DrawAvatar(picPartnerAvatar, u.FullName)
        pnlMessages.Controls.Clear()
        txtMessage.Text = ""
        txtMessage.Focus()
        Send("GETMSG|" & myUserID & "|" & chatWithID)
    End Sub

    Private Sub lstUsers_DrawItem(sender As Object, e As DrawItemEventArgs) Handles lstUsers.DrawItem
        If e.Index < 0 OrElse e.Index >= userItems.Count Then Return
        Dim u = userItems(e.Index)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Dim isSelected = (e.State And DrawItemState.Selected) = DrawItemState.Selected
        g.FillRectangle(New SolidBrush(If(isSelected, Color.FromArgb(231, 243, 255), Color.White)), e.Bounds)
        Dim ci = Math.Abs(u.UserID) Mod avatarColors.Length
        Dim av = New Rectangle(e.Bounds.X + 10, e.Bounds.Y + 9, 40, 40)
        Using gp As New GraphicsPath()
            gp.AddEllipse(av)
            g.SetClip(gp)
            g.FillEllipse(New SolidBrush(avatarColors(ci)), av)
            g.ResetClip()
        End Using
        Dim ini = If(u.FullName.Length > 0, u.FullName.Substring(0, 1).ToUpper(), "?")
        Dim sf As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
        g.DrawString(ini, New Font("Segoe UI", 14, FontStyle.Bold), Brushes.White,
                     New RectangleF(av.X, av.Y, av.Width, av.Height), sf)
        Dim dc = If(u.Status = "online", Color.FromArgb(49, 162, 76), Color.FromArgb(180, 180, 180))
        g.FillEllipse(Brushes.White, New Rectangle(av.Right - 13, av.Bottom - 13, 14, 14))
        g.FillEllipse(New SolidBrush(dc), New Rectangle(av.Right - 11, av.Bottom - 11, 11, 11))
        Dim nx = e.Bounds.X + 60
        g.DrawString(u.FullName, New Font("Segoe UI", 10.5, FontStyle.Bold),
                     New SolidBrush(If(isSelected, Color.FromArgb(0, 100, 200), Color.FromArgb(5, 5, 5))),
                     New RectangleF(nx, e.Bounds.Y + 10, e.Bounds.Width - nx - 10, 22))
        Dim st = If(u.Status = "online", "Dang hoat dong", "Offline")
        g.DrawString(st, New Font("Segoe UI", 9), New SolidBrush(dc),
                     New RectangleF(nx, e.Bounds.Y + 33, e.Bounds.Width - nx - 10, 18))
        g.DrawLine(New Pen(Color.FromArgb(240, 242, 245)),
                   e.Bounds.X + 60, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
    End Sub

    Private Sub LoadUsers(data As String)
        UI(Sub()
               userItems.Clear()
               lstUsers.Items.Clear()
               If String.IsNullOrEmpty(data) Then Return
               For Each item In data.TrimEnd(";"c).Split(";"c)
                   If String.IsNullOrEmpty(item) Then Continue For
                   Dim p = item.Split("~"c)
                   If p.Length >= 3 Then
                       userItems.Add(New UserItem With {
                           .UserID = CInt(p(0)),
                           .FullName = p(1),
                           .Status = p(2)
                       })
                       lstUsers.Items.Add(p(1))
                   End If
               Next
               lstUsers.Refresh()
           End Sub)
    End Sub

    Private Sub LoadMessages(data As String)
        UI(Sub()
               pnlMessages.Controls.Clear()
               If String.IsNullOrEmpty(data) Then Return
               For Each item In data.TrimEnd(";"c).Split(";"c)
                   If String.IsNullOrEmpty(item) Then Continue For
                   Dim p = item.Split("~"c)
                   If p.Length >= 5 Then
                       AddBubble(p(2), p(3), p(4), CInt(p(1)) = myUserID)
                   End If
               Next
           End Sub)
    End Sub

    Private Sub AddBubble(senderName As String, content As String, time As String, isMe As Boolean)
        UI(Sub()
               ' Tinh chieu rong kha dung
               Dim panelW As Integer = pnlMessages.ClientSize.Width
               If panelW < 200 Then panelW = 560
               Dim maxBubbleW As Integer = CInt(panelW * 0.62)
               Dim margin As Integer = 10

               ' Label noi dung
               Dim lblC As New Label()
               lblC.Text = content
               lblC.Font = New Font("Segoe UI", 10.5)
               lblC.MaximumSize = New Size(maxBubbleW - 20, 0)
               lblC.AutoSize = True
               lblC.ForeColor = If(isMe, Color.White, Color.FromArgb(20, 20, 20))
               lblC.BackColor = Color.Transparent
               lblC.Padding = New Padding(0)
               lblC.Location = New Point(10, 7)

               ' Label gio
               Dim lblT As New Label()
               lblT.Text = time
               lblT.Font = New Font("Segoe UI", 8)
               lblT.AutoSize = True
               lblT.ForeColor = If(isMe, Color.FromArgb(200, 230, 255), Color.FromArgb(140, 140, 140))
               lblT.BackColor = Color.Transparent
               lblT.Location = New Point(10, 7 + lblC.PreferredHeight + 2)

               ' Bubble panel
               Dim bubbleW As Integer = Math.Max(lblC.PreferredWidth + 22, 50)
               If bubbleW > maxBubbleW Then bubbleW = maxBubbleW
               Dim bubbleH As Integer = 7 + lblC.PreferredHeight + 4 + lblT.PreferredHeight + 8

               Dim bubble As New Panel()
               bubble.BackColor = If(isMe, Color.FromArgb(0, 120, 215), Color.FromArgb(230, 232, 235))
               bubble.Size = New Size(bubbleW, bubbleH)
               bubble.Controls.Add(lblC)
               bubble.Controls.Add(lblT)

               ' Row chua bubble, can trai hoac phai
               Dim rowY As Integer = 0
               If pnlMessages.Controls.Count > 0 Then
                   Dim last = pnlMessages.Controls(pnlMessages.Controls.Count - 1)
                   rowY = last.Bottom + 4
               End If

               Dim row As New Panel()
               row.BackColor = Color.White
               row.Size = New Size(panelW - 4, bubbleH + 6)
               row.Location = New Point(0, rowY)

               If isMe Then
                   bubble.Location = New Point(panelW - bubbleW - margin - 4, 3)
               Else
                   bubble.Location = New Point(margin, 3)
               End If

               row.Controls.Add(bubble)
               pnlMessages.Controls.Add(row)

               ' Scroll xuong cuoi
               pnlMessages.AutoScrollPosition = New Point(0, pnlMessages.DisplayRectangle.Height)
           End Sub)
    End Sub

    Private Sub OnLoginOK()
        UI(Sub()
               btnLogin.Text = "Dang nhap"
               btnLogin.Enabled = True
               lblMyName.Text = myFullName
               picMyAvatar.BackColor = avatarColors(Math.Abs(myUserID) Mod avatarColors.Length)
               DrawAvatar(picMyAvatar, myFullName)
               Me.Text = "Chat Online - " & myFullName
               ShowPanel(pnlMain)
               Send("GETUSERS|" & myUserID)
               txtMessage.Focus()
           End Sub)
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Ban co chac muon dang xuat?", "Xac nhan",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Send("LOGOUT|" & myUserID)
        End If
    End Sub

    Private Sub lnkRegister_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkRegister.LinkClicked
        ShowPanel(pnlRegister)
    End Sub

    Private Sub lnkBackLogin_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkBackLogin.LinkClicked
        ShowPanel(pnlLogin)
    End Sub

    Private Sub ShowPanel(pnl As Panel)
        pnlLogin.Visible = False
        pnlRegister.Visible = False
        pnlMain.Visible = False
        pnl.Visible = True
        pnl.BringToFront()
    End Sub

    Private Sub frmClient_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        timerRefresh.Stop()
        If myUserID > 0 Then
            Try
                Send("LOGOUT|" & myUserID)
            Catch
            End Try
        End If
        Try
            If _client IsNot Nothing Then _client.Close()
        Catch
        End Try
    End Sub

    Private Sub UI(action As Action)
        Try
            If Me.InvokeRequired Then
                Me.Invoke(action)
            Else
                action()
            End If
        Catch
        End Try
    End Sub

    Private Sub ShowMsg(msg As String, isError As Boolean)
        UI(Sub()
               MessageBox.Show(msg, "Thong bao", MessageBoxButtons.OK,
                               If(isError, MessageBoxIcon.Warning, MessageBoxIcon.Information))
           End Sub)
    End Sub

    Private Sub RoundPic(pic As PictureBox, r As Integer)
        Dim gp As New GraphicsPath()
        gp.AddEllipse(0, 0, pic.Width, pic.Height)
        pic.Region = New Region(gp)
    End Sub

    Private Sub DrawAvatar(pic As PictureBox, name As String)
        Try
            Dim bmp As New Bitmap(pic.Width, pic.Height)
            Using g = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.FillEllipse(New SolidBrush(pic.BackColor), 0, 0, bmp.Width - 1, bmp.Height - 1)
                Dim ini = If(name.Length > 0, name.Substring(0, 1).ToUpper(), "?")
                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center
                }
                g.DrawString(ini, New Font("Segoe UI", CSng(pic.Height * 0.38), FontStyle.Bold),
                             Brushes.White, New RectangleF(0, 0, bmp.Width, bmp.Height), sf)
            End Using
            pic.Image = bmp
            pic.BackColor = Color.Transparent
        Catch
        End Try
    End Sub

    Private Sub DrawLogo(pic As PictureBox)
        Try
            Dim bmp As New Bitmap(pic.Width, pic.Height)
            Using g = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.FillRectangle(New SolidBrush(Color.FromArgb(0, 132, 255)), 0, 0, bmp.Width, bmp.Height)
                Dim sf As New StringFormat() With {
                    .Alignment = StringAlignment.Center,
                    .LineAlignment = StringAlignment.Center
                }
                g.DrawString("C", New Font("Segoe UI", CSng(pic.Height * 0.42), FontStyle.Bold),
                             Brushes.White, New RectangleF(0, 0, bmp.Width, bmp.Height), sf)
            End Using
            pic.Image = bmp
        Catch
        End Try
    End Sub

End Class