Public Class Erwthsh
    Public id As Integer
    Public NumQuest As Integer
    Public Question As String
    Public Apanthseis As New List(Of Apanthsh)
    Sub Options(Str As String, Optional Correct As Boolean = False)
        Apanthseis.Add(New Apanthsh With {.Apanthsh = Str, .Correct = Correct})
    End Sub
    ReadOnly Property Search_Correct As Integer
        Get
            For i = 0 To Apanthseis.Count - 1
                If Apanthseis(i).Correct = True Then
                    Return i
                End If
            Next
            Return Nothing
        End Get
    End Property
    Public Class Apanthsh
        Dim id As Integer
        Public Apanthsh As String
        Public Correct As Boolean
    End Class
End Class
