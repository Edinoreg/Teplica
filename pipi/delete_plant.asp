<%@ Language=VBScript CodePage=65001 LCID=1049 %>
<%
Option Explicit

Session.CodePage = 65001
Response.CodePage = 65001
Response.CharSet = "utf-8"
Response.ContentType = "text/plain; charset=utf-8"

Dim id, connStr, conn, sql
id = Trim(Request.QueryString("id"))

If Not IsNumeric(id) Then
    Response.Write "ERROR: Неверный ID"
    Response.End
End If

connStr = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & Server.MapPath("access.accdb")
Set conn = Server.CreateObject("ADODB.Connection")
conn.Open connStr

sql = "DELETE FROM Растение WHERE Код=" & CLng(id)

On Error Resume Next
conn.Execute sql
If Err.Number <> 0 Then
    Response.Write "ERROR: Ошибка удаления: " & Server.HTMLEncode(Err.Description)
Else
    Response.Write "SUCCESS"
End If
conn.Close
Set conn = Nothing
%>