Module ReadQuest

    Sub Read_Start(ErwthshLink() As Erwthsh)
        For Each Erwthsh In ErwthshLink
            Console.Clear()
            Console.WriteLine()
            Console.WriteLine("---------------------------------------------/ Ερώτηση: " & Erwthsh.NumQuest & " \---------------------------------------------------------")
            Console.WriteLine()
            Console.ForegroundColor = ConsoleColor.Cyan
            Console.WriteLine(Erwthsh.Question)
            Console.WriteLine()
            Console.ForegroundColor = ConsoleColor.Yellow
            Console.WriteLine("Απαντήσεις:")
            Console.ResetColor()
            Console.WriteLine()
            Read_Answers(Erwthsh)
            Console.WriteLine("---------------------------------------------------------------------------------------------------------------------")
            Console.ReadLine()
        Next
    End Sub
    Sub Read_Answers(ErwthshLink As Erwthsh)
        For i = 0 To ErwthshLink.Apanthseis.Count - 1
            If ErwthshLink.Apanthseis(i).Correct = True Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine(i + 1 & ") " & ErwthshLink.Apanthseis(i).Apanthsh & " (" & Char.ConvertFromUtf32(&H2713) & ")")
            Else
                Console.ForegroundColor = ConsoleColor.DarkRed
                Console.WriteLine(i + 1 & ") " & ErwthshLink.Apanthseis(i).Apanthsh & " (" & Char.ConvertFromUtf32(&H2717) & ")")
            End If
            Console.ResetColor()
        Next
    End Sub


End Module
