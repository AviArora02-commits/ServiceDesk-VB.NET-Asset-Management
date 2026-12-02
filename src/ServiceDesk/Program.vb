Imports System.Windows.Forms
Imports System.Drawing
Imports System.IO
Imports System.Data
Imports ServiceDesk.Core

Module Program
    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Dim folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ServiceDesk")
        Directory.CreateDirectory(folder)
        Application.Run(New MainForm(New Store(Path.Combine(folder,"desk.db"))))
    End Sub
End Module

Public Class MainForm
    Inherits Form
    Private ReadOnly db As Store
    Public Sub New(store As Store)
        db = store
        Text = "ServiceDesk | IT Operations"
        Size = New Size(1000,650)
        MinimumSize = New Size(820,450)
        Dim tabs As New TabControl With {.Dock = DockStyle.Fill}
        tabs.TabPages.Add(BuildTab("assets","Assets","Asset name","Serial / location"))
        tabs.TabPages.Add(BuildTab("tickets","Support tickets","Issue title","Status"))
        Controls.Add(tabs)
    End Sub
    Private Function BuildTab(kind As String, title As String, nameLabel As String, detailLabel As String) As TabPage
        Dim page As New TabPage(title)
        Dim grid As New DataGridView With {.Dock=DockStyle.Fill,.ReadOnly=True,.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,.SelectionMode=DataGridViewSelectionMode.FullRowSelect,.MultiSelect=False,.AllowUserToAddRows=False}
        Dim bar As New FlowLayoutPanel With {.Dock=DockStyle.Top,.Height=100,.AutoScroll=True,.Padding=New Padding(8)}
        Dim nameBox As New TextBox With {.Width=200}
        Dim detail As New ComboBox With {.Width=160,.DropDownStyle=If(kind="tickets",ComboBoxStyle.DropDownList,ComboBoxStyle.DropDown)}
        If kind="tickets" Then detail.Items.AddRange(New Object() {"Open","In Progress","Resolved"})
        Dim search As New TextBox With {.Width=130}
        Dim selected As Long? = Nothing
        Dim refresh As Action = Sub()
                                    grid.DataSource=db.List(kind,search.Text)
                                    grid.ClearSelection()
                                End Sub
        Dim clear As Action = Sub()
                                  selected=Nothing
                                  nameBox.Clear()
                                  detail.SelectedIndex=-1
                                  detail.Text=""
                                  grid.ClearSelection()
                              End Sub
        Dim saveButton As New Button With {.Text="Save"}
        Dim deleteButton As New Button With {.Text="Delete"}
        Dim clearButton As New Button With {.Text="Clear"}
        Dim exportButton As New Button With {.Text="Export CSV",.AutoSize=True}
        AddHandler grid.CellClick, Sub(sender,e)
                                       If e.RowIndex<0 Then Return
                                       Dim row=grid.Rows(e.RowIndex)
                                       selected=Convert.ToInt64(row.Cells("id").Value)
                                       nameBox.Text=Convert.ToString(row.Cells("name").Value)
                                       detail.Text=Convert.ToString(row.Cells("detail").Value)
                                   End Sub
        AddHandler saveButton.Click, Sub()
                                         Try
                                             db.Save(kind,selected,nameBox.Text,detail.Text)
                                             refresh()
                                             clear()
                                         Catch ex As Exception
                                             MessageBox.Show(ex.Message,"Save failed")
                                         End Try
                                     End Sub
        AddHandler deleteButton.Click, Sub()
                                           If Not selected.HasValue Then Return
                                           If MessageBox.Show("Delete selected record?","Confirm",MessageBoxButtons.YesNo)<>DialogResult.Yes Then Return
                                           Try
                                               db.Delete(kind,selected.Value)
                                               refresh()
                                               clear()
                                           Catch ex As Exception
                                               MessageBox.Show(ex.Message)
                                           End Try
                                       End Sub
        AddHandler clearButton.Click, Sub() clear()
        AddHandler search.TextChanged, Sub()
                                           refresh()
                                           clear()
                                       End Sub
        AddHandler exportButton.Click, Sub()
                                           Using dialog As New SaveFileDialog With {.Filter="CSV files|*.csv",.FileName=kind & ".csv"}
                                               If dialog.ShowDialog()=DialogResult.OK Then
                                                   Try
                                                       Store.Export(DirectCast(grid.DataSource,DataTable),dialog.FileName)
                                                   Catch ex As Exception
                                                       MessageBox.Show(ex.Message)
                                                   End Try
                                               End If
                                           End Using
                                       End Sub
        bar.Controls.AddRange(New Control() {New Label With {.Text=nameLabel,.AutoSize=True},nameBox,New Label With {.Text=detailLabel,.AutoSize=True},detail,saveButton,deleteButton,clearButton,New Label With {.Text="Search",.AutoSize=True},search,exportButton})
        page.Controls.Add(grid)
        page.Controls.Add(bar)
        refresh()
        Return page
    End Function
End Class
