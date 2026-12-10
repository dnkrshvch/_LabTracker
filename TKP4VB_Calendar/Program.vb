Module Program
    Sub Main()
        Dim cal As Object = CreateObject("MSCAL.Календарь.7")
        cal.Day = 15
        Console.WriteLine("Day (put 15)")
        Console.WriteLine("Day (get) = " & cal.Day)
        Console.ReadLine()
        cal = Nothing
    End Sub
End Module