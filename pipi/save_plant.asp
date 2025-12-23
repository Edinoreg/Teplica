<%@ Language=VBScript CodePage=65001 LCID=1049 %>
<%
Option Explicit

Session.CodePage = 65001
Response.CodePage = 65001
Response.CharSet = "utf-8"
Response.ContentType = "text/plain; charset=utf-8"

Dim id, name, ripening, season

id = Trim(Request.Form("id"))
name = Trim(Request.Form("name"))
ripening = Trim(Request.Form("ripening"))
season = Trim(Request.Form("season"))

' Валидация
If Len(name) = 0 Then
    Response.Write "ERROR: Название обязательно."
    Response.End
End If

If Len(name) > 255 Then
    Response.Write "ERROR: Название слишком длинное."
    Response.End
End If

If Len(ripening) = 0 Or Not IsNumeric(ripening) Or CLng(ripening) <= 0 Then
    Response.Write "ERROR: Срок созревания должен быть положительным числом."
    Response.End
End If

' ДОБАВЬТЕ эту проверку для ограничения 180 дней
If CLng(ripening) > 180 Then
    Response.Write "ERROR: Срок созревания должен быть меньше или равен 180 дням."
    Response.End
End If

' Проверка допустимых значений сезона — точное совпадение!
If season <> "Зима" And season <> "Весна" And season <> "Лето" And season <> "Осень" Then
    Response.Write "ERROR: Недопустимое значение сезона. Допустимые: Зима, Весна, Лето, Осень"
    Response.End
End If

If Len(season) > 50 Then
    Response.Write "ERROR: Сезон слишком длинный."
    Response.End
End If

' Экранирование одинарных кавычек
name = Replace(name, "'", "''")
season = Replace(season, "'", "''")

' Подключение к БД
On Error Resume Next
Dim connStr, conn, sql
connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Server.MapPath("access.accdb")
Set conn = Server.CreateObject("ADODB.Connection")
conn.Open connStr

If Err.Number <> 0 Then
    Response.Write "ERROR: Не удалось подключиться к БД: " & Server.HTMLEncode(Err.Description)
    Response.End
End If

' SQL-запрос
If Len(id) > 0 And IsNumeric(id) Then
    sql = "UPDATE Растение SET Название='" & name & "', [Срок созревания]=" & CLng(ripening) & ", [Сезон года]='" & season & "' WHERE Код=" & CLng(id)
Else
    sql = "INSERT INTO Растение (Название, [Срок созревания], [Сезон года]) VALUES ('" & name & "', " & CLng(ripening) & ", '" & season & "')"
End If

conn.Execute sql

If Err.Number <> 0 Then
    Response.Write "ERROR: Ошибка SQL: " & Server.HTMLEncode(Err.Description)
Else
    Response.Write "SUCCESS"
End If

conn.Close
Set conn = Nothing
%>