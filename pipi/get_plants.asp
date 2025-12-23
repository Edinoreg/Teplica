<%@ Language=VBScript CodePage=65001 LCID=1049 %>
<%
Option Explicit

Session.CodePage = 65001
Response.CodePage = 65001
Response.CharSet = "utf-8"
Response.ContentType = "text/html; charset=utf-8"

Dim connStr, conn, rs, search, sql
search = Trim(Request.QueryString("search"))
If Len(search) > 0 Then
    search = Replace(search, "'", "''")
End If

connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Server.MapPath("access.accdb")

Set conn = Server.CreateObject("ADODB.Connection")
Set rs = Server.CreateObject("ADODB.Recordset")

On Error Resume Next
conn.Open connStr
If Err.Number <> 0 Then
    Response.Write "<p class='error'>Ошибка подключения к БД: " & Server.HTMLEncode(Err.Description) & "</p>"
    Response.End
End If
On Error GoTo 0

If Len(search) > 0 Then
    sql = "SELECT Код, Название, [Срок созревания], [Сезон года] FROM Растение WHERE Название LIKE '%" & search & "%' ORDER BY Название"
Else
    sql = "SELECT Код, Название, [Срок созревания], [Сезон года] FROM Растение ORDER BY Название"
End If

rs.Open sql, conn

If rs.EOF Then
    Response.Write "<p>Нет данных.</p>"
Else
    Response.Write "<table>" & vbCrLf
    Response.Write "<tr><th>Код</th><th>Название</th><th>Срок созревания</th><th>Сезон</th><th class='actions'>Действия</th></tr>" & vbCrLf
    Do While Not rs.EOF
        Response.Write "<tr>"
        Response.Write "<td>" & Server.HTMLEncode(rs("Код")) & "</td>"
        Response.Write "<td>" & Server.HTMLEncode(rs("Название")) & "</td>"
        Response.Write "<td>" & Server.HTMLEncode(rs("Срок созревания")) & "</td>"
        Response.Write "<td>" & Server.HTMLEncode(rs("Сезон года")) & "</td>"
        Response.Write "<td class='actions'>"
        
        ' Правильное экранирование для JavaScript
        Dim nameJS, seasonJS
        nameJS = Replace(Server.HTMLEncode(rs("Название")), "'", "\'")
        nameJS = Replace(nameJS, """", "\""")
        seasonJS = Replace(Server.HTMLEncode(rs("Сезон года")), "'", "\'")
        seasonJS = Replace(seasonJS, """", "\""")
        
        Response.Write "<button onclick=""showEditForm('" & rs("Код") & "', '" & nameJS & "', '" & rs("Срок созревания") & "', '" & seasonJS & "')"">Изменить</button>"
        Response.Write "</td>"
        Response.Write "</tr>" & vbCrLf
        rs.MoveNext
    Loop
    Response.Write "</table>"
End If

rs.Close
conn.Close
Set rs = Nothing
Set conn = Nothing
%>