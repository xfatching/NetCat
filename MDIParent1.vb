Imports System.Windows.Forms

Public Class MDIParent1

    Public xfatching As String = "xfatching.pages.dev"
    Public home As String = System.IO.File.ReadAllText(System.IO.Path.Combine(Application.StartupPath, "home.fcs"))
    Public search As String = System.IO.File.ReadAllText(System.IO.Path.Combine(Application.StartupPath, "search.fcs"))
    Public classictoolbar As Boolean = System.IO.File.ReadAllText(System.IO.Path.Combine(Application.StartupPath, "toolbar.fcs"))

    Private Sub ShowNewForm(ByVal sender As Object, ByVal e As EventArgs) Handles NewToolStripButton.Click, NewWindowToolStripMenuItem.Click
        ' Create a new instance of the child form.
        Dim ChildForm As New System.Windows.Forms.Form
        ' Make it a child of this MDI form before showing it.
        ChildForm.MdiParent = Me

        m_ChildFormNumber += 1
        ChildForm.Text = "Window " & m_ChildFormNumber

        ChildForm.Show()
    End Sub

    Private Sub OpenFile(ByVal sender As Object, ByVal e As EventArgs) Handles OpenToolStripMenuItem.Click, OpenToolStripButton.Click
        'Dim OpenFileDialog As New OpenFileDialog
        'OpenFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        'OpenFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*"
        'If (OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
        '    Dim FileName As String = OpenFileDialog.FileName
        '    ' TODO: Add code here to open the file.
        'End If
        Dim OpenFileDialog As New Form3
        OpenFileDialog.ShowDialog()
    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles SaveAsToolStripMenuItem.Click
        Dim SaveFileDialog As New SaveFileDialog
        SaveFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        SaveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*" 

        If (SaveFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK) Then
            Dim FileName As String = SaveFileDialog.FileName
            ' TODO: Add code here to save the current contents of the form to a file.
        End If
    End Sub


    Private Sub ExitToolsStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub CutToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CutToolStripMenuItem.Click, ToolStripButton13.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            ChildForm.WebBrowser1.Document.ExecCommand("Cut", False, Nothing)
        End If
    End Sub

    Private Sub CopyToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CopyToolStripMenuItem.Click, ToolStripButton14.Click
        ' Use My.Computer.Clipboard to insert the selected text or images into the clipboard
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            ChildForm.WebBrowser1.Document.ExecCommand("Copy", False, Nothing)
        End If
    End Sub

    Private Sub PasteToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles PasteToolStripMenuItem.Click, ToolStripButton15.Click
        'Use My.Computer.Clipboard.GetText() or My.Computer.Clipboard.GetData to retrieve information from the clipboard.
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            ChildForm.WebBrowser1.Document.ExecCommand("Paste", False, Nothing)
        End If
    End Sub

    Private Sub ToolBarToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ToolBarToolStripMenuItem.Click
        Me.ToolStrip.Visible = Me.ToolBarToolStripMenuItem.Checked

        Dim ctbp As String = System.IO.Path.Combine(Application.StartupPath, "toolbar.fcs")
        Dim booleantext As String = ToolBarToolStripMenuItem.Checked
        System.IO.File.WriteAllText(ctbp, booleantext)
    End Sub

    Private Sub StatusBarToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles StatusBarToolStripMenuItem.Click
        Me.StatusStrip.Visible = Me.StatusBarToolStripMenuItem.Checked
    End Sub

    Private Sub CascadeToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CascadeToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.Cascade)
    End Sub

    Private Sub TileVerticalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles TileVerticalToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.TileVertical)
    End Sub

    Private Sub TileHorizontalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles TileHorizontalToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.TileHorizontal)
    End Sub

    Private Sub ArrangeIconsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ArrangeIconsToolStripMenuItem.Click
        Me.LayoutMdi(MdiLayout.ArrangeIcons)
    End Sub

    Private Sub CloseAllToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles CloseAllToolStripMenuItem.Click, Me.FormClosing
        ' Close all child forms of the parent.
        For Each ChildForm As Form In Me.MdiChildren
            ChildForm.Close()
        Next
    End Sub

    Private m_ChildFormNumber As Integer

    Private Sub MDIParent1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ToolBarToolStripMenuItem.Checked = classictoolbar
        Me.ToolStrip.Visible = Me.ToolBarToolStripMenuItem.Checked

        NewPage(home)
    End Sub

    Public Sub NewPage(ByVal Url As String)
        ' Create a new instance of the child form.
        Dim ChildForm As New PageViewerForm
        ' Make it a child of this MDI form before showing it.
        ChildForm.MdiParent = Me

        ChildForm.WebBrowser1.Url = New Uri(Url)

        ChildForm.Show()
        ChildForm.WindowState = FormWindowState.Maximized
        ChildForm.Text = ChildForm.WebBrowser1.DocumentTitle

        ToolStripTextBox1.Text = Url
    End Sub

    Public Sub ChangePage(ByVal Url As String)
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            ChildForm.WebBrowser1.Url = New Uri(Url)
            ToolStripTextBox1.Text = Url
        End If
    End Sub

    Private Sub ToolStripTextBox1_KeyDown(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ToolStripTextBox1.KeyDown
        If e.KeyCode = Keys.Enter Then
            UrlReturn()
        End If
    End Sub

    Private Sub UrlReturn()
        ChangePage(ToolStripTextBox1.Text)
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        UrlReturn()
    End Sub

    Public Sub RenameMainForm(ByVal Title As String)
        Me.Text = "Browser [" & Title & "]"
    End Sub

    Private Sub HomeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles HomeToolStripMenuItem.Click, ToolStripButton7.Click
        ChangePage(home)
    End Sub

    Private Sub NewToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles NewToolStripMenuItem.Click
        NewPage("about:blank")
        SinglepageOrMultipage()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        Dim ActiveChild1 As Form = Me.ActiveMdiChild

        If Not Me.MdiChildren.Length > 0 Then
            NewPage("about:Blank")
        End If

        If ActiveChild1 IsNot Nothing AndAlso TypeOf ActiveChild1 Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild1, PageViewerForm)
            If ChildForm.WebBrowser1.Url IsNot Nothing Then
                If Not ToolStripTextBox1.Focused Then
                    ToolStripTextBox1.Text = ChildForm.WebBrowser1.Url.ToString()
                End If
            End If

            If DocumentTitleToolStripMenuItem.Checked = True Then
                ChildForm.ControlBox = True
                Me.Text = "NetCat"
            Else
                ChildForm.ControlBox = False
                Me.Text = ""
            End If

            If ChildForm.WebBrowser1.CanGoBack = True Then
                ToolStripMenuItem1.Enabled = True
                ToolStripMenuItem4.Enabled = True
                ToolStripButton6.Enabled = True
            Else
                ToolStripMenuItem1.Enabled = False
                ToolStripMenuItem4.Enabled = False
                ToolStripButton6.Enabled = False
            End If

            If ChildForm.WindowState = FormWindowState.Normal Then
                MultipageToolStripMenuItem.Checked = True
                Me.Text = ""
                Me.ShowIcon = False
            Else
                MultipageToolStripMenuItem.Checked = False
                Me.Text = "NetCat"
                Me.ShowIcon = True
            End If

            If ChildForm.WebBrowser1.CanGoForward = True Then
                ToolStripMenuItem2.Enabled = True
                ToolStripMenuItem3.Enabled = True
                ToolStripButton5.Enabled = True
            Else
                ToolStripMenuItem2.Enabled = False
                ToolStripMenuItem3.Enabled = False
                ToolStripButton5.Enabled = False
            End If

            If IsAnythingSelected(ChildForm.WebBrowser1) = True Then
                CutToolStripMenuItem.Enabled = True
                CopyToolStripMenuItem.Enabled = True
                PasteToolStripMenuItem.Enabled = True
                ToolStripButton13.Enabled = True
                ToolStripButton14.Enabled = True
                ToolStripButton15.Enabled = True
            Else
                CutToolStripMenuItem.Enabled = False
                CopyToolStripMenuItem.Enabled = False
                PasteToolStripMenuItem.Enabled = False
                ToolStripButton13.Enabled = False
                ToolStripButton14.Enabled = False
                ToolStripButton15.Enabled = False
            End If
        End If
    End Sub

    Private Sub SelectAllToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SelectAllToolStripMenuItem.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            ChildForm.WebBrowser1.Document.ExecCommand("SelectAll", False, Nothing)
        End If
    End Sub

    Public Function IsAnythingSelected(ByVal wb As WebBrowser) As Boolean
        If wb.Document IsNot Nothing Then
            Try
                Dim doc As Object = wb.Document.DomDocument
                If doc IsNot Nothing AndAlso Not IsDBNull(doc.selection) Then
                    Dim selection As Object = doc.Selection
                    If selection.type = "Text" Then
                        Dim range As Object = doc.Selection.CreateRange()
                        If range IsNot Nothing AndAlso range.Text IsNot Nothing AndAlso range.Text.Length > 0 Then
                            Return True
                        End If
                    End If
                End If
            Catch ex As Exception
                Return False
            End Try
        End If
    End Function

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click, RefreshToolStripMenuItem.Click, ToolStripButton17.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            ChildForm.WebBrowser1.Refresh()
        End If
    End Sub

    Public Sub SinglepageOrMultipage()
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            If Me.MdiChildren.Length > 1 Then
                ChildForm.WindowState = FormWindowState.Normal
            Else
                ChildForm.WindowState = FormWindowState.Maximized
            End If
        End If
    End Sub

    Public Sub PageViewClosing()
        Dim ActiveChild As Form = ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)
            If Me.MdiChildren.Length > 1 Then

                ChildForm.WindowState = FormWindowState.Normal
            Else
                If MdiChildren.Length > 0 Then
                    'Do nothing
                Else
                    ' Create a new instance of the child form.
                    Dim ChildForm1 As New PageViewerForm
                    ' Make it a child of this MDI form before showing it.
                    ChildForm1.MdiParent = Me

                    ChildForm1.WebBrowser1.Url = New Uri("about:Blank")

                    ChildForm1.Show()
                    ChildForm1.WindowState = FormWindowState.Maximized
                    ChildForm1.Text = ChildForm.WebBrowser1.DocumentTitle

                    ToolStripTextBox1.Text = "about:Blank"
                End If
                ChildForm.WindowState = FormWindowState.Maximized
            End If
        End If
    End Sub

    Private Sub OptionsToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OptionsToolStripMenuItem1.Click
        Dim OptionsDialog As New Form2
        OptionsDialog.ShowDialog()
    End Sub

    Private Sub SearchToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles SearchToolStripMenuItem1.Click, ToolStripButton8.Click
        ChangePage(search)
    End Sub

    Private Sub DocumentTitleToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DocumentTitleToolStripMenuItem.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)

            If DocumentTitleToolStripMenuItem.Checked = True Then
                DocumentTitleToolStripMenuItem.Checked = False
                ChildForm.Text = ChildForm.WebBrowser1.DocumentTitle
            Else
                DocumentTitleToolStripMenuItem.Checked = True
                ChildForm.Text = ""
            End If
        End If
    End Sub

    Private Sub MultipageToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MultipageToolStripMenuItem.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)

            If MultipageToolStripMenuItem.Checked = False Then
                MultipageToolStripMenuItem.Checked = True
                ChildForm.WindowState = FormWindowState.Normal
            Else
                MultipageToolStripMenuItem.Checked = False
                ChildForm.WindowState = FormWindowState.Maximized
            End If
        End If
    End Sub

    Private Sub ToolStripMenuItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click, ToolStripMenuItem4.Click, ToolStripButton6.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)

            ChildForm.WebBrowser1.GoBack()
        End If
    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click, ToolStripMenuItem3.Click, ToolStripButton5.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)

            ChildForm.WebBrowser1.GoForward()
        End If
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton3.Click, StopDocumentToolStripMenuItem.Click, ToolStripButton16.Click
        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)

            ChildForm.WebBrowser1.Stop()
        End If
    End Sub

    Private Sub FavoritesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FavoritesToolStripMenuItem.Click, ToolStripButton9.Click
        FavoritesManager()
    End Sub

    Private Sub AddToFavoritesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AddToFavoritesToolStripMenuItem.Click, ToolStripButton10.Click

        Dim ActiveChild As Form = Me.ActiveMdiChild

        If ActiveChild IsNot Nothing AndAlso TypeOf ActiveChild Is PageViewerForm Then
            Dim ChildForm As PageViewerForm = CType(ActiveChild, PageViewerForm)

            Dim NewFavorites As New Form5
            Dim FavoriteUrl As String = ChildForm.WebBrowser1.Url.ToString()
            Dim FavoriteName As String = ChildForm.WebBrowser1.DocumentTitle
            NewFavorites.TextBox1.Text = FavoriteUrl
            NewFavorites.TextBox2.Text = FavoriteName
            NewFavorites.ShowDialog()
        End If
    End Sub

    Public Sub FavoritesManager()
        Dim FavoritesProperties As New Form4
        FavoritesProperties.ShowDialog()
    End Sub

    Private Sub AboutToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        Dim AboutBox As New Form6
        AboutBox.ShowDialog()
    End Sub

    Private Sub IndexToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles IndexToolStripMenuItem.Click
        MsgBox("Working in progress!", MsgBoxStyle.Information, "Help")
    End Sub
End Class
