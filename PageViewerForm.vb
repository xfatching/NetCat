Imports System.Net
Imports System.Drawing

Public Class PageViewerForm

    Private Sub PageViewerForm_Closing(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.FormClosing
        MDIParent1.PageViewClosing()

        Dim ActiveChild As Form = MDIParent1.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            For Each ChildForm As Form In MDIParent1.MdiChildren
                If MDIParent1.MdiChildren.Length > 2 Then
                    ChildForm.WindowState = FormWindowState.Normal
                Else
                    ChildForm.WindowState = FormWindowState.Maximized
                End If
            Next
        End If

        If MDIParent1.MdiChildren.Length = 0 Then
            MDIParent1.NewPage("about:Blank")
        End If
    End Sub

    Private Sub WebBrowser1_DocumentCompleted(ByVal sender As System.Object, ByVal e As System.Windows.Forms.WebBrowserDocumentCompletedEventArgs) Handles WebBrowser1.DocumentCompleted
        If e.Url.ToString() = WebBrowser1.Url.ToString() AndAlso WebBrowser1.ReadyState = WebBrowserReadyState.Complete Then
            'MDIParent1.RenameMainForm(Me.Text)
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If WebBrowser1.Document IsNot Nothing Then
            If Me.Text <> WebBrowser1.DocumentTitle Then
                Me.Text = WebBrowser1.DocumentTitle
                Favicon()
            End If
        End If
    End Sub

    Private Sub Favicon()
        Dim icon As String = ""

        If WebBrowser1.Document IsNot Nothing Then
            Dim links As HtmlElementCollection = WebBrowser1.Document.GetElementsByTagName("link")
            For Each link As HtmlElement In links
                Dim rel As String = link.GetAttribute("rel").ToLower()
                If rel.Contains("icon") Then
                    icon = link.GetAttribute("href")
                    Exit For
                End If
            Next
        End If

        If String.IsNullOrEmpty(icon) AndAlso WebBrowser1.Url IsNot Nothing Then
            icon = WebBrowser1.Url.Scheme & "://" & UriPartial.Authority & "/favicon.ico"
        End If

        If Not String.IsNullOrEmpty(icon) Then
            Try
                Dim absoluteUri As New Uri(WebBrowser1.Url, icon)

                Dim request As WebRequest = WebRequest.Create(absoluteUri)
                Dim response As WebResponse = request.GetResponse()

                Using stream As System.IO.Stream = response.GetResponseStream()
                    Me.Icon = New Icon(stream)
                End Using
            Catch ex As Exception

            End Try
        End If
    End Sub

    Public Function IsAnythingSelected(ByVal wb As WebBrowser) As Boolean
        If wb.Document IsNot Nothing Then
            Dim doc As Object = wb.Document.DomDocument
            Dim selection As Object = doc.Selection
            Dim range As Object = doc.Selection.CreateRange()

            If range IsNot Nothing AndAlso range.Text IsNot Nothing AndAlso range.Text.Length > 0 Then
                Return True
            End If
        End If
        Return False
    End Function

    Private Sub PageViewerForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Icon = Form1.Icon
        Favicon()

        Dim ActiveChild As Form = MDIParent1.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            If Me.MdiChildren.Length > 1 Then

                ChildForm.WindowState = FormWindowState.Normal
            Else
                If MDIParent1.MdiChildren.Length > 0 Then
                    'Do nothing
                Else
                    MDIParent1.NewPage("about:blank")
                End If
                ChildForm.WindowState = FormWindowState.Maximized
            End If
        End If
    End Sub
End Class