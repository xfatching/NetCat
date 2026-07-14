Public Class Form5

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim open As New OpenFileDialog
        open.Filter = "HTML Pages (*.html, *.htm, *.svg, *.xml)|*.html;*.htm;*.svg;*.xml|All Files (*.*)|*.*"

        If open.ShowDialog() = Windows.Forms.DialogResult.OK Then
            TextBox1.Text = open.FileName
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        Dim filePath As String = System.IO.Path.Combine(Application.StartupPath, "favorites.fcs")
        Dim newLine As String = Environment.NewLine & TextBox1.Text & " , " & TextBox2.Text

        System.IO.File.AppendAllText(filePath, newLine)

        Me.Close()
        MDIParent1.FavoritesManager()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class