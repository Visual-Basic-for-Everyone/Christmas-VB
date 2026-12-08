' Mission: Demonstrate a "low cost" animation, using a list of points. (Version 1.0)
Imports System
Imports System.Threading

Public Class Blinker
    Private Shared ReadOnly zwhen As New Random()

    Private clr As ConsoleColor
    Private time_ms As Integer
    Private tag As Char
    Private pt As Point

    Public Sub New(tag As Char, pt As Point, clr As ConsoleColor,
                   Optional time_ms As Integer = 1)
        Me.pt = pt
        Me.tag = tag
        Me.clr = clr
        Me.time_ms = time_ms
    End Sub

    Friend Sub OnBlink()
        Console.SetCursorPosition(pt.xPos, pt.yPos)

        If zwhen.Next() Mod 3 = 0 Then
            Console.ForegroundColor = ConsoleColor.White
        Else
            Console.ForegroundColor = clr
        End If

        Console.Write(tag)
    End Sub

    Friend Sub OnWait()
        Thread.Sleep(time_ms)
    End Sub
End Class
