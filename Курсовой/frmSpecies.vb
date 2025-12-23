Imports System.Data.OleDb

Public Class frmSpecies
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"

    ' При загрузке формы
    Private Sub frmWorkTypes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' --- 1. ЗАГРУЗКА И ПОИСК ---
    Sub LoadData(Optional searchName As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                ' ОБЯЗАТЕЛЬНО используем скобки [Вид работы]
                Dim sql As String = "SELECT * FROM [Вид работы]"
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
                dgvWorkTypes.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Ошибка загрузки: " & ex.Message)
        End Try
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

    ' --- 2. ДОБАВЛЕНИЕ (Button2) ---
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MsgBox("Введите название работы!")
            Exit Sub
        End If

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' SQL запрос для таблицы [Вид работы]
                Dim sql As String = "INSERT INTO [Вид работы] ([Название], [Описание], [Инструмент]) VALUES (?, ?, ?)"
                Dim cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("?", TextBox2.Text)
                cmd.Parameters.AddWithValue("?", TextBox3.Text)
                cmd.Parameters.AddWithValue("?", TextBox4.Text)

                cmd.ExecuteNonQuery()
                MsgBox("Вид работы успешно добавлен!")
            End Using
            LoadData()
        Catch ex As Exception
            MsgBox("Ошибка добавления: " & ex.Message)
        End Try
    End Sub

    ' --- 3. ОБНОВЛЕНИЕ (Button3) ---
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvWorkTypes.CurrentRow IsNot Nothing Then
            Dim workID As Integer = Convert.ToInt32(dgvWorkTypes.CurrentRow.Cells(0).Value)

            Try
                Using conn As New OleDbConnection(connString)
                    ' Порядок: Название, Описание, Инструмент, затем ID
                    Dim sql As String = "UPDATE [Вид работы] SET [Название]=?, [Описание]=?, [Инструмент]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("?", TextBox2.Text)
                    cmd.Parameters.AddWithValue("?", TextBox3.Text)
                    cmd.Parameters.AddWithValue("?", TextBox4.Text)
                    cmd.Parameters.AddWithValue("?", workID)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MsgBox("Данные обновлены!")
                End Using
                LoadData()
            Catch ex As Exception
                MsgBox("Ошибка обновления: " & ex.Message)
            End Try
        Else
            MsgBox("Выберите строку в таблице!")
        End If
    End Sub

    ' --- 4. КЛИК ПО ТАБЛИЦЕ ---
    Private Sub dgvWorkTypes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvWorkTypes.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvWorkTypes.Rows(e.RowIndex)
            TextBox2.Text = row.Cells("Название").Value.ToString()
            TextBox3.Text = row.Cells("Описание").Value.ToString()
            TextBox4.Text = row.Cells("Инструмент").Value.ToString()
        End If
    End Sub
End Class