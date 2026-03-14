' ============================================
' frmServer.vb - .NET Framework 4.8
' Khong can cai them NuGet gi ca
' ============================================

Imports System.Net
Imports System.Net.Sockets
Imports System.Threading
Imports System.Text
Imports System.Data
Imports System.Data.SqlClient

Public Class frmServer

    Private server As TcpListener
    Private clients As New Dictionary(Of Integer, TcpClient)()
    Private isRunning As Boolean = False

    Private Const connStr As String =
        "Server=DESKTOP-ODQMQ2I;Database=ChatOnlineDB;Integrated Security=True;"

    ' ════════════════════
    '  LOAD FORM
    ' ════════════════════
    Private Sub frmServer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnStop.Enabled = False
        RefreshUserGrid()
    End Sub

    ' ════════════════════
    '  KHOI DONG / DUNG SERVER
    ' ════════════════════
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        Try
            Dim port As Integer = CInt(txtPort.Text)
            server = New TcpListener(IPAddress.Any, port)
            server.Start()
            isRunning = True
            btnStart.Enabled = False
            btnStop.Enabled = True
            AppendLog("Server khoi dong tai cong " & port)
            Dim t As New Thread(AddressOf ListenForClients)
            t.IsBackground = True
            t.Start()
        Catch ex As Exception
            MessageBox.Show("Loi: " & ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        isRunning = False
        Try : server.Stop() : Catch : End Try
        btnStart.Enabled = True
        btnStop.Enabled = False
        AppendLog("Server da dung.")
    End Sub

    ' ════════════════════
    '  LANG NGHE CLIENT
    ' ════════════════════
    Private Sub ListenForClients()
        While isRunning
            Try
                Dim c As TcpClient = server.AcceptTcpClient()
                AppendLog("Co ket noi moi...")
                Dim t As New Thread(Sub() HandleClient(c))
                t.IsBackground = True
                t.Start()
            Catch
            End Try
        End While
    End Sub

    ' ════════════════════
    '  XU LY CLIENT
    ' ════════════════════
    Private Sub HandleClient(client As TcpClient)
        Dim stream = client.GetStream()
        Dim buffer(65535) As Byte
        Dim userID As Integer = -1

        While client.Connected
            Try
                Dim bytes = stream.Read(buffer, 0, buffer.Length)
                If bytes = 0 Then Exit While
                Dim msg = Encoding.UTF8.GetString(buffer, 0, bytes)
                Dim parts = msg.Split("|"c)
                Dim cmd = parts(0).ToUpper()

                Select Case cmd
                    Case "LOGIN"
                        If parts.Length >= 3 Then userID = DoLogin(parts(1), parts(2), client)
                    Case "REGISTER"
                        If parts.Length >= 6 Then DoRegister(parts, client)
                    Case "SEND"
                        If parts.Length >= 4 Then DoSendMsg(CInt(parts(1)), CInt(parts(2)), parts(3), client)
                    Case "GETMSG"
                        If parts.Length >= 3 Then DoGetMessages(CInt(parts(1)), CInt(parts(2)), client)
                    Case "GETUSERS"
                        If parts.Length >= 2 Then DoGetUsers(CInt(parts(1)), client)
                    Case "LOGOUT"
                        If parts.Length >= 2 Then DoLogout(CInt(parts(1)), client)
                        Exit While
                    Case "DELETEUSER"
                        If parts.Length >= 2 Then DoDeleteUser(CInt(parts(1)), client)
                    Case "UPDATEUSER"
                        If parts.Length >= 6 Then DoUpdateUser(parts, client)
                End Select
            Catch ex As Exception
                AppendLog("Loi: " & ex.Message)
                Exit While
            End Try
        End While

        If userID > 0 Then
            SyncLock clients : clients.Remove(userID) : End SyncLock
            SetStatus(userID, "offline")
            AppendLog("User " & userID & " ngat ket noi.")
            RefreshUserGrid()
            UpdateCount()
        End If
        Try : client.Close() : Catch : End Try
    End Sub

    ' ════════════════════
    '  DANG NHAP
    ' ════════════════════
    Private Function DoLogin(username As String, password As String, client As TcpClient) As Integer
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_Login", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@Username", username)
                    cmd.Parameters.AddWithValue("@Password", password)
                    Dim r = cmd.ExecuteReader()
                    If r.Read() Then
                        Dim uid = CInt(r("UserID"))
                        Dim fn = r("FullName").ToString()
                        Dim adm = CBool(r("IsAdmin"))
                        r.Close()
                        SetStatus(uid, "online")
                        SyncLock clients : clients(uid) = client : End SyncLock
                        Send(client, "LOGIN_OK|" & uid & "|" & fn & "|" & adm)
                        AppendLog("[" & username & "] dang nhap.")
                        RefreshUserGrid()
                        UpdateCount()
                        Return uid
                    Else
                        r.Close()
                        Send(client, "LOGIN_FAIL|Sai tai khoan hoac mat khau")
                        Return -1
                    End If
                End Using
            End Using
        Catch ex As Exception
            Send(client, "LOGIN_FAIL|Loi: " & ex.Message)
            Return -1
        End Try
    End Function

    ' ════════════════════
    '  DANG KY
    ' ════════════════════
    Private Sub DoRegister(parts() As String, client As TcpClient)
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_Register", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@Username", parts(1))
                    cmd.Parameters.AddWithValue("@Password", parts(2))
                    cmd.Parameters.AddWithValue("@FullName", parts(3))
                    cmd.Parameters.AddWithValue("@Email", If(parts.Length > 4, parts(4), ""))
                    cmd.Parameters.AddWithValue("@Phone", If(parts.Length > 5, parts(5), ""))
                    Dim result = cmd.ExecuteScalar()
                    If CInt(result) = -1 Then
                        Send(client, "REGISTER_FAIL|Ten dang nhap da ton tai!")
                    Else
                        Send(client, "REGISTER_OK|" & result.ToString())
                        AppendLog("Dang ky moi: " & parts(1))
                        RefreshUserGrid()
                    End If
                End Using
            End Using
        Catch ex As Exception
            Send(client, "REGISTER_FAIL|" & ex.Message)
        End Try
    End Sub

    ' ════════════════════
    '  GUI TIN NHAN
    ' ════════════════════
    Private Sub DoSendMsg(senderID As Integer, receiverID As Integer, content As String, senderClient As TcpClient)
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_SendMessage", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@SenderID", senderID)
                    cmd.Parameters.AddWithValue("@ReceiverID", receiverID)
                    cmd.Parameters.AddWithValue("@Content", content)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Dim now = DateTime.Now.ToString("HH:mm")
            SyncLock clients
                If clients.ContainsKey(receiverID) Then
                    Send(clients(receiverID), "NEWMSG|" & senderID & "|" & content & "|" & now)
                End If
            End SyncLock
            Send(senderClient, "SENT_OK|" & now)
        Catch ex As Exception
            Send(senderClient, "SENT_FAIL|" & ex.Message)
        End Try
    End Sub

    ' ════════════════════
    '  LAY LICH SU TIN NHAN
    ' ════════════════════
    Private Sub DoGetMessages(uid1 As Integer, uid2 As Integer, client As TcpClient)
        Try
            Dim sb As New StringBuilder("MESSAGES|")
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_GetMessages", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@UserID1", uid1)
                    cmd.Parameters.AddWithValue("@UserID2", uid2)
                    Dim r = cmd.ExecuteReader()
                    While r.Read()
                        sb.Append(r("MessageID").ToString() & "~")
                        sb.Append(r("SenderID").ToString() & "~")
                        sb.Append(r("SenderName").ToString() & "~")
                        sb.Append(r("Content").ToString() & "~")
                        sb.Append(CDate(r("SentAt")).ToString("dd/MM HH:mm") & ";")
                    End While
                End Using
            End Using
            Send(client, sb.ToString())
        Catch ex As Exception
            Send(client, "MESSAGES|")
        End Try
    End Sub

    ' ════════════════════
    '  LAY DANH SACH USERS
    ' ════════════════════
    Private Sub DoGetUsers(currentUserID As Integer, client As TcpClient)
        Try
            Dim sb As New StringBuilder("USERS|")
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_GetOnlineUsers", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@CurrentUserID", currentUserID)
                    Dim r = cmd.ExecuteReader()
                    While r.Read()
                        sb.Append(r("UserID").ToString() & "~")
                        sb.Append(r("FullName").ToString() & "~")
                        sb.Append(r("Status").ToString() & ";")
                    End While
                End Using
            End Using
            Send(client, sb.ToString())
        Catch ex As Exception
            Send(client, "USERS|")
        End Try
    End Sub

    ' ════════════════════
    '  DANG XUAT / XOA / SUA
    ' ════════════════════
    Private Sub DoLogout(userID As Integer, client As TcpClient)
        SetStatus(userID, "offline")
        SyncLock clients : clients.Remove(userID) : End SyncLock
        Send(client, "LOGOUT_OK")
        AppendLog("User " & userID & " dang xuat.")
        RefreshUserGrid()
        UpdateCount()
    End Sub

    Private Sub DoDeleteUser(userID As Integer, client As TcpClient)
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_DeleteUser", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Send(client, "DELETE_OK")
            AppendLog("Xoa user ID=" & userID)
            RefreshUserGrid()
        Catch ex As Exception
            AppendLog("Loi xoa: " & ex.Message)
        End Try
    End Sub

    Private Sub DoUpdateUser(parts() As String, client As TcpClient)
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_UpdateUser", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@UserID", CInt(parts(1)))
                    cmd.Parameters.AddWithValue("@FullName", parts(2))
                    cmd.Parameters.AddWithValue("@Email", parts(3))
                    cmd.Parameters.AddWithValue("@Phone", parts(4))
                    cmd.Parameters.AddWithValue("@IsActive", CBool(parts(5)))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Send(client, "UPDATE_OK")
            RefreshUserGrid()
        Catch ex As Exception
            AppendLog("Loi sua: " & ex.Message)
        End Try
    End Sub

    ' ════════════════════
    '  NUT GIAO DIEN
    ' ════════════════════
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        DoSearch(txtSearch.Text.Trim())
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then DoSearch(txtSearch.Text.Trim())
    End Sub

    Private Sub DoSearch(keyword As String)
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_SearchUsers", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@Keyword", keyword)
                    Dim da As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvUsers.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            AppendLog("Loi tim kiem: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        RefreshUserGrid()
        AppendLog("Da lam moi.")
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Dim uid As Integer = -1
        Dim fn As String = ""
        Dim em As String = ""
        Dim ph As String = ""

        If dgvUsers.SelectedRows.Count > 0 Then
            Dim row = dgvUsers.SelectedRows(0)
            uid = CInt(row.Cells(0).Value)
            fn = If(row.Cells(2).Value IsNot Nothing, row.Cells(2).Value.ToString(), "")
            em = If(row.Cells(3).Value IsNot Nothing, row.Cells(3).Value.ToString(), "")
            ph = If(row.Cells(4).Value IsNot Nothing, row.Cells(4).Value.ToString(), "")
        ElseIf dgvUsers.CurrentRow IsNot Nothing Then
            Dim row = dgvUsers.CurrentRow
            uid = CInt(row.Cells(0).Value)
            fn = If(row.Cells(2).Value IsNot Nothing, row.Cells(2).Value.ToString(), "")
            em = If(row.Cells(3).Value IsNot Nothing, row.Cells(3).Value.ToString(), "")
            ph = If(row.Cells(4).Value IsNot Nothing, row.Cells(4).Value.ToString(), "")
        Else
            MessageBox.Show("Vui long chon 1 nguoi dung!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim frm As New frmEditUser(uid, fn, em, ph)
        If frm.ShowDialog() = DialogResult.OK Then
            Try
                Using conn As New SqlConnection(connStr)
                    conn.Open()
                    Using cmd As New SqlCommand("sp_UpdateUser", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@UserID", uid)
                        cmd.Parameters.AddWithValue("@FullName", frm.NewFullName)
                        cmd.Parameters.AddWithValue("@Email", frm.NewEmail)
                        cmd.Parameters.AddWithValue("@Phone", frm.NewPhone)
                        cmd.Parameters.AddWithValue("@IsActive", True)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                AppendLog("Cap nhat user ID=" & uid)
                RefreshUserGrid()
                MessageBox.Show("Cap nhat thanh cong!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppendLog("Loi cap nhat: " & ex.Message)
                MessageBox.Show("Loi: " & ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        ' Lay dong duoc chon (ho tro ca click vao o don le)
        Dim uid As Integer = -1
        Dim uname As String = "?"

        If dgvUsers.SelectedRows.Count > 0 Then
            Dim row = dgvUsers.SelectedRows(0)
            uid = CInt(row.Cells(0).Value)
            uname = If(row.Cells(1).Value IsNot Nothing, row.Cells(1).Value.ToString(), "?")
        ElseIf dgvUsers.CurrentRow IsNot Nothing Then
            Dim row = dgvUsers.CurrentRow
            uid = CInt(row.Cells(0).Value)
            uname = If(row.Cells(1).Value IsNot Nothing, row.Cells(1).Value.ToString(), "?")
        Else
            MessageBox.Show("Vui long chon 1 nguoi dung!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If uid = -1 Then
            MessageBox.Show("Vui long chon 1 nguoi dung!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Ban co chac muon xoa [" & uname & "]?", "Xac nhan xoa",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conn As New SqlConnection(connStr)
                    conn.Open()
                    Using cmd As New SqlCommand("sp_DeleteUser", conn)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@UserID", uid)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                AppendLog("Da an [" & uname & "] ID=" & uid)
                RefreshUserGrid()
                MessageBox.Show("Da xoa thanh cong!", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                AppendLog("Loi xoa: " & ex.Message)
                MessageBox.Show("Loi khi xoa: " & ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ' ════════════════════
    '  HAM TIEN ICH
    ' ════════════════════
    Private Sub Send(client As TcpClient, message As String)
        Try
            Dim data = Encoding.UTF8.GetBytes(message)
            client.GetStream().Write(data, 0, data.Length)
        Catch : End Try
    End Sub

    Private Sub SetStatus(userID As Integer, status As String)
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Using cmd As New SqlCommand("sp_UpdateStatus", conn)
                    cmd.CommandType = CommandType.StoredProcedure
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    cmd.Parameters.AddWithValue("@Status", status)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch : End Try
    End Sub

    Private Sub AppendLog(msg As String)
        If txtLog.InvokeRequired Then
            txtLog.Invoke(New Action(Sub() AppendLog(msg)))
        Else
            txtLog.AppendText("[" & DateTime.Now.ToString("HH:mm:ss") & "] " & msg & Environment.NewLine)
            txtLog.ScrollToCaret()
        End If
    End Sub

    Private Sub RefreshUserGrid()
        If dgvUsers.InvokeRequired Then
            dgvUsers.Invoke(New Action(Sub() RefreshUserGrid()))
        Else
            Try
                Using conn As New SqlConnection(connStr)
                    conn.Open()
                    Dim sql = "SELECT UserID AS 'ID', Username AS 'Ten DN', FullName AS 'Ho ten', " &
                              "Email, Phone AS 'DT', Status AS 'Trang thai', " &
                              "CASE IsAdmin WHEN 1 THEN 'Admin' ELSE 'User' END AS 'Quyen' " &
                              "FROM Users WHERE IsActive = 1 ORDER BY UserID"
                    Dim da As New SqlDataAdapter(sql, conn)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    dgvUsers.DataSource = dt
                End Using
            Catch ex As Exception
                AppendLog("Loi tai DS: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub UpdateCount()
        If lblOnlineCount.InvokeRequired Then
            lblOnlineCount.Invoke(New Action(Sub() UpdateCount()))
        Else
            lblOnlineCount.Text = clients.Count.ToString()
        End If
    End Sub

    Private Sub frmServer_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        isRunning = False
        Try
            If server IsNot Nothing Then server.Stop()
        Catch
        End Try
    End Sub

End Class

' ════════════════════════════════════════
'  FORM SUA USER
' ════════════════════════════════════════
Public Class frmEditUser
    Inherits Form

    Public NewFullName As String = ""
    Public NewEmail As String = ""
    Public NewPhone As String = ""

    Private _fn As New TextBox()
    Private _em As New TextBox()
    Private _ph As New TextBox()

    Public Sub New(uid As Integer, fullName As String, email As String, phone As String)
        Me.Text = "Sua thong tin - User ID: " & uid
        Me.Size = New Size(360, 280)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.BackColor = Color.FromArgb(36, 52, 71)
        Me.Font = New Font("Segoe UI", 10)

        Dim lbl1 As New Label()
        lbl1.Text = "Ho ten:"
        lbl1.ForeColor = Color.FromArgb(160, 180, 200)
        lbl1.Location = New Point(20, 14)
        lbl1.AutoSize = True
        Controls.Add(lbl1)

        _fn = New TextBox()
        _fn.Text = If(fullName, "")
        _fn.Location = New Point(20, 36)
        _fn.Size = New Size(300, 28)
        _fn.BackColor = Color.FromArgb(26, 35, 50)
        _fn.ForeColor = Color.White
        _fn.BorderStyle = BorderStyle.FixedSingle
        Controls.Add(_fn)

        Dim lbl2 As New Label()
        lbl2.Text = "Email:"
        lbl2.ForeColor = Color.FromArgb(160, 180, 200)
        lbl2.Location = New Point(20, 76)
        lbl2.AutoSize = True
        Controls.Add(lbl2)

        _em = New TextBox()
        _em.Text = If(email, "")
        _em.Location = New Point(20, 98)
        _em.Size = New Size(300, 28)
        _em.BackColor = Color.FromArgb(26, 35, 50)
        _em.ForeColor = Color.White
        _em.BorderStyle = BorderStyle.FixedSingle
        Controls.Add(_em)

        Dim lbl3 As New Label()
        lbl3.Text = "Dien thoai:"
        lbl3.ForeColor = Color.FromArgb(160, 180, 200)
        lbl3.Location = New Point(20, 138)
        lbl3.AutoSize = True
        Controls.Add(lbl3)

        _ph = New TextBox()
        _ph.Text = If(phone, "")
        _ph.Location = New Point(20, 160)
        _ph.Size = New Size(300, 28)
        _ph.BackColor = Color.FromArgb(26, 35, 50)
        _ph.ForeColor = Color.White
        _ph.BorderStyle = BorderStyle.FixedSingle
        Controls.Add(_ph)

        Dim btnOK As New Button()
        btnOK.Text = "Luu"
        btnOK.Location = New Point(20, 206)
        btnOK.Size = New Size(140, 36)
        btnOK.BackColor = Color.FromArgb(0, 132, 255)
        btnOK.ForeColor = Color.White
        btnOK.FlatStyle = FlatStyle.Flat
        btnOK.FlatAppearance.BorderSize = 0
        btnOK.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnOK.DialogResult = DialogResult.OK
        btnOK.Cursor = Cursors.Hand
        AddHandler btnOK.Click, Sub(s, ev)
                                    NewFullName = _fn.Text.Trim()
                                    NewEmail = _em.Text.Trim()
                                    NewPhone = _ph.Text.Trim()
                                End Sub
        Controls.Add(btnOK)

        Dim btnCancel As New Button()
        btnCancel.Text = "Huy"
        btnCancel.Location = New Point(170, 206)
        btnCancel.Size = New Size(150, 36)
        btnCancel.BackColor = Color.FromArgb(42, 63, 92)
        btnCancel.ForeColor = Color.FromArgb(160, 180, 200)
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.FlatAppearance.BorderSize = 0
        btnCancel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnCancel.DialogResult = DialogResult.Cancel
        btnCancel.Cursor = Cursors.Hand
        Controls.Add(btnCancel)

        Me.AcceptButton = btnOK
        Me.CancelButton = btnCancel
    End Sub
End Class