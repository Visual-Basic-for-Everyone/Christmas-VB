' Mission: Demonstrate a "low cost" animation, using a list of points. (Version 1.0)
Imports System
Imports System.Collections.Generic
Imports System.Threading

Namespace ConsoleAnimation
    Friend Module Program
        Sub Main(args As String())
            Console.CursorVisible = False

            Dim blinkers As New List(Of Blinker)

            For yy As Integer = 0 To LinesTree.lines2.Length - 1
                Dim line As String = LinesTree.lines2(yy)

                For xx As Integer = 0 To line.Length - 1
                    Dim cell As Char = line(xx)
                    Dim pt As Point = Nothing
                    Dim blinker As Blinker = Nothing

                    Select Case cell
                        Case "#"c
                            pt = New Point With {.xPos = xx, .yPos = yy}
                            blinker = New Blinker("*"c, pt, ConsoleColor.Blue, 30)

                        Case "o"c, "~"c
                            pt = New Point With {.xPos = xx, .yPos = yy}
                            blinker = New Blinker("*"c, pt, ConsoleColor.DarkGreen)

                        Case "@"c
                            pt = New Point With {.xPos = xx, .yPos = yy}
                            blinker = New Blinker("*"c, pt, ConsoleColor.Green)

                        Case "0"c, "%"c
                            pt = New Point With {.xPos = xx, .yPos = yy}
                            blinker = New Blinker("*"c, pt, ConsoleColor.Red)

                        Case "&"c
                            pt = New Point With {.xPos = xx, .yPos = yy}
                            blinker = New Blinker("*"c, pt, ConsoleColor.Cyan, 10)

                        Case "*"c, ":"c
                            pt = New Point With {.xPos = xx, .yPos = yy}
                            blinker = New Blinker("*"c, pt, ConsoleColor.Yellow)
                    End Select

                    If blinker IsNot Nothing Then
                        blinkers.Add(blinker)
                    End If
                Next

                Console.WriteLine(line)
            Next

            Dim rnd As New Random()

            While True
                Dim which As Integer = rnd.Next(0, blinkers.Count)
                blinkers(which).OnBlink()
                blinkers(which).OnWait()
            End While
        End Sub
    End Module
End Namespace