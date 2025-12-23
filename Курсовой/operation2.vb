Imports System.Data.OleDb
Public Class operation2
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Лаб7з.accdb"

    Private Sub frmOrder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillCombo() ' Сначала загружаем список контрагентов
        LoadData()  ' Потом загружаем таблицу заказов
    End Sub

    ' --- ЗАПОЛНЕНИЕ ВЫПАДАЮЩЕГО СПИСКА ---
    Sub FillCombo()
        Try
            Using conn As New OleDbConnection(connString)
                conn.Open()
                ' Берем Код (ID) и Наименование из вашей таблицы Контрагент
                Dim dt As New DataTable()
                Dim adapter As New OleDbDataAdapter("SELECT [Код], [Наименование] FROM [Контрагент]", conn)
                adapter.Fill(dt)

                ComboBox1.DataSource = dt
                ComboBox1.DisplayMember = "Наименование" ' Что видим в списке
                ComboBox1.ValueMember = "Код"          ' Что реально сохраняем в базу
            End Using
        Catch ex As Exception
            MsgBox("Ошибка при загрузке контрагентов: " & ex.Message)
        End Try
    End Sub

    ' --- ЗАГРУЗКА ДАННЫХ В ТАБЛИЦУ (с JOIN) ---
    Sub LoadData(Optional searchName As String = "")
        Try
            Using conn As New OleDbConnection(connString)
                ' Используем INNER JOIN, чтобы вместо кода контрагента видеть его Название
                Dim sql As String = "SELECT z.Код, k.Наименование As [Контрагент], z.[Дата заказа] " &
                                    "FROM [Заказ] z " &
                                    "INNER JOIN [Контрагент] k ON z.[Контрагент] = k.Код"

                If Not String.IsNullOrEmpty(searchName) Then
                    sql &= " WHERE k.Наименование LIKE ?"
                End If

                Dim cmd As New OleDbCommand(sql, conn)
                If Not String.IsNullOrEmpty(searchName) Then
                    cmd.Parameters.AddWithValue("?", "%" & searchName & "%")
                End If

                Dim adapter As New OleDbDataAdapter(cmd)
                Dim dt As New DataTable()
                adapter.Fill(dt)
                dgvOrders.DataSource = dt
            End Using
        Catch ex As Exception
            MsgBox("Ошибка загрузки заказов: " & ex.Message)
        End Try
    End Sub

    ' --- ДОБАВЛЕНИЕ (Button2) ---
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using conn As New OleDbConnection(connString)
                ' Поля как на вашем скрине: Контрагент (числовой код) и Дата заказа
                Dim sql As String = "INSERT INTO [Заказ] ([Контрагент], [Дата заказа]) VALUES (?, ?)"
                Dim cmd As New OleDbCommand(sql, conn)

                cmd.Parameters.AddWithValue("?", ComboBox1.SelectedValue) ' ID из ValueMember
                cmd.Parameters.AddWithValue("?", DateTimePicker1.Value.Date)

                conn.Open()
                cmd.ExecuteNonQuery()
                MsgBox("Заказ успешно оформлен!")
            End Using
            LoadData()
        Catch ex As Exception
            MsgBox("Ошибка оформления: " & ex.Message)
        End Try
    End Sub

    ' --- ИЗМЕНЕНИЕ (Button3) ---
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If dgvOrders.CurrentRow IsNot Nothing Then
            Dim orderID As Integer = Convert.ToInt32(dgvOrders.CurrentRow.Cells(0).Value)
            Try
                Using conn As New OleDbConnection(connString)
                    Dim sql As String = "UPDATE [Заказ] SET [Контрагент]=?, [Дата заказа]=? WHERE [Код]=?"
                    Dim cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("?", ComboBox1.SelectedValue)
                    cmd.Parameters.AddWithValue("?", DateTimePicker1.Value.Date)
                    cmd.Parameters.AddWithValue("?", orderID)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                    MsgBox("Заказ изменен!")
                End Using
                LoadData()
            Catch ex As Exception
                MsgBox("Ошибка изменения: " & ex.Message)
            End Try
        End If
    End Sub

    ' Кнопка Найти (Button1)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        LoadData(TextBox1.Text.Trim())
    End Sub

    ' Кнопка Сбросить (Button4)
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Clear()
        LoadData()
    End Sub

    ' Клик по таблице (заполнение полей)
    Private Sub dgvOrders_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOrders.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvOrders.Rows(e.RowIndex)
            ComboBox1.Text = row.Cells("Контрагент").Value.ToString()
            DateTimePicker1.Value = Convert.ToDateTime(row.Cells("Дата заказа").Value)
        End If
    End Sub
End Class