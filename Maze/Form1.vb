Imports System.Drawing.Drawing2D
Imports Guna.UI2.WinForms
Imports System.IO

Public Class Form1
    Private start_point As Point
    Private walls As List(Of Label)
    Private C1Direction As Integer = 5
    Private C2Direction As Integer = 5
    Private C3Direction As Integer = 5
    Private C4Direction As Integer = 5
    Private C5Direction As Integer = 5
    Private C6Direction As Integer = 10
    Private C7Direction As Integer = 5
    Private C8Direction As Integer = 5
    Private C9Direction As Integer = 27
    Private C10Direction As Integer = 15
    Private C11Direction As Integer = 8
    Private C12Direction As Integer = 5
    Private C13Direction As Integer = 5
    Private C14Direction As Integer = 5
    Private C15Direction As Integer = 10
    Private C16Direction As Integer = 7
    Private C17Direction As Integer = 2
    Private C18Direction As Integer = 5
    Private C19Direction As Integer = 2
    Private Label59Direction As Integer = 10
    Private Label48Direction As Integer = 1
    Private Label50Direction As Integer = 1
    Private WithEvents Timer1 As New Timer
    Private reset_bool As Boolean = False
    Private last_CP As Point
    Private stopwatch_time As Integer = 0
    Private WithEvents Timer2 As New Timer
    Private blink_count As Integer = 0
    Private WithEvents BlinkTimer As New Timer
    Private WithEvents StartBtnTimer As New Timer
    Private last_cursor_pos As Point
    Private last_cursor_time As DateTime
    Private last_wall_time As DateTime
    Private rand As New Random()
    Private start_time As DateTime
    Private log_file As String = "C:\Users\LENOVO\OneDrive\Documents\game_times.txt"

    Protected Overrides Sub OnShown(e As EventArgs)
        MyBase.OnShown(e)
        Me.Opacity = 0
        Dim fade_timer As New Timer With {.Interval = 1}
        AddHandler fade_timer.Tick,
            Sub()
                If Me.Opacity < 1 Then
                    Me.Opacity += 0.08
                Else
                    fade_timer.Stop()
                End If
            End Sub
        fade_timer.Start()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        StartBtn.Cursor = Cursors.Hand
        start_point = StartBox.Location
        last_CP = start_point
        Label77.Text = ""
        Label80.Visible = False

        walls = New List(Of Label) From {
            Label1, Label2, Label3, Label4, Label5, Label6, Label7, Label8, Label9, Label10,
            Label11, Label12, Label13, Label14, Label15, Label16, Label17, Label18, Label19, Label20,
            Label21, Label22, Label23, Label24, Label25, Label26, Label27, Label28, Label29, Label30,
            Label31, Label32, Label33, Label34, Label35, Label36, Label37, Label38, Label39, Label40,
            Label41, Label42, Label43, Label44, Label45, Label46, Label47, Label48, Label49, Label50,
            Label51, Label52, Label53, Label54, Label55, Label56, Label57, Label58, Label59, Label60,
            Label61, Label62, Label63, Label64, Label65, Label66, Label67, Label68, Label69, Label70,
            Label71
        }

        For Each wall As Label In walls
            wall.Visible = False
        Next

        For Each red_block As Label In New Label() {C1, C2, C3, C4, C5, C6, C7, C8, C9, C10, C11, C12, C13, C14, C15, C16, C17, C18, C19}
            red_block.Visible = False
        Next

        For Each checkpoint As PictureBox In New PictureBox() {CP1, CP2, CP3, CP4, CP5}
            checkpoint.Visible = False
            AddHandler checkpoint.MouseEnter, AddressOf Checkpoint_MouseEnter
        Next

        MazePanel.Visible = False
        FinishIcon.Visible = False
        Panel1.Visible = False
        TimeLbl.Text = "00.00.0"

        Timer1.Interval = 50
        Timer2.Interval = 100

        MinzButton.FlatAppearance.BorderSize = 0
        MinzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MinzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        CloseButton.FlatAppearance.BorderSize = 0
        CloseButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        CloseButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        MaxzButton.FlatAppearance.BorderSize = 0
        MaxzButton.FlatAppearance.MouseOverBackColor = Color.Transparent
        MaxzButton.FlatAppearance.MouseDownBackColor = Color.Transparent

        AddHandler MinzButton.MouseEnter, AddressOf IconButtonMinimize_MouseEnter
        AddHandler MinzButton.MouseLeave, AddressOf IconButtonMinimize_MouseLeave
        AddHandler MinzButton.MouseDown, AddressOf IconButtonMinimize_MouseDown
        AddHandler MinzButton.MouseUp, AddressOf IconButtonMinimize_MouseUp
        AddHandler CloseButton.MouseEnter, AddressOf IconButtonClose_MouseEnter
        AddHandler CloseButton.MouseLeave, AddressOf IconButtonClose_MouseLeave
        AddHandler CloseButton.MouseDown, AddressOf IconButtonClose_MouseDown
        AddHandler CloseButton.MouseUp, AddressOf IconButtonClose_MouseUp
        AddHandler MinzButton.Click, AddressOf IconButtonMinimize_Click
        AddHandler CloseButton.Click, AddressOf IconButtonClose_Click
        AddHandler MaxzButton.MouseEnter, AddressOf IconButtonMaximize_MouseEnter
        AddHandler MaxzButton.MouseLeave, AddressOf IconButtonMaximize_MouseLeave
        AddHandler MaxzButton.MouseDown, AddressOf IconButtonMaximize_MouseDown
        AddHandler MaxzButton.MouseUp, AddressOf IconButtonMaximize_MouseUp
        AddHandler MaxzButton.Click, AddressOf IconButtonMaximize_Click
    End Sub

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim rect As New Rectangle(0, 0, Me.Width, Me.Height * 2)
        Dim blend As New ColorBlend()
        blend.Colors = {
            Color.FromArgb(40, 40, 40),
            Color.FromArgb(70, 70, 70),
            Color.FromArgb(100, 100, 100),
            Color.FromArgb(80, 100, 80),
            Color.FromArgb(50, 80, 50)
        }
        blend.Positions = {0.0F, 0.35F, 0.65F, 0.85F, 1.0F}
        Dim brush As New LinearGradientBrush(rect, Color.Gray, Color.LightGray, LinearGradientMode.Vertical)
        brush.InterpolationColors = blend
        e.Graphics.FillRectangle(brush, New Rectangle(0, 0, Me.Width, Me.Height))
    End Sub

    Private Sub StartBtn_Click(sender As Object, e As EventArgs) Handles StartBtn.Click
        StartBtn.Enabled = False
        Panel1.Visible = True
        Label80.Visible = True
        Label80.Text = ""

        For Each wall As Label In walls
            wall.Visible = True
            AddHandler wall.MouseEnter, AddressOf Wall_MouseEnter
        Next

        For Each red_block As Label In New Label() {C1, C2, C3, C4, C5, C6, C7, C8, C9, C10, C11, C12, C13, C14, C15, C16, C17, C18, C19}
            red_block.Visible = True
            AddHandler red_block.MouseEnter, AddressOf red_block_MouseEnter
        Next

        For Each checkpoint As PictureBox In New PictureBox() {CP1, CP2, CP3, CP4, CP5}
            checkpoint.Visible = True
        Next

        AddHandler FinishIcon.MouseEnter, AddressOf Finish_MouseEnter

        MazePanel.Visible = True
        FinishIcon.Visible = True
        stopwatch_time = 0
        TimeLbl.Visible = True
        TimeLbl.Text = "00.00.0"
        Timer1.Start()
        Timer2.Start()
        start_time = DateTime.Now
        Cursor.Position = StartBox.Parent.PointToScreen(StartBox.Location)
        last_CP = StartBox.Location
        Label77.Text = ""
        Label79.Text = "Capai garis akhir secepat mungkin!"

        AddHandler Me.MouseMove, AddressOf OutsideMaze

        StartReset()
    End Sub

    Private Sub Finish_MouseEnter(sender As Object, e As EventArgs)
        RemoveHandler Me.MouseMove, AddressOf OutsideMaze
        Label77.Visible = False
        Timer1.Stop()
        Timer2.Stop()
        MazePanel.Visible = False
        FinishIcon.Visible = False
        Label79.Text = "GG Gaming!"
        Label80.Visible = False
        Panel1.Visible = False

        For Each wall As Label In walls
            wall.Visible = False
        Next

        For Each red_block As Label In New Label() {C1, C2, C3, C4, C5, C6, C7, C8, C9, C10, C11, C12, C13, C14, C15, C16}
            red_block.Visible = False
        Next

        For Each checkpoint As PictureBox In New PictureBox() {CP1, CP2, CP3, CP4, CP5}
            checkpoint.Visible = False
        Next

        Dim end_time As DateTime = DateTime.Now
        Dim duration As Double = stopwatch_time / 10.0
        Dim log_entry As String = $"Start: {start_time:HH:mm:ss}, End: {DateTime.Now:HH:mm:ss}, Duration: {duration} seconds"

        Try
            File.AppendAllText(log_file, log_entry & Environment.NewLine)
        Catch ex As Exception
            MessageBox.Show("Error saving", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        StartBtn.Enabled = True
        StartBtn.Text = "Main Lagi"
    End Sub

    Private Sub StartReset()
        last_wall_time = DateTime.Now
        Cursor.Position = StartBox.Parent.PointToScreen(last_CP)
    End Sub

    Private Sub StartReset(isWall As Boolean)
        last_wall_time = DateTime.Now
        Cursor.Position = StartBox.Parent.PointToScreen(last_CP)

        Dim wall_jokes As String() = {
            "Awokawok nabrak bang 😂",
            "Mata mana mata? 🤣",
            "Santai bang, jangan gas pol 😆",
            "Waduh, mental baja nih 😝",
            "Liat jalan dong bos 😂"
        }

        Dim block_jokes As String() = {
            "Waduh, kena blok merah 😱",
            "Auto kena trap bro 😆",
            "Reflek level 1 detected 🤣",
            "Hati-hati dong, ada jebakan! 😜",
            "Ups, terperangkap! 🤭"
        }

        If isWall Then
            Label80.Text = wall_jokes(rand.Next(wall_jokes.Length))
        Else
            Label80.Text = block_jokes(rand.Next(block_jokes.Length))
        End If

        Label80.Visible = True
    End Sub

    Private Sub Wall_MouseEnter(sender As Object, e As EventArgs)
        StartReset(True)
    End Sub

    Private Sub red_block_MouseEnter(sender As Object, e As EventArgs)
        StartReset(False)
    End Sub

    Private Sub OutsideMaze(sender As Object, e As EventArgs)
        Dim cursor_pos As Point = Cursor.Position
        Dim maze_bounds As Rectangle = MazePanel.RectangleToScreen(MazePanel.ClientRectangle)
        Dim distance As Double = Math.Sqrt((cursor_pos.X - last_cursor_pos.X) ^ 2 + (cursor_pos.Y - last_cursor_pos.Y) ^ 2)
        Dim time_elapse As Double = (DateTime.Now - last_cursor_time).TotalMilliseconds

        If Not maze_bounds.Contains(cursor_pos) OrElse (time_elapse > 0 AndAlso distance / time_elapse > 2) Then
            StartReset()
        End If

        last_cursor_pos = cursor_pos
        last_cursor_time = DateTime.Now
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Dim cursor_point As Point = MazePanel.PointToClient(Cursor.Position)

        For Each red_block As Label In New Label() {C1, C2, C3, C4, C5, C6, C7, C8, C9, C10, C11, C12, C13, C14, C15, C16}
            If red_block.Bounds.Contains(cursor_point) Then
                StartReset()
                Exit Sub
            End If
        Next

        MoveY(C1, C1Direction, Label8.Bottom, Label5.Top)
        MoveY(C2, C2Direction, Label2.Bottom, Label6.Top)
        MoveY(C3, C3Direction, Label47.Bottom, Label12.Top)
        MoveX(C4, C4Direction, Label1.Right, Label4.Left)
        MoveY(C5, C5Direction, Label10.Top, Label18.Top)
        MoveX(C6, C6Direction, Label22.Right, Label39.Left)
        MoveX(C7, C7Direction, Label32.Right, Label69.Left)
        MoveY(C8, C8Direction, Label53.Bottom, Label12.Top)
        MoveX(C9, C9Direction, Label44.Right, Label55.Left)
        MoveY(C10, C10Direction, Label8.Bottom, Label53.Top)
        MoveY(C11, C11Direction, Label65.Bottom, Label40.Top)
        MoveX(C12, C12Direction, Label67.Right, Label64.Left)
        MoveY(C13, C13Direction, Label47.Bottom, Label12.Top)
        MoveY(C14, C14Direction, Label47.Bottom, Label12.Top)
        MoveX(C15, C15Direction, Label25.Right, Label34.Left)
        MoveX(C16, C16Direction, Label51.Right, Label63.Left)
        MoveY(C17, C17Direction, Label71.Bottom, Label40.Top)
        MoveX(C18, C18Direction, Label67.Right, Label64.Left)
        MoveX(C19, C19Direction, Label52.Right, Label55.Left)
        MoveX(Label59, Label59Direction, Label51.Right, Label63.Left)
        MoveY(Label48, Label48Direction, Label47.Bottom, Label12.Top)
        MoveY(Label50, Label50Direction, Label47.Bottom, Label12.Top)

        If C1.Bounds.Contains(cursor_point) OrElse
           C2.Bounds.Contains(cursor_point) OrElse
           C3.Bounds.Contains(cursor_point) OrElse
           C4.Bounds.Contains(cursor_point) OrElse
           C5.Bounds.Contains(cursor_point) OrElse
           C6.Bounds.Contains(cursor_point) OrElse
           C7.Bounds.Contains(cursor_point) OrElse
           C8.Bounds.Contains(cursor_point) OrElse
           C9.Bounds.Contains(cursor_point) OrElse
           C10.Bounds.Contains(cursor_point) OrElse
           C11.Bounds.Contains(cursor_point) OrElse
           C12.Bounds.Contains(cursor_point) OrElse
           C13.Bounds.Contains(cursor_point) OrElse
           C14.Bounds.Contains(cursor_point) OrElse
           C15.Bounds.Contains(cursor_point) OrElse
           C16.Bounds.Contains(cursor_point) OrElse
           C17.Bounds.Contains(cursor_point) OrElse
           C18.Bounds.Contains(cursor_point) OrElse
           C19.Bounds.Contains(cursor_point) Then
            StartReset()
        End If

        If Not MazePanel.Visible Then Exit Sub
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        stopwatch_time += 1
        Dim minutes As Integer = stopwatch_time \ 600
        Dim seconds As Integer = (stopwatch_time \ 10) Mod 60
        Dim deciseconds As Integer = stopwatch_time Mod 10
        TimeLbl.Text = $"{minutes:00}.{seconds:00}.{deciseconds}"
    End Sub

    Private Sub MoveX(ByRef block As Label, ByRef direction As Integer, ByVal left_limit As Integer, ByVal right_limit As Integer)
        block.Left += direction

        If block.Left <= left_limit Then
            block.Left = left_limit
            direction = -direction
        ElseIf block.Right >= right_limit Then
            block.Left = right_limit - block.Width
            direction = -direction
        End If
    End Sub

    Private Sub MoveY(ByRef block As Label, ByRef direction As Integer, ByVal top_limit As Integer, ByVal bottom_limit As Integer)
        block.Top += direction

        If block.Top <= top_limit Then
            block.Top = top_limit
            direction = -direction
        ElseIf block.Bottom >= bottom_limit Then
            block.Top = bottom_limit - block.Height
            direction = -direction
        End If
    End Sub

    Private Sub Checkpoint_MouseEnter(sender As Object, e As EventArgs)
        Dim timeSinceLastWall As Double = (DateTime.Now - last_wall_time).TotalMilliseconds

        If timeSinceLastWall < 500 Then
            StartReset()
            Exit Sub
        End If

        last_CP = CType(sender, PictureBox).Location
        Dim cp_num As String = CType(sender, PictureBox).Name.Replace("CP", "")
        Label77.Text = $"Checkpoint {cp_num} Dicapai!"

        blink_count = 0
        BlinkTimer.Interval = 300
        BlinkTimer.Start()
    End Sub

    Private Sub BlinkTimer_Tick(sender As Object, e As EventArgs) Handles BlinkTimer.Tick
        Label77.Visible = Not Label77.Visible
        blink_count += 1

        If blink_count >= 6 Then
            BlinkTimer.Stop()
            Label77.Visible = True
        End If
    End Sub

    Private Sub IconButtonMinimize_Click(sender As Object, e As EventArgs)
        Me.WindowState = FormWindowState.Minimized
    End Sub

    Private Sub IconButtonClose_Click(sender As Object, e As EventArgs)
        Application.Exit()
    End Sub

    Private Sub IconButtonMinimize_MouseEnter(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.LightGreen
    End Sub

    Private Sub IconButtonMinimize_MouseLeave(sender As Object, e As EventArgs)
        MinzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMinimize_MouseDown(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.DarkGreen
    End Sub

    Private Sub IconButtonMinimize_MouseUp(sender As Object, e As MouseEventArgs)
        MinzButton.IconColor = Color.Green
    End Sub

    Private Sub IconButtonClose_MouseEnter(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonClose_MouseLeave(sender As Object, e As EventArgs)
        CloseButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonClose_MouseDown(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.DarkRed
    End Sub

    Private Sub IconButtonClose_MouseUp(sender As Object, e As MouseEventArgs)
        CloseButton.IconColor = Color.Red
    End Sub

    Private Sub IconButtonMaximize_MouseEnter(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.LightBlue
    End Sub

    Private Sub IconButtonMaximize_MouseLeave(sender As Object, e As EventArgs)
        MaxzButton.IconColor = Color.White
    End Sub

    Private Sub IconButtonMaximize_MouseDown(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.DarkBlue
    End Sub

    Private Sub IconButtonMaximize_MouseUp(sender As Object, e As MouseEventArgs)
        MaxzButton.IconColor = Color.Blue
    End Sub

    Private Sub IconButtonMaximize_Click(sender As Object, e As EventArgs)
        If Me.WindowState = FormWindowState.Normal Then
            Me.WindowState = FormWindowState.Maximized
            MaxzButton.IconColor = Color.DarkBlue
        Else
            Me.WindowState = FormWindowState.Normal
            MaxzButton.IconColor = Color.Blue
        End If
    End Sub


End Class