Imports System.Data.OleDb

Public Class frmWorkers
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"

    ' 1. СОБЫТИЕ ЗАГРУЗКИ ФОРМЫ (Теперь таблица откроется при запуске!)
    Private Sub frmWorkers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' --- ЗАГРУЗКА ДАННЫХ ---
    Sub LoadData(Optional searchName As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                ' Используем имя таблицы "Рабочий", как в твоем последнем коде
                Dim sql As String = "SELECT * FROM Рабочий"
                If Not String.IsNullOrEmpty(searchName) Then
                    sql &= " WHERE [ФИО] LIKE ?"
                End If

                Dim cmd As New OleDbCommand(sql, conn)
                If Not String.IsNullOrEmpty(searchName) Then
                    cmd.Parameters.AddWithValue("?", "%" & searchName & "%")
                End If

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvEmployees.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Ошибка загрузки: " & ex.Message)
        End Try
    End Sub

    ' --- ДОБАВЛЕНИЕ (Button2) ---
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                Dim sql As String = "INSERT INTO Рабочий ([ФИО], [Должность], [Телефон], [Стаж], [Логин], [Пароль], [Зарплата]) " &
                                    "VALUES (?, ?, ?, ?, ?, ?, ?)"

                Dim cmd As New OleDbCommand(sql, conn)
                cmd.Parameters.AddWithValue("?", TextBox2.Text) ' ФИО
                cmd.Parameters.AddWithValue("?", TextBox8.Text) ' Должность (теперь TextBox8)
                cmd.Parameters.AddWithValue("?", TextBox3.Text) ' Телефон
                cmd.Parameters.AddWithValue("?", Val(TextBox4.Text)) ' Стаж
                cmd.Parameters.AddWithValue("?", TextBox5.Text) ' Логин
                cmd.Parameters.AddWithValue("?", TextBox6.Text) ' Пароль
                cmd.Parameters.AddWithValue("?", Val(TextBox7.Text)) ' Зарплата

                cmd.ExecuteNonQuery()
                MsgBox("Сотрудник успешно добавлен!")
            End Using
            LoadData()
        Catch ex As Exception
            MsgBox("Ошибка добавления: " & ex.Message)
        End Try
    End Sub

    ' --- ОБНОВЛЕНИЕ (Button3) ---
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvEmployees.CurrentRow IsNot Nothing Then
            ' Получаем ID из первой колонки
            Dim empID As Integer = Convert.ToInt32(dgvEmployees.CurrentRow.Cells(0).Value)

            Try
                Using conn As New OleDbConnection(connString)
                    ' Пишем запрос четко по порядку
                    Dim sql As String = "UPDATE Рабочий SET [ФИО]=?, [Должность]=?, [Телефон]=?, [Стаж]=?, [Логин]=?, [Пароль]=?, [Зарплата]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    ' СБРАСЫВАЕМ параметры и добавляем заново строго по порядку
                    cmd.Parameters.Clear()
                    cmd.Parameters.AddWithValue("@p1", TextBox2.Text)
                    cmd.Parameters.AddWithValue("@p2", TextBox8.Text)
                    cmd.Parameters.AddWithValue("@p3", TextBox3.Text)
                    cmd.Parameters.AddWithValue("@p4", Val(TextBox4.Text))
                    cmd.Parameters.AddWithValue("@p5", TextBox5.Text)
                    cmd.Parameters.AddWithValue("@p6", TextBox6.Text)
                    cmd.Parameters.AddWithValue("@p7", Val(TextBox7.Text))
                    cmd.Parameters.AddWithValue("@p8", empID) ' Этот параметр пойдет в WHERE [Код]=?

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MsgBox("Данные успешно изменены!")
                End Using
                LoadData()
            Catch ex As Exception
                MsgBox("Ошибка обновления: " & ex.Message)
            End Try
        End If
    End Sub

    ' --- КЛИК ПО ТАБЛИЦЕ (Заполнение всех полей) ---
    Private Sub dgvEmployees_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmployees.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvEmployees.Rows(e.RowIndex)
            TextBox2.Text = row.Cells("ФИО").Value.ToString()
            TextBox8.Text = row.Cells("Должность").Value.ToString() ' Из базы в TextBox8
            TextBox3.Text = row.Cells("Телефон").Value.ToString()
            TextBox4.Text = row.Cells("Стаж").Value.ToString()
            TextBox5.Text = row.Cells("Логин").Value.ToString()
            TextBox6.Text = row.Cells("Пароль").Value.ToString()
            TextBox7.Text = row.Cells("Зарплата").Value.ToString()
        End If
    End Sub

    ' Кнопка Поиск (Button1)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadData(TextBox1.Text.Trim())
    End Sub

    ' Кнопка Сброс (Button4)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Clear()
        LoadData()
    End Sub

    ' Поиск (Button1) и Сброс (Button4) - без изменений
End Class