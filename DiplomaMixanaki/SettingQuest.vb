Module SettingQuest
    Function SelidesErwthsewn(Erwthseis() As Erwthsh, Selides() As Integer) As Erwthsh()
        Dim Quests(Selides(1) - Selides(0)) As Erwthsh
        Dim index As Integer = 0
        For i = Selides(0) To Selides(1)
            Quests(index) = Erwthseis(i)
            index += 1
        Next
        Return Quests
    End Function
    Function Random_quest(QuestLink() As Erwthsh) As Erwthsh()
        Dim Index As Integer
        Dim Answer As Erwthsh.Apanthsh
        Dim Erwthseis(QuestLink.Count - 1) As Erwthsh
        Randomize()
        For i = 0 To QuestLink.Count - 1
            For j = 0 To QuestLink(i).Apanthseis.Count - 1
                Index = Int(QuestLink(i).Apanthseis.Count * Rnd())

                Answer = QuestLink(i).Apanthseis(j)
                QuestLink(i).Apanthseis(j) = QuestLink(i).Apanthseis(Index)
                QuestLink(i).Apanthseis(Index) = Answer

            Next
            Erwthseis(i) = QuestLink(i)
        Next
        Return Erwthseis
    End Function
    Function Random_Answers(QuestLink() As Erwthsh) As Erwthsh()
        Dim index, indexQ As Integer
        Dim Listindex As New List(Of Integer)
        Dim ErwthseisRandom(QuestLink.Count - 1) As Erwthsh
        Randomize()
        While True
            Do
                index = Int((QuestLink.Count) * Rnd())
            Loop Until Listindex.Contains(index) = False
            Listindex.Add(index)
            ErwthseisRandom(indexQ) = QuestLink(index)
            indexQ += 1
            If Listindex.Count - 1 = QuestLink.Count - 1 Then
                Exit While
            End If
        End While
        Return ErwthseisRandom
    End Function
End Module
