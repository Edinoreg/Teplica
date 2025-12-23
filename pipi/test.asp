<%@ Language=VBScript CodePage=1251 %>
<%
Response.CharSet = "windows-1251"
Dim conn, connStr
connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Server.MapPath("access.accdb")

Set conn = Server.CreateObject("ADODB.Connection")
On Error Resume Next
conn.Open connStr
If Err.Number <> 0 Then
    Response.Write "? Ошибка БД: " & Err.Description
Else
    Response.Write "? Подключение к БД успешно!"
End If
conn.Close
Set conn = Nothing
%>