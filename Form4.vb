Public Class Form4

    Private Sub Form4_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim filePath As String = System.IO.Path.Combine(Application.StartupPath, "favorites.fcs")

        If System.IO.File.Exists(filePath) Then
            Dim lines() As String = System.IO.File.ReadAllLines(filePath)

            For Each line As String In lines
                Dim parts() As String = line.Split(","c)
                If parts.Length >= 2 Then
                    Dim item As New FavoritesItem()
                    item.Url = parts(0).Trim()
                    item.Name = parts(1).Trim()

                    ListBox1.Items.Add(item)
                End If
            Next
        End If
    End Sub

    Private Sub ListBox1_MouseDoubleClick(ByVal sender As Object, ByVal e As MouseEventArgs) Handles ListBox1.MouseDoubleClick
        If ListBox1.SelectedItem IsNot Nothing Then
            Dim selectedItem As FavoritesItem = DirectCast(ListBox1.SelectedItem, FavoritesItem)
            MDIParent1.ChangePage(selectedItem.Url)
            Me.Close()
        End If
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click
        Dim NewFavorites As New Form5
        NewFavorites.ShowDialog()
    End Sub

    Private Sub RemoveItemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RemoveItemToolStripMenuItem.Click
        If ListBox1.SelectedItem IsNot Nothing Then
            Dim itemName As String = ListBox1.SelectedItem.ToString()
            ListBox1.Items.Remove(ListBox1.SelectedItem)

            Dim filePath As String = System.IO.Path.Combine(Application.StartupPath, "favorites.fcs")
            Dim content As New System.Text.StringBuilder

            For Each item As FavoritesItem In ListBox1.Items
                content.AppendLine(item.Url & " , " & item.Name)
            Next

            System.IO.File.WriteAllText(filePath, content.ToString())
            MsgBox("Item removed: " & itemName, MsgBoxStyle.Information)
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If ListBox1.SelectedItem IsNot Nothing Then
            RemoveItemToolStripMenuItem.Enabled = True
        Else
            RemoveItemToolStripMenuItem.Enabled = False
        End If
    End Sub

    Private Sub ExitToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub
End Class