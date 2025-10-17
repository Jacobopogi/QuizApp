Public Class Form1

    Dim questions() As String = {
        "Ang paboritong gawin ni amare?",
        "1+1?",
        "babaero ba si amare?",
        "naka ilang bembang na si amare sa bh namin?",
        "ilang babae na inuwi nya?",
        "ano favorite position niya?",
        "maingay ba sila?",
        "mabait ba si jacobo?",
        "babaero ba siya?",
        "loyal ba siya?"
    }

    Dim answers() As String = {
        "mambabae",
        "pandesal",
        "oo",
        "10",
        "7",
        "doggy",
        "oo",
        "oo",
        "hindi",
        "oo"
    }

    Dim currentQuestion As Integer = 0
    Dim score As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowQuestion()
    End Sub

    Private Sub ShowQuestion()
        If currentQuestion < questions.Length Then
            lblQuestion.Text = "Q" & (currentQuestion + 1).ToString() & ": " & questions(currentQuestion)
            txtAnswer.Text = ""
            txtAnswer.Focus()
            lblFeedback.Text = ""
        Else
            lblQuestion.Text = "Quiz Complete!"
            btnSubmit.Enabled = False
            txtAnswer.Enabled = False
            lblFeedback.Text = "Final Score: " & score & " out of " & questions.Length
        End If
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim userAnswer As String = txtAnswer.Text.Trim().ToLower()

        If userAnswer = answers(currentQuestion) Then
            lblFeedback.Text = "Correct!"
            score += 1
        Else
            lblFeedback.Text = "Wrong! Correct answer: " & answers(currentQuestion)
        End If

        currentQuestion += 1
        lblScore.Text = "Score: " & score
        ShowQuestion()
    End Sub
End Class
