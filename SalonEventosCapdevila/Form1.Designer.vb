<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        gpbViaje = New GroupBox()
        rdbDomingo = New RadioButton()
        rdbSabado = New RadioButton()
        rdbViernes = New RadioButton()
        Label1 = New Label()
        txtHoras = New TextBox()
        txtInvitados = New TextBox()
        txtNombre = New TextBox()
        ckbMozos = New CheckBox()
        lblCantHoras = New Label()
        lblCantInvitados = New Label()
        lblNombre = New Label()
        Button1 = New Button()
        Button2 = New Button()
        gpbCatering = New GroupBox()
        rdbPremium = New RadioButton()
        rdbBasico = New RadioButton()
        gpbFull = New GroupBox()
        txtAnimaciones = New TextBox()
        Label2 = New Label()
        GroupBox1 = New GroupBox()
        rdbFull = New RadioButton()
        rdbCatering = New RadioButton()
        rdbEvento = New RadioButton()
        lstReservas = New ListBox()
        ListBox2 = New ListBox()
        Label3 = New Label()
        gpbViaje.SuspendLayout()
        gpbCatering.SuspendLayout()
        gpbFull.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' gpbViaje
        ' 
        gpbViaje.BackColor = SystemColors.ActiveBorder
        gpbViaje.Controls.Add(rdbDomingo)
        gpbViaje.Controls.Add(rdbSabado)
        gpbViaje.Controls.Add(rdbViernes)
        gpbViaje.Controls.Add(Label1)
        gpbViaje.Controls.Add(txtHoras)
        gpbViaje.Controls.Add(txtInvitados)
        gpbViaje.Controls.Add(txtNombre)
        gpbViaje.Controls.Add(ckbMozos)
        gpbViaje.Controls.Add(lblCantHoras)
        gpbViaje.Controls.Add(lblCantInvitados)
        gpbViaje.Controls.Add(lblNombre)
        gpbViaje.Location = New Point(12, 120)
        gpbViaje.Name = "gpbViaje"
        gpbViaje.Size = New Size(363, 214)
        gpbViaje.TabIndex = 0
        gpbViaje.TabStop = False
        gpbViaje.Text = "Viaje"
        ' 
        ' rdbDomingo
        ' 
        rdbDomingo.AutoSize = True
        rdbDomingo.Location = New Point(223, 174)
        rdbDomingo.Name = "rdbDomingo"
        rdbDomingo.Size = New Size(75, 19)
        rdbDomingo.TabIndex = 11
        rdbDomingo.TabStop = True
        rdbDomingo.Text = "Domingo"
        rdbDomingo.UseVisualStyleBackColor = True
        ' 
        ' rdbSabado
        ' 
        rdbSabado.AutoSize = True
        rdbSabado.Location = New Point(223, 149)
        rdbSabado.Name = "rdbSabado"
        rdbSabado.Size = New Size(64, 19)
        rdbSabado.TabIndex = 10
        rdbSabado.TabStop = True
        rdbSabado.Text = "Sabado"
        rdbSabado.UseVisualStyleBackColor = True
        ' 
        ' rdbViernes
        ' 
        rdbViernes.AutoSize = True
        rdbViernes.Location = New Point(223, 124)
        rdbViernes.Name = "rdbViernes"
        rdbViernes.Size = New Size(63, 19)
        rdbViernes.TabIndex = 9
        rdbViernes.TabStop = True
        rdbViernes.Text = "Viernes"
        rdbViernes.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(15, 147)
        Label1.Name = "Label1"
        Label1.Size = New Size(186, 15)
        Label1.TabIndex = 8
        Label1.Text = "Dia en el que se realizara el evento"
        ' 
        ' txtHoras
        ' 
        txtHoras.Location = New Point(200, 88)
        txtHoras.Name = "txtHoras"
        txtHoras.Size = New Size(37, 23)
        txtHoras.TabIndex = 7
        ' 
        ' txtInvitados
        ' 
        txtInvitados.Location = New Point(200, 61)
        txtInvitados.Name = "txtInvitados"
        txtInvitados.Size = New Size(150, 23)
        txtInvitados.TabIndex = 6
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(200, 32)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(150, 23)
        txtNombre.TabIndex = 5
        ' 
        ' ckbMozos
        ' 
        ckbMozos.AutoSize = True
        ckbMozos.Location = New Point(253, 93)
        ckbMozos.Name = "ckbMozos"
        ckbMozos.Size = New Size(97, 19)
        ckbMozos.TabIndex = 4
        ckbMozos.Text = "Incluir Mozos"
        ckbMozos.UseVisualStyleBackColor = True
        ' 
        ' lblCantHoras
        ' 
        lblCantHoras.AutoSize = True
        lblCantHoras.Location = New Point(15, 91)
        lblCantHoras.Name = "lblCantHoras"
        lblCantHoras.Size = New Size(106, 15)
        lblCantHoras.TabIndex = 3
        lblCantHoras.Text = "Cantidad de horas:"
        ' 
        ' lblCantInvitados
        ' 
        lblCantInvitados.AutoSize = True
        lblCantInvitados.Location = New Point(15, 62)
        lblCantInvitados.Name = "lblCantInvitados"
        lblCantInvitados.Size = New Size(125, 15)
        lblCantInvitados.TabIndex = 2
        lblCantInvitados.Text = "Cantidad de invitados:"
        ' 
        ' lblNombre
        ' 
        lblNombre.AutoSize = True
        lblNombre.Location = New Point(15, 35)
        lblNombre.Name = "lblNombre"
        lblNombre.Size = New Size(54, 15)
        lblNombre.TabIndex = 1
        lblNombre.Text = "Nombre:"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        Button1.Location = New Point(12, 340)
        Button1.Name = "Button1"
        Button1.Size = New Size(363, 39)
        Button1.TabIndex = 1
        Button1.Text = "CONFIRMAR RESERVA"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(255), CByte(255), CByte(128))
        Button2.Location = New Point(391, 340)
        Button2.Name = "Button2"
        Button2.Size = New Size(165, 39)
        Button2.TabIndex = 2
        Button2.Text = "CANCELAR"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' gpbCatering
        ' 
        gpbCatering.BackColor = SystemColors.ActiveBorder
        gpbCatering.Controls.Add(rdbPremium)
        gpbCatering.Controls.Add(rdbBasico)
        gpbCatering.Location = New Point(391, 120)
        gpbCatering.Name = "gpbCatering"
        gpbCatering.Size = New Size(165, 106)
        gpbCatering.TabIndex = 3
        gpbCatering.TabStop = False
        gpbCatering.Text = "Catering"
        ' 
        ' rdbPremium
        ' 
        rdbPremium.AutoSize = True
        rdbPremium.Location = New Point(48, 61)
        rdbPremium.Name = "rdbPremium"
        rdbPremium.Size = New Size(74, 19)
        rdbPremium.TabIndex = 13
        rdbPremium.TabStop = True
        rdbPremium.Text = "Premium"
        rdbPremium.UseVisualStyleBackColor = True
        ' 
        ' rdbBasico
        ' 
        rdbBasico.AutoSize = True
        rdbBasico.Location = New Point(48, 36)
        rdbBasico.Name = "rdbBasico"
        rdbBasico.Size = New Size(59, 19)
        rdbBasico.TabIndex = 12
        rdbBasico.TabStop = True
        rdbBasico.Text = "Basico"
        rdbBasico.UseVisualStyleBackColor = True
        ' 
        ' gpbFull
        ' 
        gpbFull.BackColor = SystemColors.ActiveBorder
        gpbFull.Controls.Add(txtAnimaciones)
        gpbFull.Controls.Add(Label2)
        gpbFull.Location = New Point(391, 228)
        gpbFull.Name = "gpbFull"
        gpbFull.Size = New Size(165, 106)
        gpbFull.TabIndex = 4
        gpbFull.TabStop = False
        gpbFull.Text = "Full"
        ' 
        ' txtAnimaciones
        ' 
        txtAnimaciones.Location = New Point(103, 60)
        txtAnimaciones.Name = "txtAnimaciones"
        txtAnimaciones.Size = New Size(41, 23)
        txtAnimaciones.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(11, 37)
        Label2.Name = "Label2"
        Label2.Size = New Size(143, 30)
        Label2.TabIndex = 0
        Label2.Text = "Cantidad de Animaciones" & vbCrLf & "a contratar"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Yellow
        GroupBox1.Controls.Add(rdbFull)
        GroupBox1.Controls.Add(rdbCatering)
        GroupBox1.Controls.Add(rdbEvento)
        GroupBox1.ForeColor = SystemColors.ControlText
        GroupBox1.Location = New Point(391, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(165, 106)
        GroupBox1.TabIndex = 14
        GroupBox1.TabStop = False
        GroupBox1.Text = "Catering"
        ' 
        ' rdbFull
        ' 
        rdbFull.AutoSize = True
        rdbFull.Location = New Point(48, 73)
        rdbFull.Name = "rdbFull"
        rdbFull.Size = New Size(44, 19)
        rdbFull.TabIndex = 14
        rdbFull.TabStop = True
        rdbFull.Text = "Full"
        rdbFull.UseVisualStyleBackColor = True
        ' 
        ' rdbCatering
        ' 
        rdbCatering.AutoSize = True
        rdbCatering.Location = New Point(48, 48)
        rdbCatering.Name = "rdbCatering"
        rdbCatering.Size = New Size(70, 19)
        rdbCatering.TabIndex = 13
        rdbCatering.TabStop = True
        rdbCatering.Text = "Catering"
        rdbCatering.UseVisualStyleBackColor = True
        ' 
        ' rdbEvento
        ' 
        rdbEvento.AutoSize = True
        rdbEvento.Location = New Point(48, 23)
        rdbEvento.Name = "rdbEvento"
        rdbEvento.Size = New Size(61, 19)
        rdbEvento.TabIndex = 12
        rdbEvento.TabStop = True
        rdbEvento.Text = "Evento"
        rdbEvento.UseVisualStyleBackColor = True
        ' 
        ' lstReservas
        ' 
        lstReservas.FormattingEnabled = True
        lstReservas.ItemHeight = 15
        lstReservas.Location = New Point(12, 385)
        lstReservas.Name = "lstReservas"
        lstReservas.Size = New Size(544, 94)
        lstReservas.TabIndex = 17
        ' 
        ' ListBox2
        ' 
        ListBox2.FormattingEnabled = True
        ListBox2.ItemHeight = 15
        ListBox2.Location = New Point(12, 9)
        ListBox2.Name = "ListBox2"
        ListBox2.Size = New Size(363, 109)
        ListBox2.TabIndex = 18
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Arial", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        Label3.Location = New Point(43, 37)
        Label3.Name = "Label3"
        Label3.Size = New Size(277, 45)
        Label3.TabIndex = 19
        Label3.Text = "Seleccion el tipo de reserva que desea realizar" & vbCrLf & "y complete los datos correspondientes" & vbCrLf & "Para finalizar, presione ""CONFIRMAR RESERVA"""
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(568, 533)
        Controls.Add(Label3)
        Controls.Add(ListBox2)
        Controls.Add(lstReservas)
        Controls.Add(GroupBox1)
        Controls.Add(gpbFull)
        Controls.Add(gpbCatering)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(gpbViaje)
        Name = "Form1"
        Text = "Form1"
        gpbViaje.ResumeLayout(False)
        gpbViaje.PerformLayout()
        gpbCatering.ResumeLayout(False)
        gpbCatering.PerformLayout()
        gpbFull.ResumeLayout(False)
        gpbFull.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents gpbViaje As GroupBox
    Friend WithEvents lblCantInvitados As Label
    Friend WithEvents lblNombre As Label
    Friend WithEvents lblCantHoras As Label
    Friend WithEvents rdbDomingo As RadioButton
    Friend WithEvents rdbSabado As RadioButton
    Friend WithEvents rdbViernes As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents txtHoras As TextBox
    Friend WithEvents txtInvitados As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents ckbMozos As CheckBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents gpbCatering As GroupBox
    Friend WithEvents rdbPremium As RadioButton
    Friend WithEvents rdbBasico As RadioButton
    Friend WithEvents gpbFull As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtAnimaciones As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rdbFull As RadioButton
    Friend WithEvents rdbCatering As RadioButton
    Friend WithEvents rdbEvento As RadioButton
    Friend WithEvents lstReservas As ListBox
    Friend WithEvents ListBox2 As ListBox
    Friend WithEvents Label3 As Label

End Class
