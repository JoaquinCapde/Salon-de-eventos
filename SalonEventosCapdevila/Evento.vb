Public Class Evento
    Public Const Valor_Hora = 6000
    Public Const Valor_Mozo = 3000

    Private _Nombre As String
    Private _Invitados As Integer
    Private _Horas As Integer
    Private _Mozos As Boolean
    Private _Dia As Char

    Public Property Nombre As String
        Get
            Return _Nombre
        End Get
        Set(value As String)
            _Nombre = value
        End Set
    End Property

    Public Property Invitados As Integer
        Get
            Return _Invitados
        End Get
        Set(value As Integer)
            If value > 0 Then
                _Invitados = value
            Else
                MsgBox("Cant. de Invitados invalida.")
            End If
        End Set
    End Property

    Public Property Horas As Integer
        Get
            Return _Horas
        End Get
        Set(value As Integer)
            If value > 0 Then
                _Horas = value
            Else
                MsgBox("Cant. de Horas invalida.")
            End If
        End Set
    End Property

    Public Property Mozos As Boolean
        Get
            Return _Mozos
        End Get
        Set(value As Boolean)
            _Mozos = value
        End Set
    End Property

    Public Property Dia As Char
        Get
            Return _Dia
        End Get
        Set(value As Char)
            _Dia = value
        End Set
    End Property

    Public Sub New(Nombre As String, Invitados As Integer, Horas As Integer, Mozos As Boolean, Dia As Char)
        Me.Nombre = Nombre
        Me.Invitados = Invitados
        Me.Horas = Horas
        Me.Mozos = Mozos
        Me.Dia = Dia
    End Sub

    Public Sub New()

    End Sub

    Public Overridable Function Valor() As Integer
        Dim Evento As Integer
        If Me.Mozos = True Then
            Evento = (Me.Horas * Valor_Hora) + (Valor_Mozo * Math.Truncate(Me.Invitados / 15))
        Else
            Evento = (Me.Horas * Valor_Hora)
        End If

        If Me.Dia = "S" Then
            Evento = Evento + (Evento * 0.8)
        ElseIf Me.Dia = "D" Then
            Evento = Evento + (Evento * 0.5)
        End If
        Return Evento
    End Function

    Public Overridable Function Datos() As String
        Return $"{Me.Nombre}  - Inv:{Me.Invitados}  - Horas:{Me.Horas}  - PRECIO $  {Valor()}"
    End Function
End Class
