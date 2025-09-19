Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim name As String = TextBox1.Text
            Dim value As Integer = Convert.ToInt32(TextBox2.Text)


            Dim discount As Double = 0.1
            Dim drink1 As Double = 120
            Dim drink2 As Double = 150
            Dim drink3 As Double = 160
            Dim drink4 As Double = 130
            Dim drink5 As Double = 170
            Dim discounted = 0

            Dim orderQuantity = 0
            If ComboBox1.SelectedItem = ("Espresso") Then
                orderQuantity = drink1 * value

                If CheckBox1.Checked Then
                    discounted = orderQuantity - orderQuantity * discount
                    Label1.Text = " Before Discount " & orderQuantity & vbCrLf & " Discounted Total " & discounted
                Else
                    Label1.Text = orderQuantity
                End If
            ElseIf ComboBox1.SelectedItem = ("Latte") Then
                orderQuantity = drink2 * value

                If CheckBox1.Checked Then
                    discounted = orderQuantity - orderQuantity * discount
                    Label1.Text = " Before Discount " & orderQuantity & vbCrLf & " Discounted Total " & discounted
                Else
                    Label1.Text = orderQuantity
                End If
            ElseIf ComboBox1.SelectedItem = ("Cappuccino") Then
                orderQuantity = drink3 * value

                If CheckBox1.Checked Then
                    discounted = orderQuantity - orderQuantity * discount
                    Label1.Text = " Before Discount " & orderQuantity & vbCrLf & " Discounted Total " & discounted
                Else
                    Label1.Text = orderQuantity
                End If
            ElseIf ComboBox1.SelectedItem = ("Americano") Then
                orderQuantity = drink4 * value

                If CheckBox1.Checked Then
                    discounted = orderQuantity - orderQuantity * discount
                    Label1.Text = " Before Discount " & orderQuantity & vbCrLf & " Discounted Total " & discounted
                Else
                    Label1.Text = orderQuantity
                End If
            ElseIf ComboBox1.SelectedItem = ("Mocha") Then
                orderQuantity = drink5 * value

                If CheckBox1.Checked Then
                    discounted = orderQuantity - orderQuantity * discount
                    Label1.Text = " Before Discount " & orderQuantity & vbCrLf & " Discounted Total " & discounted
                Else
                    Label1.Text = orderQuantity
                End If


            End If
        Catch Exeption As FormatException
            MessageBox.Show("Invalid Input Please Try Again")

        End Try
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub


    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub
End Class
