Imports System.Drawing.Drawing2D
Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmPlant.Show()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetRoundedButton(Button1, 20)
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub


    Private Sub SetRoundedButton(ByVal btn As Button, ByVal radius As Integer)
        ' Убираем стандартные границы, чтобы они не портили вид
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0

        ' Создаем путь для рисования
        Dim path As New GraphicsPath()
        Dim rect As New Rectangle(0, 0, btn.Width, btn.Height)

        ' Рисуем четыре дуги по углам
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90)
        path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90)
        path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90)
        path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90)
        path.CloseAllFigures()

        ' Применяем полученную форму к кнопке
        btn.Region = New Region(path)
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Button1_Paint(sender As Object, e As PaintEventArgs) Handles Button1.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button2_Paint(sender As Object, e As PaintEventArgs) Handles Button2.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button3_Paint(sender As Object, e As PaintEventArgs) Handles Button3.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button4_Paint(sender As Object, e As PaintEventArgs) Handles Button4.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button5_Paint(sender As Object, e As PaintEventArgs) Handles Button5.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button6_Paint(sender As Object, e As PaintEventArgs) Handles Button6.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button7_Paint(sender As Object, e As PaintEventArgs) Handles Button7.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button8_Paint(sender As Object, e As PaintEventArgs) Handles Button8.Paint
        Dim myPen As New Pen(Color.Gray, 3)

        ' Включаем сглаживание
        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        ' Описываем геометрическую фигуру (закругленный прямоугольник)
        Dim path As New Drawing2D.GraphicsPath()
        Dim r As Integer = 20 ' Радиус закругления
        Dim rect As New Rectangle(1, 1, sender.Width - 3, sender.Height - 3)

        path.AddArc(rect.X, rect.Y, r, r, 180, 90)
        path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90)
        path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90)
        path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90)
        path.CloseFigure()

        ' Рисуем эту линию (Border)
        e.Graphics.DrawPath(myPen, path)

        ' Важно: обрезаем саму кнопку по этому же контуру, чтобы фон не вылезал
        sender.Region = New Region(path)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        frmGreenHouse.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        frmWorkers.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        frmSpecies.Show()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        frmAgents.Show()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        operation1.Show()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        operation2.Show()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        operation3.Show()
    End Sub
End Class
