Public Class Catering
    Inherits Evento
    Public Const Valor_MenuBasico = 5000
    Public Const Valor_MenuPremium = 11000
    Private _Menu As Char

    Public Property Menu As Char
        Get
            Return _Menu
        End Get
        Set(value As Char)
            _Menu = value
        End Set
    End Property

    Public Sub New(menu As Char)
        Me.Menu = menu
    End Sub

    Public Sub New()

    End Sub

    Public Overrides Function Valor() As Integer
        Dim costo As Integer = MyBase.Valor()

        If Me.Menu = "B" Then
            costo += Me.Invitados * Valor_MenuBasico
        ElseIf Me.Menu = "P" Then
            costo += Me.Invitados * Valor_MenuPremium
        End If

        Return costo
    End Function
End Class
