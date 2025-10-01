Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim evento1 As Evento

            If rdbEvento.Checked Then
                evento1 = New Evento(txtNombre.Text,
                                 CInt(txtInvitados.Text),
                                 CInt(txtHoras.Text),
                                 ckbMozos.Checked,
                                 If(rdbViernes.Checked, "V"c,
                                    If(rdbSabado.Checked, "S"c, "D"c)))

            ElseIf rdbCatering.Checked Then
                Dim menu As Char = If(rdbBasico.Checked, "B"c, "P"c)
                evento1 = New Catering(menu) With {
                .Nombre = txtNombre.Text,
                .Invitados = CInt(txtInvitados.Text),
                .Horas = CInt(txtHoras.Text),
                .Mozos = ckbMozos.Checked,
                .Dia = If(rdbViernes.Checked, "V"c,
                          If(rdbSabado.Checked, "S"c, "D"c))
            }

            ElseIf rdbFull.Checked Then
                Dim menu As Char = If(rdbBasico.Checked, "B"c, "P"c)
                evento1 = New Full(CInt(txtAnimaciones.Text)) With {
                .Nombre = txtNombre.Text,
                .Invitados = CInt(txtInvitados.Text),
                .Horas = CInt(txtHoras.Text),
                .Mozos = ckbMozos.Checked,
                .Dia = If(rdbViernes.Checked, "V"c,
                          If(rdbSabado.Checked, "S"c, "D"c)),
                .Menu = menu
            }
            Else
                MessageBox.Show("Seleccione un tipo de evento.")
                Exit Sub
            End If

            lstReservas.Items.Add(evento1.Datos())

        Catch ex As Exception
            MessageBox.Show("Error en la carga de datos: " & ex.Message)
        End Try
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        End
    End Sub
End Class
