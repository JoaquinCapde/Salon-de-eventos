Public Class Full
    Inherits Catering
    Public Const Valor_Animacion = 18000
    Private _Animaciones As Integer

    Public Property Animaciones As Integer
        Get
            Return _Animaciones
        End Get
        Set(value As Integer)
            If value > 0 Then
                _Animaciones = value
            End If
        End Set
    End Property

    Public Sub New(Animaciones As Integer)
        Me.Animaciones = Animaciones
    End Sub

    Public Sub New()

    End Sub

    Public Overrides Function Valor() As Integer
        Dim costo As Integer = MyBase.Valor()
        costo += Me.Animaciones * Valor_Animacion
        Return costo
    End Function
End Class
