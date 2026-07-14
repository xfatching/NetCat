Public Class FavoritesItem
    Private _name As String
    Private _url As String

    Public Property Name() As String
        Get
            Return _name
        End Get
        Set(ByVal value As String)
            _name = value
        End Set
    End Property

    Public Property Url() As String
        Get
            Return _url
        End Get
        Set(ByVal value As String)
            _url = value
        End Set
    End Property

    Public Overrides Function ToString() As String
        Return _name
    End Function
End Class
