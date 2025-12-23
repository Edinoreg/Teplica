Imports System.Data.OleDb

Public Class frmAgents
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"

    ' Загрузка данных при открытии формы
    Private Sub frmContractors_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' --- 1. ЗАГРУЗКА И ПОИСК ---
    Sub LoadData(Optional searchName As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                Dim sql As String = "SELECT * FROM [Контрагент]"
                If Not String.IsNullOrEmpty(searchName) Then
                    sql &= " WHERE [Наименование] LIKE ?"
                End If

                Dim cmd As New OleDbCommand(sql, conn)
                If Not String.IsNullOrEmpty(searchName) Then
                    cmd.Parameters.AddWithValue("?", "%" & searchName & "%")
                End If

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvContractors.DataSource = dt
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
            MsgBox("Введите наименование контрагента!")
            Exit Sub
        End If

        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()
                ' Используем поля: Наименование, Телефон, Ответственный
                Dim sql As String = "INSERT INTO [Контрагент] ([Наименование], [Телефон], [Ответственный]) VALUES (?, ?, ?)"
                Dim cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("?", TextBox2.Text)
                cmd.Parameters.AddWithValue("?", TextBox3.Text)
                cmd.Parameters.AddWithValue("?", TextBox4.Text)

                cmd.ExecuteNonQuery()
                MsgBox("Контрагент успешно добавлен!")
            End Using
            LoadData()
        Catch ex As Exception
            MsgBox("Ошибка добавления: " & ex.Message)
        End Try
    End Sub

    ' --- 3. ОБНОВЛЕНИЕ (Button3) ---
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvContractors.CurrentRow IsNot Nothing Then
            ' Берем Код из первой колонки (Cells(0))
            Dim contractorID As Integer = Convert.ToInt32(dgvContractors.CurrentRow.Cells(0).Value)

            Try
                Using conn As New OleDbConnection(connString)
                    Dim sql As String = "UPDATE [Контрагент] SET [Наименование]=?, [Телефон]=?, [Ответственный]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    ' Порядок параметров важен для Access OLEDB!
                    cmd.Parameters.AddWithValue("?", TextBox2.Text)
                    cmd.Parameters.AddWithValue("?", TextBox3.Text)
                    cmd.Parameters.AddWithValue("?", TextBox4.Text)
                    cmd.Parameters.AddWithValue("?", contractorID)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MsgBox("Данные обновлены!")
                End Using
                LoadData()
            Catch ex As Exception
                MsgBox("Ошибка обновления: " & ex.Message)
            End Try
        End If
    End Sub

    ' --- 4. ЗАПОЛНЕНИЕ ПОЛЕЙ ПРИ КЛИКЕ ---
    Private Sub dgvContractors_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvContractors.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvContractors.Rows(e.RowIndex)
            TextBox2.Text = row.Cells("Наименование").Value.ToString()
            TextBox3.Text = row.Cells("Телефон").Value.ToString()
            TextBox4.Text = row.Cells("Ответственный").Value.ToString()
        End If
    End Sub

End Class