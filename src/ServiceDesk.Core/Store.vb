Imports Microsoft.Data.Sqlite
Imports System.Data
Imports System.IO
Imports System.Text

Public Class Store
    Private ReadOnly connectionString As String
    Public Sub New(path As String)
        connectionString = New SqliteConnectionStringBuilder With {.DataSource = path}.ToString()
        Using c = Open()
            Using cmd = c.CreateCommand()
                cmd.CommandText = "CREATE TABLE IF NOT EXISTS assets(id INTEGER PRIMARY KEY, name TEXT NOT NULL, detail TEXT NOT NULL); CREATE TABLE IF NOT EXISTS tickets(id INTEGER PRIMARY KEY, name TEXT NOT NULL, detail TEXT NOT NULL CHECK(detail IN ('Open','In Progress','Resolved')));"
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub
    Private Function Open() As SqliteConnection
        Dim c As New SqliteConnection(connectionString)
        c.Open()
        Return c
    End Function
    Private Shared Function TableName(kind As String) As String
        If kind = "assets" OrElse kind = "tickets" Then Return kind
        Throw New ArgumentException("Invalid record type")
    End Function
    Public Function List(kind As String, search As String) As DataTable
        Using c = Open(), cmd = c.CreateCommand()
            cmd.CommandText = "SELECT id,name,detail FROM " & TableName(kind) & " WHERE instr(lower(name),lower($search))>0 OR instr(lower(detail),lower($search))>0 OR $search='' ORDER BY id DESC"
            cmd.Parameters.AddWithValue("$search", search)
            Using reader = cmd.ExecuteReader()
                Dim result As New DataTable()
                result.Load(reader)
                Return result
            End Using
        End Using
    End Function
    Public Sub Save(kind As String, id As Long?, name As String, detail As String)
        name = name.Trim()
        detail = detail.Trim()
        If name.Length = 0 OrElse name.Length > 200 OrElse detail.Length = 0 OrElse detail.Length > 500 Then Throw New ArgumentException("Enter a valid name and detail.")
        If kind = "tickets" AndAlso Not {"Open","In Progress","Resolved"}.Contains(detail) Then Throw New ArgumentException("Invalid status.")
        Using c = Open(), cmd = c.CreateCommand()
            cmd.CommandText = If(id.HasValue, "UPDATE " & TableName(kind) & " SET name=$name,detail=$detail WHERE id=$id", "INSERT INTO " & TableName(kind) & "(name,detail) VALUES($name,$detail)")
            cmd.Parameters.AddWithValue("$name",name)
            cmd.Parameters.AddWithValue("$detail",detail)
            If id.HasValue Then cmd.Parameters.AddWithValue("$id",id.Value)
            cmd.ExecuteNonQuery()
        End Using
    End Sub
    Public Sub Delete(kind As String, id As Long)
        Using c = Open(), cmd = c.CreateCommand()
            cmd.CommandText = "DELETE FROM " & TableName(kind) & " WHERE id=$id"
            cmd.Parameters.AddWithValue("$id",id)
            cmd.ExecuteNonQuery()
        End Using
    End Sub
    Private Shared Function Cell(value As Object) As String
        Dim text = Convert.ToString(value)
        If text.TrimStart().StartsWith("=") OrElse text.TrimStart().StartsWith("+") OrElse text.TrimStart().StartsWith("-") OrElse text.TrimStart().StartsWith("@") OrElse text.StartsWith(vbTab) OrElse text.StartsWith(vbCr) Then text = "'" & text
        Return """" & text.Replace("""","""""") & """"
    End Function
    Public Shared Sub Export(data As DataTable, path As String)
        Using writer As New StreamWriter(path, False, New UTF8Encoding(True))
            writer.WriteLine("id,name,detail")
            For Each row As DataRow In data.Rows
                writer.WriteLine(String.Join(",", row.ItemArray.Select(Function(v) Cell(v))))
            Next
        End Using
    End Sub
End Class
