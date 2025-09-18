Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim computer As String = ""
        Dim radio As String = ""
        Dim hobbies As String = ""

        If RadioButton1.Checked Then
            radio = RadioButton1.Text
        ElseIf RadioButton2.Checked Then
            radio = RadioButton2.Text
        Else
            MsgBox("Please select a radio button")
            Exit Sub
        End If

        If ComboBox1.SelectedIndex <> -1 Then
            computer = ComboBox1.Text
        Else
            MsgBox("Please select from the combo box")
            Exit Sub
        End If

        Dim selecthobbies As New List(Of String)

        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is CheckBox Then
                Dim cb As CheckBox = DirectCast(ctrl, CheckBox)
                If cb.Checked Then
                    selecthobbies.Add(cb.Text)
                End If
            End If
        Next

        If selecthobbies.Count > 0 Then
            hobbies = String.Join(", ", selecthobbies)
        Else
            hobbies = "No hobbies selected"
        End If

        Label1.Text = computer
        Label2.Text = radio
        Label3.Text = hobbies

    End Sub
End Class
