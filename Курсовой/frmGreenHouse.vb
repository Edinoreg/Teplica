Imports System.Data.OleDb
Imports System.Drawing.Imaging

Public Class frmGreenHouse
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"

    Private Sub frmHothouses_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Заполняем выпадающие списки при загрузке, если не сделали этого в дизайнере
        If ComboBox1.Items.Count = 0 Then ComboBox1.Items.AddRange(New String() {"2x8", "3x8", "3x6"})
        If ComboBox2.Items.Count = 0 Then ComboBox2.Items.AddRange(New String() {"Пленка", "Стекло", "Поликарбонат"})

        LoadData()
    End Sub

    ' --- 1. ЗАГРУЗКА И ПОИСК ---
    Sub LoadData(Optional searchName As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                Dim sql As String = "SELECT * FROM Теплица"
                If Not String.IsNullOrEmpty(searchName) Then
                    sql &= " WHERE [Название] LIKE ?"
                End If

                Dim cmd As New OleDbCommand(sql, conn)
                If Not String.IsNullOrEmpty(searchName) Then
                    cmd.Parameters.AddWithValue("?", "%" & searchName & "%")
                End If

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvHothouses.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Ошибка загрузки данных: " & ex.Message)
        End Try
    End Sub

    ' Кнопка "Поиск" (аналог Button1 в растениях)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadData(TextBox1.Text.Trim())
    End Sub

    ' Кнопка "Сброс" (аналог Button4 в растениях)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Clear()
        LoadData()
    End Sub

    ' --- 2. ДОБАВЛЕНИЕ (Кнопка Button2) ---
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MsgBox("Введите название теплицы!")
            Exit Sub
        End If

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' ПРОВЕРКА НА ДУБЛИКАТ
                Dim checkSql As String = "SELECT COUNT(*) FROM Теплица WHERE [Название] = ?"
                Dim checkCmd As New OleDbCommand(checkSql, conn)
                checkCmd.Parameters.AddWithValue("?", TextBox2.Text)

                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    MsgBox("Теплица с названием '" & TextBox2.Text & "' уже есть в базе!")
                    Exit Sub
                End If

                ' ДОБАВЛЕНИЕ
                Dim insertSql As String = "INSERT INTO Теплица ([Название], [Размер], [Материал]) VALUES (?, ?, ?)"
                Dim insertCmd As New OleDbCommand(insertSql, conn)

                insertCmd.Parameters.AddWithValue("?", TextBox2.Text)
                insertCmd.Parameters.AddWithValue("?", ComboBox1.Text) ' Используем ComboBox
                insertCmd.Parameters.AddWithValue("?", ComboBox2.Text)

                insertCmd.ExecuteNonQuery()
                MsgBox("Теплица успешно добавлена!")
            End Using

            LoadData() ' Обновляем таблицу
        Catch ex As Exception
            MsgBox("Ошибка при добавлении: " & ex.Message)
        End Try
    End Sub

    ' --- 3. ОБНОВЛЕНИЕ (Кнопка Button3) ---
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvHothouses.CurrentRow IsNot Nothing Then
            ' Получаем ID (Код) из первой колонки (индекс 0)
            Dim hothouseID As Integer = Convert.ToInt32(dgvHothouses.CurrentRow.Cells(0).Value)

            Try
                Using conn As New OleDbConnection(connString)
                    Dim sql As String = "UPDATE Теплица SET [Название]=?, [Размер]=?, [Материал]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    ' Порядок параметров важен!
                    cmd.Parameters.AddWithValue("@name", TextBox2.Text)
                    cmd.Parameters.AddWithValue("@size", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("@type", ComboBox2.Text)
                    cmd.Parameters.AddWithValue("@id", hothouseID)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MsgBox("Данные теплицы обновлены!")
                End Using
                LoadData()
            Catch ex As Exception
                MsgBox("Ошибка обновления: " & ex.Message)
            End Try
        Else
            MsgBox("Выберите теплицу в таблице!")
        End If
    End Sub

    ' --- 4. КЛИК ПО ТАБЛИЦЕ (Перенос данных в поля) ---
    Private Sub dgvHothouses_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHothouses.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvHothouses.Rows(e.RowIndex)
            TextBox2.Text = row.Cells("Название").Value.ToString()
            ComboBox1.Text = row.Cells("Размер").Value.ToString()
            ComboBox2.Text = row.Cells("Материал").Value.ToString()
        End If
    End Sub
End Class