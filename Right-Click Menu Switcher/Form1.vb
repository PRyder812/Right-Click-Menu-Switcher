Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles w11sm.Click
        Process.Start(New ProcessStartInfo("reg.exe", "delete ""HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32"" /va /f") With {.CreateNoWindow = True, .UseShellExecute = False})
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles w10sm.Click
        Process.Start(New ProcessStartInfo("reg.exe", "add ""HKCU\Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32"" /f /ve") With {.CreateNoWindow = True, .UseShellExecute = False})
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles restartexplorer.Click
        Process.Start(New ProcessStartInfo("cmd.exe", "/c taskkill /f /im explorer.exe && start explorer.exe") With {.CreateNoWindow = True, .UseShellExecute = False})
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles exitprogram.Click
        Application.Exit()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles tsk.Click
        Process.Start(New ProcessStartInfo("cmd.exe", "/c taskmgr.exe") With {.CreateNoWindow = True, .UseShellExecute = False})
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
