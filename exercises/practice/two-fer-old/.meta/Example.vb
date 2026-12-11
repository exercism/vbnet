Public Module TwoFer
    Public Function Speak(ByVal Optional name As String = "you") As String
        Return $"One for {name}, one for me."
    End Function
End Module