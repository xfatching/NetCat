Imports System.Drawing.Text
Imports System.IO

Public NotInheritable Class SplashScreen1

    'TODO: This form can easily be set as the splash screen for the application by going to the "Application" tab
    '  of the Project Designer ("Properties" under the "Project" menu).

    Private pfc As New PrivateFontCollection()

    Private Sub FontTest(ByVal targetControl As Control, ByVal preferredFont As String, ByVal fallbackFont As String, ByVal fontSize As Integer)
        Dim testFont As New Font(preferredFont, fontSize)

        If testFont.Name.Equals(preferredFont, StringComparison.InvariantCultureIgnoreCase) Then
            targetControl.Font = testFont
        Else
            targetControl.Font = New Font(fallbackFont, fontSize)
        End If
    End Sub

    Private Sub SplashScreen1_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FontTest(Label1, "Gill Sans", "Gill Sans MT", 27.75)
    End Sub

    Private Sub SplashScreen1_Closing(ByVal sender As Object, ByVal e As System.EventArgs) Handles MyBase.FormClosing
        MDIParent1.Show()
    End Sub

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Me.Close()
    End Sub
End Class
