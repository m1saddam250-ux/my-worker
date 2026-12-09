Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Public Class MainForm
    Inherits Form

    Private ReadOnly cs As String = ConfigurationManager.ConnectionStrings("IdentityDb").ConnectionString
    Private ReadOnly fields As New Dictionary(Of String, TextBox)(StringComparer.OrdinalIgnoreCase)
    Private cboGender As ComboBox
    Private cboBlood As ComboBox
    Private pic As PictureBox
    Private cardPreview As Panel
    Private grid As DataGridView
    Private txtSearch As TextBox
    Private btnPrintSave As Button
    Private btnNew As Button
    Private printDoc As PrintDocument
    Private photoBytes As Byte() = Nothing
    Private awaitingSave As Boolean = False
    Private currentCardId As Integer = 0

    Private ReadOnly navy As Color = Color.FromArgb(18, 55, 96)
    Private ReadOnly blue As Color = Color.FromArgb(32, 105, 170)
    Private ReadOnly teal As Color = Color.FromArgb(15, 139, 141)

    Public Sub New()
        Me.Text = "نظام إدارة بطاقات التعريف التجريبية"
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(1280, 900)
        Me.MinimumSize = New Size(1100, 780)
        Me.Font = New Font("Tahoma", 10.0F, FontStyle.Regular)
        Me.RightToLeft = RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.BackColor = Color.FromArgb(238, 244, 250)

        BuildInterface()
        printDoc = New PrintDocument()
        printDoc.DefaultPageSettings.Landscape = True
        AddHandler printDoc.PrintPage, AddressOf PrintCardPage
        AddHandler Me.Load, AddressOf MainForm_Load
    End Sub

    Private Sub BuildInterface()
        Dim header As New Panel With {.Dock = DockStyle.Top, .Height = 72, .BackColor = navy}
        Dim title As New Label With {.Dock = DockStyle.Fill, .Text = "نظام إدارة بطاقات التعريف التجريبية", .ForeColor = Color.White, .Font = New Font("Tahoma", 20, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter}
        header.Controls.Add(title)
        Me.Controls.Add(header)

        Dim root As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 3, .Padding = New Padding(12)}
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 48))
        root.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 52))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 57))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 70))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 43))
        Me.Controls.Add(root)
        header.BringToFront()

        Dim inputPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(12)}
        Dim previewPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(12)}
        root.Controls.Add(inputPanel, 0, 0)
        root.Controls.Add(previewPanel, 1, 0)

        Dim inputTitle As New Label With {.Dock = DockStyle.Top, .Height = 42, .Text = "بيانات الشخص", .BackColor = blue, .ForeColor = Color.White, .Font = New Font("Tahoma", 14, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter}
        inputPanel.Controls.Add(inputTitle)

        Dim form As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 10, .Padding = New Padding(8, 52, 8, 4)}
        form.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35))
        form.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 65))
        For i As Integer = 0 To 9
            form.RowStyles.Add(New RowStyle(SizeType.Percent, 10))
        Next
        inputPanel.Controls.Add(form)

        AddField(form, 0, "رقم السجل", "RecordNumber")
        AddField(form, 1, "الاسم الأول", "FirstName")
        AddField(form, 2, "اسم الأب", "FatherName")
        AddField(form, 3, "اسم الجد", "GrandfatherName")
        AddField(form, 4, "اللقب", "Surname")
        AddField(form, 5, "تاريخ الميلاد (yyyy-MM-dd)", "BirthDate")
        AddField(form, 6, "مكان الميلاد", "BirthPlace")
        AddCombo(form, 7, "الجنس", True)
        AddCombo(form, 8, "فصيلة الدم", False)
        AddField(form, 9, "تاريخ الإصدار (yyyy-MM-dd)", "IssueDate")

        Dim photoPanel As New Panel With {.Dock = DockStyle.Left, .Width = 190, .Padding = New Padding(4)}
        pic = New PictureBox With {.Dock = DockStyle.Top, .Height = 190, .BorderStyle = BorderStyle.FixedSingle, .SizeMode = PictureBoxSizeMode.Zoom, .BackColor = Color.FromArgb(242, 246, 250)}
        Dim btnPhoto As New Button With {.Dock = DockStyle.Top, .Height = 42, .Text = "اختيار صورة", .BackColor = blue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
        AddHandler btnPhoto.Click, AddressOf ChoosePhoto
        photoPanel.Controls.Add(btnPhoto)
        photoPanel.Controls.Add(pic)
        inputPanel.Controls.Add(photoPanel)

        ' Issue place is placed below the form to keep the form compact.
        Dim issuePlaceLabel As New Label With {.Text = "مكان الإصدار", .Dock = DockStyle.Bottom, .Height = 25, .TextAlign = ContentAlignment.MiddleRight}
        Dim issuePlace As New TextBox With {.Dock = DockStyle.Bottom, .Height = 28, .Name = "IssuePlace"}
        fields("IssuePlace") = issuePlace
        inputPanel.Controls.Add(issuePlace)
        inputPanel.Controls.Add(issuePlaceLabel)

        Dim previewTitle As New Label With {.Dock = DockStyle.Top, .Height = 42, .Text = "معاينة البطاقة", .BackColor = blue, .ForeColor = Color.White, .Font = New Font("Tahoma", 14, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter}
        previewPanel.Controls.Add(previewTitle)
        cardPreview = New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Margin = New Padding(8)}
        AddHandler cardPreview.Paint, AddressOf DrawCardPreview
        previewPanel.Controls.Add(cardPreview)

        Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .Padding = New Padding(8)}
        root.Controls.Add(actions, 0, 1)
        root.SetColumnSpan(actions, 2)
        btnPrintSave = MakeButton("طباعة", Color.FromArgb(29, 145, 65), 150)
        btnNew = MakeButton("جديد", Color.FromArgb(190, 45, 45), 120)
        Dim btnSearch As Button = MakeButton("بحث", blue, 110)
        Dim btnAll As Button = MakeButton("عرض السجلات", teal, 150)
        actions.Controls.Add(btnPrintSave)
        actions.Controls.Add(btnNew)
        actions.Controls.Add(btnSearch)
        actions.Controls.Add(btnAll)
        AddHandler btnPrintSave.Click, AddressOf PrintOrSave
        AddHandler btnNew.Click, AddressOf ClearForm
        AddHandler btnSearch.Click, AddressOf SearchRecords
        AddHandler btnAll.Click, AddressOf LoadRecords

        Dim dbPanel As New Panel With {.Dock = DockStyle.Fill, .BackColor = Color.White, .Padding = New Padding(8)}
        root.Controls.Add(dbPanel, 0, 2)
        root.SetColumnSpan(dbPanel, 2)
        Dim searchBar As New Panel With {.Dock = DockStyle.Top, .Height = 42}
        txtSearch = New TextBox With {.Dock = DockStyle.Right, .Width = 300, .Text = ""}
        searchBar.Controls.Add(txtSearch)
        Dim dbTitle As New Label With {.Dock = DockStyle.Fill, .Text = "قاعدة البيانات — السجلات المحفوظة", .BackColor = navy, .ForeColor = Color.White, .Font = New Font("Tahoma", 12, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleCenter}
        searchBar.Controls.Add(dbTitle)
        dbPanel.Controls.Add(searchBar)
        searchBar.BringToFront()
        grid = New DataGridView With {.Dock = DockStyle.Fill, .ReadOnly = True, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False, .SelectionMode = DataGridViewSelectionMode.FullRowSelect, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .RightToLeft = RightToLeft.Yes, .BackgroundColor = Color.White}
        dbPanel.Controls.Add(grid)
        AddHandler grid.CellDoubleClick, AddressOf Grid_CellDoubleClick
    End Sub

    Private Function MakeButton(caption As String, color As Color, width As Integer) As Button
        Return New Button With {.Text = caption, .Width = width, .Height = 46, .BackColor = color, .ForeColor = Color.White, .Font = New Font("Tahoma", 11, FontStyle.Bold), .FlatStyle = FlatStyle.Flat, .Margin = New Padding(8)}
    End Function

    Private Sub AddField(host As TableLayoutPanel, row As Integer, caption As String, key As String)
        Dim lbl As New Label With {.Text = caption, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleRight, .Font = New Font("Tahoma", 9, FontStyle.Bold)}
        Dim txt As New TextBox With {.Dock = DockStyle.Fill, .Name = key, .TextAlign = HorizontalAlignment.Right}
        fields(key) = txt
        host.Controls.Add(lbl, 0, row)
        host.Controls.Add(txt, 1, row)
        AddHandler txt.TextChanged, AddressOf InputChanged
    End Sub

    Private Sub AddCombo(host As TableLayoutPanel, row As Integer, caption As String, isGender As Boolean)
        Dim lbl As New Label With {.Text = caption, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleRight, .Font = New Font("Tahoma", 9, FontStyle.Bold)}
        Dim cbo As New ComboBox With {.Dock = DockStyle.Fill, .DropDownStyle = ComboBoxStyle.DropDownList}
        If isGender Then
            cbo.Items.AddRange(New Object() {"ذكر", "أنثى"})
            cboGender = cbo
        Else
            cbo.Items.AddRange(New Object() {"A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"})
            cboBlood = cbo
        End If
        host.Controls.Add(lbl, 0, row)
        host.Controls.Add(cbo, 1, row)
        AddHandler cbo.SelectedIndexChanged, AddressOf InputChanged
    End Sub

    Private Sub MainForm_Load(sender As Object, e As EventArgs)
        Try
            LoadRecords(Nothing, EventArgs.Empty)
        Catch ex As Exception
            MessageBox.Show("تعذر الاتصال بقاعدة البيانات. نفّذ ملف SQL أولاً ثم راجع إعداد الاتصال." & Environment.NewLine & ex.Message, "اتصال SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub InputChanged(sender As Object, e As EventArgs)
        If cardPreview IsNot Nothing Then cardPreview.Invalidate()
    End Sub

    Private Sub ChoosePhoto(sender As Object, e As EventArgs)
        Using dlg As New OpenFileDialog()
            dlg.Title = "اختر صورة شخصية"
            dlg.Filter = "ملفات الصور|*.jpg;*.jpeg;*.png;*.bmp"
            If dlg.ShowDialog() = DialogResult.OK Then
                photoBytes = File.ReadAllBytes(dlg.FileName)
                Using ms As New MemoryStream(photoBytes)
                    Using temp As Image = Image.FromStream(ms)
                        If pic.Image IsNot Nothing Then pic.Image.Dispose()
                        pic.Image = New Bitmap(temp)
                    End Using
                End Using
                cardPreview.Invalidate()
            End If
        End Using
    End Sub

    Private Function Value(key As String) As String
        If fields.ContainsKey(key) Then Return fields(key).Text.Trim()
        Return String.Empty
    End Function

    Private Function IsValid() As Boolean
        Dim requiredKeys As String() = {"RecordNumber", "FirstName", "FatherName", "Surname"}
        For Each key As String In requiredKeys
            If Value(key) = "" Then
                MessageBox.Show("يرجى تعبئة الحقل: " & key, "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                fields(key).Focus()
                Return False
            End If
        Next
        If cboGender.SelectedIndex < 0 OrElse cboBlood.SelectedIndex < 0 Then
            MessageBox.Show("يرجى تحديد الجنس وفصيلة الدم.", "بيانات ناقصة", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub PrintOrSave(sender As Object, e As EventArgs)
        If Not awaitingSave Then
            If Not IsValid() Then Return
            Using dlg As New PrintDialog()
                dlg.Document = printDoc
                If dlg.ShowDialog() <> DialogResult.OK Then Return
                Try
                    printDoc.Print()
                    awaitingSave = True
                    btnPrintSave.Text = "حفظ"
                    btnPrintSave.BackColor = Color.FromArgb(235, 160, 0)
                    MessageBox.Show("تم إرسال البطاقة للطباعة. اضغط (حفظ) لإضافة السجل إلى قاعدة البيانات.", "تمت الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Catch ex As Exception
                    MessageBox.Show("تعذرت الطباعة: " & ex.Message)
                End Try
            End Using
        Else
            SaveRecord()
        End If
    End Sub

    Private Sub SaveRecord()
        If Not IsValid() Then Return
        Try
            Using cn As New SqlConnection(cs)
                cn.Open()
                Dim sqlText As String = "INSERT INTO dbo.PersonCards(RecordNumber,FirstName,FatherName,GrandfatherName,Surname,BirthDate,BirthPlace,Gender,BloodType,IssueDate,IssuePlace,Photo) " &
                    "VALUES(@RecordNumber,@FirstName,@FatherName,@GrandfatherName,@Surname,@BirthDate,@BirthPlace,@Gender,@BloodType,@IssueDate,@IssuePlace,@Photo)"
                Using cmd As New SqlCommand(sqlText, cn)
                    cmd.Parameters.Add("@RecordNumber", SqlDbType.NVarChar, 40).Value = Value("RecordNumber")
                    cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 80).Value = Value("FirstName")
                    cmd.Parameters.Add("@FatherName", SqlDbType.NVarChar, 80).Value = Value("FatherName")
                    cmd.Parameters.Add("@GrandfatherName", SqlDbType.NVarChar, 80).Value = DbText(Value("GrandfatherName"))
                    cmd.Parameters.Add("@Surname", SqlDbType.NVarChar, 80).Value = Value("Surname")
                    cmd.Parameters.Add("@BirthDate", SqlDbType.Date).Value = DbDate(Value("BirthDate"))
                    cmd.Parameters.Add("@BirthPlace", SqlDbType.NVarChar, 120).Value = DbText(Value("BirthPlace"))
                    cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 10).Value = CStr(cboGender.SelectedItem)
                    cmd.Parameters.Add("@BloodType", SqlDbType.NVarChar, 5).Value = CStr(cboBlood.SelectedItem)
                    cmd.Parameters.Add("@IssueDate", SqlDbType.Date).Value = DbDate(Value("IssueDate"))
                    cmd.Parameters.Add("@IssuePlace", SqlDbType.NVarChar, 120).Value = DbText(Value("IssuePlace"))
                    If photoBytes Is Nothing Then
                        cmd.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = DBNull.Value
                    Else
                        cmd.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = photoBytes
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            awaitingSave = False
            btnPrintSave.Text = "طباعة"
            btnPrintSave.BackColor = Color.FromArgb(29, 145, 65)
            MessageBox.Show("تم حفظ السجل بنجاح في SQL Server.", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadRecords(Nothing, EventArgs.Empty)
            ClearForm(Nothing, EventArgs.Empty)
        Catch ex As SqlException When ex.Number = 2627 OrElse ex.Number = 2601
            MessageBox.Show("رقم السجل موجود مسبقاً. استخدم رقماً مختلفاً أو ابحث عن السجل الموجود.", "تكرار رقم السجل", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("فشل الحفظ: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function DbText(s As String) As Object
        If String.IsNullOrWhiteSpace(s) Then Return DBNull.Value
        Return s
    End Function

    Private Function DbDate(s As String) As Object
        If String.IsNullOrWhiteSpace(s) Then Return DBNull.Value
        Dim d As DateTime
        If DateTime.TryParse(s, d) Then Return d.Date
        Throw New Exception("صيغة التاريخ غير صحيحة. استخدم yyyy-MM-dd.")
    End Function

    Private Sub LoadRecords(sender As Object, e As EventArgs)
        Using cn As New SqlConnection(cs)
            cn.Open()
            Using da As New SqlDataAdapter("SELECT CardId,RecordNumber,FirstName,FatherName,Surname,Gender,BloodType,CreatedAt FROM dbo.PersonCards ORDER BY CardId DESC", cn)
                Dim dt As New DataTable()
                da.Fill(dt)
                grid.DataSource = dt
            End Using
        End Using
    End Sub

    Private Sub SearchRecords(sender As Object, e As EventArgs)
        Using cn As New SqlConnection(cs)
            cn.Open()
            Using cmd As New SqlCommand("SELECT CardId,RecordNumber,FirstName,FatherName,Surname,Gender,BloodType,CreatedAt FROM dbo.PersonCards WHERE RecordNumber LIKE @q OR FirstName LIKE @q OR FatherName LIKE @q OR Surname LIKE @q ORDER BY CardId DESC", cn)
                cmd.Parameters.Add("@q", SqlDbType.NVarChar, 150).Value = "%" & txtSearch.Text.Trim() & "%"
                Using da As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    grid.DataSource = dt
                End Using
            End Using
        End Using
    End Sub

    Private Sub Grid_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        Dim id As Integer = Convert.ToInt32(grid.Rows(e.RowIndex).Cells("CardId").Value)
        LoadRecord(id)
    End Sub

    Private Sub LoadRecord(id As Integer)
        Using cn As New SqlConnection(cs)
            cn.Open()
            Using cmd As New SqlCommand("SELECT * FROM dbo.PersonCards WHERE CardId=@id", cn)
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id
                Using rd As SqlDataReader = cmd.ExecuteReader()
                    If Not rd.Read() Then Return
                    currentCardId = id
                    For Each key As String In fields.Keys
                        If rd(key) IsNot DBNull.Value Then fields(key).Text = Convert.ToString(rd(key))
                    Next
                    cboGender.SelectedItem = If(rd("Gender") Is DBNull.Value, Nothing, Convert.ToString(rd("Gender")))
                    cboBlood.SelectedItem = If(rd("BloodType") Is DBNull.Value, Nothing, Convert.ToString(rd("BloodType")))
                    If rd("Photo") IsNot DBNull.Value Then
                        photoBytes = DirectCast(rd("Photo"), Byte())
                        Using ms As New MemoryStream(photoBytes)
                            If pic.Image IsNot Nothing Then pic.Image.Dispose()
                            pic.Image = New Bitmap(Image.FromStream(ms))
                        End Using
                    Else
                        photoBytes = Nothing
                        pic.Image = Nothing
                    End If
                End Using
            End Using
        End Using
        awaitingSave = False
        btnPrintSave.Text = "طباعة"
        btnPrintSave.BackColor = Color.FromArgb(29, 145, 65)
        cardPreview.Invalidate()
    End Sub

    Private Sub ClearForm(sender As Object, e As EventArgs)
        For Each txt As TextBox In fields.Values
            txt.Clear()
        Next
        cboGender.SelectedIndex = -1
        cboBlood.SelectedIndex = -1
        photoBytes = Nothing
        If pic.Image IsNot Nothing Then
            pic.Image.Dispose()
            pic.Image = Nothing
        End If
        currentCardId = 0
        awaitingSave = False
        btnPrintSave.Text = "طباعة"
        btnPrintSave.BackColor = Color.FromArgb(29, 145, 65)
        cardPreview.Invalidate()
    End Sub

    Private Sub DrawCardPreview(sender As Object, e As PaintEventArgs)
        DrawCard(e.Graphics, New Rectangle(10, 10, Math.Max(300, cardPreview.Width - 20), Math.Max(220, cardPreview.Height - 20)))
    End Sub

    Private Sub DrawCard(g As Graphics, bounds As Rectangle)
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
        Using bg As New SolidBrush(Color.FromArgb(250, 249, 244))
            g.FillRectangle(bg, bounds)
        End Using
        Using pen As New Pen(Color.FromArgb(65, 125, 170), 3)
            g.DrawRectangle(pen, bounds)
        End Using
        Using f As New Font("Tahoma", 13, FontStyle.Bold), br As New SolidBrush(navy)
            g.DrawString("بطاقة تعريف تجريبية", f, br, New Rectangle(bounds.X + 12, bounds.Y + 10, bounds.Width - 24, 30), CenterFormat())
        End Using
        Using f As New Font("Tahoma", 9, FontStyle.Bold), br As New SolidBrush(Color.DarkRed)
            g.DrawString("نموذج غير رسمي — لا يصلح كوثيقة إثبات", f, br, New Rectangle(bounds.X + 12, bounds.Y + 40, bounds.Width - 24, 22), CenterFormat())
        End Using

        Dim photoRect As New Rectangle(bounds.X + 18, bounds.Y + 78, CInt(bounds.Width * 0.27), CInt(bounds.Height * 0.58))
        If pic.Image IsNot Nothing Then
            g.DrawImage(pic.Image, photoRect)
        Else
            Using b As New SolidBrush(Color.LightGray)
                g.FillRectangle(b, photoRect)
            End Using
            Using f As New Font("Tahoma", 10), br As New SolidBrush(Color.DimGray)
                g.DrawString("الصورة", f, br, photoRect, CenterFormat())
            End Using
        End If
        g.DrawRectangle(Pens.SlateGray, photoRect)

        Dim x As Integer = photoRect.Right + 16
        Dim y As Integer = bounds.Y + 82
        Dim lineHeight As Integer = Math.Max(25, CInt(bounds.Height / 8.5))
        Dim values As String() = {
            "رقم السجل: " & Value("RecordNumber"),
            "الاسم: " & String.Join(" ", New String() {Value("FirstName"), Value("FatherName"), Value("GrandfatherName"), Value("Surname")}.Where(Function(s) s <> "")),
            "تاريخ الميلاد: " & Value("BirthDate"),
            "مكان الميلاد: " & Value("BirthPlace"),
            "الجنس: " & If(cboGender.SelectedItem Is Nothing, "", CStr(cboGender.SelectedItem)),
            "فصيلة الدم: " & If(cboBlood.SelectedItem Is Nothing, "", CStr(cboBlood.SelectedItem)),
            "تاريخ الإصدار: " & Value("IssueDate"),
            "مكان الإصدار: " & Value("IssuePlace")
        }
        Using f As New Font("Tahoma", 10, FontStyle.Bold), br As New SolidBrush(Color.Black)
            For Each line As String In values
                g.DrawString(line, f, br, New Rectangle(x, y, bounds.Right - x - 12, lineHeight), New StringFormat With {.Alignment = StringAlignment.Far, .LineAlignment = StringAlignment.Center, .FormatFlags = StringFormatFlags.DirectionRightToLeft})
                y += lineHeight
            Next
        End Using
    End Sub

    Private Function CenterFormat() As StringFormat
        Return New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
    End Function

    Private Sub PrintCardPage(sender As Object, e As PrintPageEventArgs)
        Dim r As New Rectangle(e.MarginBounds.Left, e.MarginBounds.Top, e.MarginBounds.Width, CInt(e.MarginBounds.Height * 0.62))
        DrawCard(e.Graphics, r)
        e.HasMorePages = False
    End Sub
End Class
