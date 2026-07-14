Public Class Form3

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim open As New OpenFileDialog
        open.Filter = "HTML Pages (*.html, *.htm, *.svg, *.xml)|*.html;*.htm;*.svg;*.xml|All Files (*.*)|*.*"

        If open.ShowDialog() = Windows.Forms.DialogResult.OK Then
            TextBox1.Text = open.FileName
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        MDIParent1.ChangePage(TextBox1.Text)
        Me.Close()
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class