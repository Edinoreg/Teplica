Imports System.Data.OleDb
Public Class operation1
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"

    ' --- ЗАГРУЗКА ФОРМЫ ---
    Private Sub frmService_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillCombos() ' Загружаем данные в выпадающие списки
        LoadData()   ' Отображаем таблицу
    End Sub

    ' --- ЗАПОЛНЕНИЕ COMBOBOX (Справочники) ---
    Sub FillCombos()
        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' Растения
                Dim dtPlants As New DataTable()
                Dim adpPlants As New OleDbDataAdapter("SELECT Код, Название FROM Растение", conn)
                adpPlants.Fill(dtPlants)
                ComboBox1.DataSource = dtPlants
                ComboBox1.DisplayMember = "Название"
                ComboBox1.ValueMember = "Код"

                ' Теплицы
                Dim dtGH As New DataTable()
                Dim adpGH As New OleDbDataAdapter("SELECT Код, Название FROM Теплица", conn)
                adpGH.Fill(dtGH)
                ComboBox2.DataSource = dtGH
                ComboBox2.DisplayMember = "Название"
                ComboBox2.ValueMember = "Код"

                ' Рабочие
                Dim dtWorkers As New DataTable()
                Dim adpWorkers As New OleDbDataAdapter("SELECT Код, ФИО FROM Рабочий", conn)
                adpWorkers.Fill(dtWorkers)
                ComboBox3.DataSource = dtWorkers
                ComboBox3.DisplayMember = "ФИО"
                ComboBox3.ValueMember = "Код"

                ' Вид работы
                Dim dtWork As New DataTable()
                Dim adpWork As New OleDbDataAdapter("SELECT Код, Название FROM [Вид работы]", conn)
                adpWork.Fill(dtWork)
                ComboBox4.DataSource = dtWork
                ComboBox4.DisplayMember = "Название"
                ComboBox4.ValueMember = "Код"
            End Using
        Catch ex As Exception
            MsgBox("Ошибка при заполнении списков: " & ex.Message)
        End Try
    End Sub

    ' --- ЗАГРУЗКА ДАННЫХ В ТАБЛИЦУ (с JOIN для красивых названий) ---
    Sub LoadData(Optional searchWorker As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                ' Ваш базовый SQL запрос (с INNER JOIN)
                Dim sql As String = "SELECT o.Код, r.Название As Растение, t.Название As Теплица, w.ФИО As Рабочий, " &
                                "v.Название As [Вид работы], o.Дата, o.Статус, o.[Затраченное время] " &
                                "FROM ((([Обслуживание] o " &
                                "INNER JOIN Растение r ON o.[Код растения] = r.Код) " &
                                "INNER JOIN Теплица t ON o.[Код теплицы] = t.Код) " &
                                "INNER JOIN Рабочий w ON o.[Код рабочего] = w.Код) " &
                                "INNER JOIN [Вид работы] v ON o.[Код вида работы] = v.Код"

                ' ТЕПЕРЬ ОШИБКИ НЕ БУДЕТ, так как searchWorker объявлен выше в Sub
                If Not String.IsNullOrEmpty(searchWorker) Then
                    sql &= " WHERE w.ФИО LIKE ?"
                End If

                Dim cmd As New OleDbCommand(sql, conn)

                If Not String.IsNullOrEmpty(searchWorker) Then
                    cmd.Parameters.AddWithValue("?", "%" & searchWorker & "%")
                End If

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvService.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Ошибка загрузки журнала: " & ex.Message)
        End Try
    End Sub

    ' --- ДОБАВЛЕНИЕ (Button2) ---
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using conn As New OleDbConnection(connString)
                Dim sql As String = "INSERT INTO [Обслуживание] ([Код растения], [Код теплицы], [Код рабочего], [Код вида работы], [Дата], [Статус], [Затраченное время]) " &
                                    "VALUES (?, ?, ?, ?, ?, ?, ?)"
                Dim cmd As New OleDbCommand(sql, conn)

                ' Используем SelectedValue (это Код из ValueMember)
                cmd.Parameters.AddWithValue("?", ComboBox1.SelectedValue)
                cmd.Parameters.AddWithValue("?", ComboBox2.SelectedValue)
                cmd.Parameters.AddWithValue("?", ComboBox3.SelectedValue)
                cmd.Parameters.AddWithValue("?", ComboBox4.SelectedValue)
                cmd.Parameters.AddWithValue("?", DateTimePicker1.Value.Date)
                cmd.Parameters.AddWithValue("?", TextBox2.Text)
                cmd.Parameters.AddWithValue("?", Val(TextBox3.Text))

                conn.Open()
                cmd.ExecuteNonQuery()
                MsgBox("Запись успешно добавлена!")
            End Using
            LoadData()
        Catch ex As Exception
            MsgBox("Ошибка добавления: " & ex.Message)
        End Try
    End Sub

    ' --- ИЗМЕНЕНИЕ (Button3) ---
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvService.CurrentRow IsNot Nothing Then
            Dim serviceID As Integer = Convert.ToInt32(dgvService.CurrentRow.Cells(0).Value)
            Try
                Using conn As New OleDbConnection(connString)
                    Dim sql As String = "UPDATE [Обслуживание] SET [Код растения]=?, [Код теплицы]=?, [Код рабочего]=?, " &
                                        "[Код вида работы]=?, [Дата]=?, [Статус]=?, [Затраченное время]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("?", ComboBox1.SelectedValue)
                    cmd.Parameters.AddWithValue("?", ComboBox2.SelectedValue)
                    cmd.Parameters.AddWithValue("?", ComboBox3.SelectedValue)
                    cmd.Parameters.AddWithValue("?", ComboBox4.SelectedValue)
                    cmd.Parameters.AddWithValue("?", DateTimePicker1.Value.Date)
                    cmd.Parameters.AddWithValue("?", TextBox2.Text)
                    cmd.Parameters.AddWithValue("?", Val(TextBox3.Text))
                    cmd.Parameters.AddWithValue("?", serviceID)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MsgBox("Запись обновлена!")
                End Using
                LoadData()
            Catch ex As Exception
                MsgBox("Ошибка обновления: " & ex.Message)
            End Try
        End If
    End Sub

    ' --- КЛИК ПО ТАБЛИЦЕ (Заполнение элементов) ---
    Private Sub dgvService_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvService.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvService.Rows(e.RowIndex)
            ' Для ComboBox устанавливаем текст, они сами подберут нужное значение
            ComboBox1.Text = row.Cells("Растение").Value.ToString()
            ComboBox2.Text = row.Cells("Теплица").Value.ToString()
            ComboBox3.Text = row.Cells("Рабочий").Value.ToString()
            ComboBox4.Text = row.Cells("Вид работы").Value.ToString()

            DateTimePicker1.Value = Convert.ToDateTime(row.Cells("Дата").Value)
            TextBox2.Text = row.Cells("Статус").Value.ToString()
            TextBox3.Text = row.Cells("Затраченное время").Value.ToString()
        End If
    End Sub

    ' Кнопка Сбросить (Button4)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadData(TextBox1.Text.Trim())
    End Sub
End Class