Imports Microsoft.VisualStudio.TestTools.UnitTesting
Imports ServiceDesk.Core
Imports System.IO
Imports Microsoft.Data.Sqlite

<TestClass>
Public Class StoreTests
    Private path As String
    Private db As Store
    <TestInitialize>
    Public Sub Setup()
        path=IO.Path.Combine(IO.Path.GetTempPath(),Guid.NewGuid().ToString() & ".db")
        db=New Store(path)
    End Sub
    <TestCleanup>
    Public Sub Cleanup()
        SqliteConnection.ClearAllPools()
        File.Delete(path)
    End Sub
    <TestMethod>
    Public Sub AssetCrud()
        db.Save("assets",Nothing,"Laptop","Lab")
        Dim rows=db.List("assets","Laptop")
        Assert.AreEqual(1,rows.Rows.Count)
        Dim id=Convert.ToInt64(rows.Rows(0)("id"))
        db.Save("assets",id,"Laptop","Office")
        Assert.AreEqual("Office",Convert.ToString(db.List("assets","Laptop").Rows(0)("detail")))
        db.Delete("assets",id)
        Assert.AreEqual(0,db.List("assets","").Rows.Count)
    End Sub
    <TestMethod>
    Public Sub TicketValidation()
        Assert.ThrowsException(Of ArgumentException)(Sub() db.Save("tickets",Nothing,"Issue","Invalid"))
    End Sub
    <TestMethod>
    Public Sub ParameterizedSearch()
        db.Save("assets",Nothing,"O'Brien","Lab")
        Assert.AreEqual(1,db.List("assets","O'Brien").Rows.Count)
    End Sub
End Class
