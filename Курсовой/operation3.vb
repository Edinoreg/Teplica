Imports System.Data.OleDb
Public Class operation3
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"

    Private Sub frmOrderPosition_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillCombos()
        LoadData()

        ' Настройка списка упаковки, если не сделали в дизайнере
        If ComboBox3.Items.Count = 0 Then
            ComboBox3.Items.AddRange(New String() {"Пакет", "Мешок", "Сетка"})
        End If
    End Sub

    ' --- ЗАПОЛНЕНИЕ СПРАВОЧНИКОВ ---
    Sub FillCombos()
        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()

                ' 1. Растения (ComboBox1)
                Dim dtPlants As New DataTable()
                Dim adpPlants As New OleDbDataAdapter("SELECT [Код], [Название] FROM [Растение]", conn)
                adpPlants.Fill(dtPlants)
                ComboBox1.DataSource = dtPlants
                ComboBox1.DisplayMember = "Название"
                ComboBox1.ValueMember = "Код"

                ' 2. Номер заказа (ComboBox2)
                Dim dtOrders As New DataTable()
                ' Выводим код заказа и дату для удобства выбора
                Dim adpOrders As New OleDbDataAdapter("SELECT [Код], 'Заказ №' & [Код] & ' от ' & [Дата заказа] as OrderInfo FROM [Заказ]", conn)
                adpOrders.Fill(dtOrders)
                ComboBox2.DataSource = dtOrders
                ComboBox2.DisplayMember = "OrderInfo"
                ComboBox2.ValueMember = "Код"
            End Using
        Catch ex As Exception
            MsgBox("Ошибка заполнения списков: " & ex.Message)
        End Try
    End Sub

    ' --- ЗАГРУЗКА И ПОИСК (TextBox1) ---
    Sub LoadData(Optional searchPlant As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                ' INNER JOIN для получения названия растения вместо кода
                Dim sql As String = "SELECT p.Код, r.Название As Растение, p.[Код заказа], p.Количество, p.Цена, p.Скидка, p.[Вид упаковки] " &
                                   "FROM [Позиция заказа] p " &
                                   "INNER JOIN [Растение] r ON p.[Код растения] = r.Код"

                If Not String.IsNullOrEmpty(searchPlant) Then
                    sql &= " WHERE r.Название LIKE ?"
                End If

                Dim cmd As New OleDbCommand(sql, conn)
                If Not String.IsNullOrEmpty(searchPlant) Then
                    cmd.Parameters.AddWithValue("?", "%" & searchPlant & "%")
                End If

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvPositions.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Ошибка загрузки: " & ex.Message)
        End Try
    End Sub

    ' --- КНОПКИ УПРАВЛЕНИЯ ---

    ' Найти (Button1)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadData(TextBox1.Text.Trim())
    End Sub

    ' Добавить (Button2)
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using conn As New OleDbConnection(connString)
                Dim sql As String = "INSERT INTO [Позиция заказа] ([Код растения], [Код заказа], [Количество], [Цена], [Скидка], [Вид упаковки]) " &
                                    "VALUES (?, ?, ?, ?, ?, ?)"
                Dim cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("?", ComboBox1.SelectedValue)
                cmd.Parameters.AddWithValue("?", ComboBox2.SelectedValue)
                cmd.Parameters.AddWithValue("?", Val(TextBox2.Text)) ' Количество
                cmd.Parameters.AddWithValue("?", Val(TextBox3.Text)) ' Цена
                cmd.Parameters.AddWithValue("?", Val(TextBox4.Text)) ' Скидка
                cmd.Parameters.AddWithValue("?", ComboBox3.Text)     ' Вид упаковки

                conn.Open()
                cmd.ExecuteNonQuery()
                MsgBox("Позиция добавлена!")
            End Using
            LoadData()
        Catch ex As Exception
            MsgBox("Ошибка добавления: " & ex.Message)
        End Try
    End Sub

    ' Изменить (Button3)
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvPositions.CurrentRow IsNot Nothing Then
            Dim posID As Integer = Convert.ToInt32(dgvPositions.CurrentRow.Cells(0).Value)
            Try
                Using conn As New OleDbConnection(connString)
                    Dim sql As String = "UPDATE [Позиция заказа] SET [Код растения]=?, [Код заказа]=?, [Количество]=?, " &
                                        "[Цена]=?, [Скидка]=?, [Вид упаковки]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("?", ComboBox1.SelectedValue)
                    cmd.Parameters.AddWithValue("?", ComboBox2.SelectedValue)
                    cmd.Parameters.AddWithValue("?", Val(TextBox2.Text))
                    cmd.Parameters.AddWithValue("?", Val(TextBox3.Text))
                    cmd.Parameters.AddWithValue("?", Val(TextBox4.Text))
                    cmd.Parameters.AddWithValue("?", ComboBox3.Text)
                    cmd.Parameters.AddWithValue("?", posID)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MsgBox("Данные обновлены!")
                End Using
                LoadData()
            Catch ex As Exception
                MsgBox("Ошибка изменения: " & ex.Message)
            End Try
        End If
    End Sub

    ' Сброс (Button4)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Clear() ' Очистка поиска
        TextBox2.Clear() ' Количество
        TextBox3.Clear() ' Цена
        TextBox4.Clear() ' Скидка
        LoadData()
    End Sub

    ' Заполнение полей при клике по таблице
    Private Sub dgvPositions_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPositions.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvPositions.Rows(e.RowIndex)
            ComboBox1.Text = row.Cells("Растение").Value.ToString()
            ComboBox2.SelectedValue = row.Cells("Код заказа").Value
            TextBox2.Text = row.Cells("Количество").Value.ToString()
            TextBox3.Text = row.Cells("Цена").Value.ToString()
            TextBox4.Text = row.Cells("Скидка").Value.ToString()
            ComboBox3.Text = row.Cells("Вид упаковки").Value.ToString()
        End If
    End Sub
End Class