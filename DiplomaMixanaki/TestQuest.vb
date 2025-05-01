Module TestQuest
    Sub Test_Start(ErwthshLink() As Erwthsh)
        Dim checkAnswers(ErwthshLink.Count - 1)() As Object
        Dim index As Integer = 0
        For Each Erwthsh As Erwthsh In ErwthshLink
            Console.Clear()
            Test_Quest(Erwthsh)
            Console.WriteLine()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("Απαντήσεις:")
            Console.ResetColor()
            Console.WriteLine()
            Test_Answers(Erwthsh)

            checkAnswers(index) = New Object() {Erwthsh, Int(Console.ReadLine) - 1}
            index += 1
        Next
        Check_answers(checkAnswers)
    End Sub
    Sub Test_Quest(ErwthshLink As Erwthsh)
        Console.Clear()
        Console.WriteLine()
        Console.WriteLine("---------------------------------------------/ Ερώτηση: " & ErwthshLink.NumQuest & " \---------------------------------------------------------")
        Console.WriteLine()
        Console.ForegroundColor = ConsoleColor.Cyan
        Console.WriteLine(ErwthshLink.Question)
        Console.ResetColor()
        Console.WriteLine()
        Console.WriteLine("---------------------------------------------------------------------------------------------------------------------")

    End Sub
    Sub Test_Answers(ErwthshLink As Erwthsh)
        For i = 0 To ErwthshLink.Apanthseis.Count - 1
            Console.WriteLine(i + 1 & ") " & ErwthshLink.Apanthseis(i).Apanthsh)
        Next
    End Sub
    Sub Check_answers(AnswersLink()() As Object)
        Dim Lathos, Swstes As Integer
        For i = 0 To AnswersLink.Count - 1
            If DirectCast(AnswersLink(i)(0), Erwthsh).Search_Correct = AnswersLink(i)(1) Then
                Swstes += 1
            Else
                Lathos += 1
            End If
        Next
        Console.Clear()
        Console.WriteLine("------------ / Αποτελέσματα \-------------")
        Console.ForegroundColor = ConsoleColor.Cyan
        Console.WriteLine("Ερωτήσεις: " & AnswersLink.Count)
        Console.ForegroundColor = ConsoleColor.Green
        Console.WriteLine("Σωστές: " & Swstes)
        Console.ForegroundColor = ConsoleColor.DarkRed
        Console.WriteLine("Λάθος: " & Lathos)
        If Lathos <= 3 Then
            Console.ForegroundColor = ConsoleColor.DarkGreen
            Console.WriteLine("Αποτέλεσμα: Πέρασες!")
        ElseIf Lathos > 3 Then
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine("Αποτέλεσμα: Δεν Πέρασες!")
        End If
        Console.ResetColor()
        Console.WriteLine("--------------------------------------")
        Console.ReadLine()
        For i = 0 To AnswersLink.Count - 1
            Test_Quest(AnswersLink(i)(0))
            Console.WriteLine()
            If DirectCast(AnswersLink(i)(0), Erwthsh).Search_Correct = AnswersLink(i)(1) Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine("Απάντησες: " & DirectCast(AnswersLink(i)(0), Erwthsh).Apanthseis(AnswersLink(i)(1)).Apanthsh & " (" & Char.ConvertFromUtf32(&H2713) & ")")
                Console.WriteLine()
                Console.ResetColor()
            Else
                Console.ForegroundColor = ConsoleColor.Red
                Console.WriteLine("Απάντησες: " & DirectCast(AnswersLink(i)(0), Erwthsh).Apanthseis(AnswersLink(i)(1)).Apanthsh & " (" & Char.ConvertFromUtf32(&H2717) & ")")
                Console.WriteLine()
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine("H Σωστη απάντηση είναι: " & DirectCast(AnswersLink(i)(0), Erwthsh).Apanthseis(DirectCast(AnswersLink(i)(0), Erwthsh).Search_Correct).Apanthsh & " (" & Char.ConvertFromUtf32(&H2713) & ")")
                Console.ResetColor()
                Console.ReadLine()
            End If

        Next

    End Sub
End Module