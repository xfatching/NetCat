Public Class Form2

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim open As New OpenFileDialog
        open.Filter = "HTML Pages (*.html, *.htm, *.svg, *.xml)|*.html;*.htm;*.svg;*.xml|All Files (*.*)|*.*"

        If open.ShowDialog() = Windows.Forms.DialogResult.OK Then
            TextBox1.Text = open.FileName
        End If
    End Sub

    Private Sub Form2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        TextBox1.Text = MDIParent1.home
        TextBox2.Text = MDIParent1.search
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim open As New OpenFileDialog
        open.Filter = "HTML Pages (*.html, *.htm, *.svg, *.xml)|*.html;*.htm;*.svg;*.xml|All Files (*.*)|*.*"

        If open.ShowDialog() = Windows.Forms.DialogResult.OK Then
            TextBox2.Text = open.FileName
        End If
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        MDIParent1.home = TextBox1.Text
        System.IO.File.WriteAllText(System.IO.Path.Combine(Application.StartupPath, "home.fcs"), MDIParent1.home)
        MDIParent1.search = TextBox2.Text
        System.IO.File.WriteAllText(System.IO.Path.Combine(Application.StartupPath, "search.fcs"), MDIParent1.search)
        Me.Close()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub HelpDialog(ByVal sender As Object, ByVal hlpevent As HelpEventArgs) Handles MyBase.HelpRequested
        MsgBox("You can change your home page and search page to your custom one here.", MsgBoxStyle.Information, "Help")
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If MsgBox("Do you want to set all options to default?", MsgBoxStyle.YesNo) = Windows.Forms.DialogResult.Yes Then
            TextBox1.Text = "https://xfatching.pages.dev/si/"
            TextBox2.Text = "https://www.google.com"
        End If
    End Sub
End Class