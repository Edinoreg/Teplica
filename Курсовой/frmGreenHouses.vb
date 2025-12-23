Imports System.Data.OleDb

Public Class frmGreenHouses
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"
    Private Sub frmPlants_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Sub LoadData(Optional searchName As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                ' Базовый запрос
                Dim sql As String = "SELECT * FROM Растение"

                ' Если пользователь что-то ввел, добавляем условие фильтрации
                If Not String.IsNullOrEmpty(searchName) Then
                    ' Оператор LIKE и знаки % позволяют искать часть слова
                    sql &= " WHERE [Название] LIKE ?"
                End If

                Dim cmd As New OleDbCommand(sql, conn)

                ' Если поиск активен, добавляем параметр
                If Not String.IsNullOrEmpty(searchName) Then
                    ' Конструкция %текст% ищет совпадения в любой части названия
                    cmd.Parameters.AddWithValue("?", "%" & searchName & "%")
                End If

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)

                ' Привязываем результат к вашей таблице
                dgvPlants.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Ошибка поиска: " & ex.Message)
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MsgBox("Введите название растения!")
            Exit Sub
        End If

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' 2. ПРОВЕРКА НА ДУБЛИКАТ
                ' Считаем количество записей с таким же названием
                Dim checkSql As String = "SELECT COUNT(*) FROM Растение WHERE [Название] = ?"
                Dim checkCmd As New OleDbCommand(checkSql, conn)
                checkCmd.Parameters.AddWithValue("?", TextBox2.Text)

                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then
                    MsgBox("Растение с названием '" & TextBox2.Text & "' уже существует в базе!")
                    Exit Sub ' Прерываем выполнение, не доходя до INSERT
                End If

                ' 3. ЕСЛИ ДУБЛИКАТОВ НЕТ, ДОБАВЛЯЕМ
                Dim insertSql As String = "INSERT INTO Растение ([Название], [Сезон года], [Срок созревания]) VALUES (?, ?, ?)"
                Dim insertCmd As New OleDbCommand(insertSql, conn)

                insertCmd.Parameters.AddWithValue("?", TextBox2.Text)
                insertCmd.Parameters.AddWithValue("?", TextBox3.Text)
                insertCmd.Parameters.AddWithValue("?", TextBox4.Text)

                insertCmd.ExecuteNonQuery()
                MsgBox("Растение успешно добавлено!")
            End Using

            LoadData() ' Обновляем таблицу на форме
        Catch ex As Exception
            MsgBox("Ошибка при добавлении: " & ex.Message)
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvPlants.CurrentRow IsNot Nothing Then

            ' Важно: Получаем значение ячейки "Код" именно из ТЕКУЩЕЙ (выделенной) строки
            ' Предположим, колонка "Код" первая (индекс 0)
            Dim plantID As Integer = Convert.ToInt32(dgvPlants.CurrentRow.Cells(0).Value)

            Try
                Using conn As New OleDbConnection(connString)
                    ' SQL запрос: используем WHERE [Код] = ?, чтобы обновить конкретную запись
                    Dim sql As String = "UPDATE Растение SET [Название]=?, [Сезон года]=?, [Срок созревания]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    ' ПАРАМЕТРЫ ДОЛЖНЫ ИДТИ В ТОМ ЖЕ ПОРЯДКЕ, ЧТО И ЗНАКИ "?" В SQL
                    cmd.Parameters.AddWithValue("@name", TextBox2.Text)
                    cmd.Parameters.AddWithValue("@season", TextBox3.Text)
                    cmd.Parameters.AddWithValue("@days", TextBox4.Text)
                    cmd.Parameters.AddWithValue("@id", plantID) ' Последний параметр для WHERE

                    conn.Open()
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MsgBox("Запись с Кодом " & plantID & " успешно обновлена!")
                    Else
                        MsgBox("Запись не найдена.")
                    End If
                End Using
                LoadData() ' Обновляем таблицу на экране
            Catch ex As Exception
                MsgBox("Ошибка обновления: " & ex.Message)
            End Try
        Else
            MsgBox("Пожалуйста, сначала выберите строку в таблице!")
        End If
    End Sub

    Private Sub dgvPlants_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPlants.CellContentClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvPlants.Rows(e.RowIndex)
            TextBox2.Text = row.Cells("Название").Value.ToString()
            TextBox3.Text = row.Cells("Сезон года").Value.ToString()
            TextBox4.Text = row.Cells("Срок созревания").Value.ToString()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadData(TextBox1.Text.Trim())
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Clear()
        LoadData()
    End Sub
End Class