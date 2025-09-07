<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        w11sm = New Button()
        w10sm = New Button()
        restartexplorer = New Button()
        exitprogram = New Button()
        tsk = New Button()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' w11sm
        ' 
        w11sm.Location = New Point(132, 78)
        w11sm.Name = "w11sm"
        w11sm.Size = New Size(274, 60)
        w11sm.TabIndex = 0
        w11sm.Text = "Windows 11 style menu"
        w11sm.UseVisualStyleBackColor = True
        ' 
        ' w10sm
        ' 
        w10sm.Location = New Point(132, 159)
        w10sm.Name = "w10sm"
        w10sm.Size = New Size(274, 60)
        w10sm.TabIndex = 1
        w10sm.Text = "Windows 10 style menu"
        w10sm.UseVisualStyleBackColor = True
        ' 
        ' restartexplorer
        ' 
        restartexplorer.Location = New Point(274, 234)
        restartexplorer.Name = "restartexplorer"
        restartexplorer.Size = New Size(136, 60)
        restartexplorer.TabIndex = 2
        restartexplorer.Text = "Restart Explorer"
        restartexplorer.UseVisualStyleBackColor = True
        ' 
        ' exitprogram
        ' 
        exitprogram.Location = New Point(201, 300)
        exitprogram.Name = "exitprogram"
        exitprogram.Size = New Size(136, 60)
        exitprogram.TabIndex = 3
        exitprogram.Text = "Exit"
        exitprogram.UseVisualStyleBackColor = True
        ' 
        ' tsk
        ' 
        tsk.Location = New Point(132, 234)
        tsk.Name = "tsk"
        tsk.Size = New Size(136, 60)
        tsk.TabIndex = 4
        tsk.Text = "Task Manager"
        tsk.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(86, 38)
        Label1.Name = "Label1"
        Label1.RightToLeft = RightToLeft.Yes
        Label1.Size = New Size(400, 20)
        Label1.TabIndex = 5
        Label1.Text = "Please run the program with administrator permission"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(9F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(587, 415)
        Controls.Add(Label1)
        Controls.Add(tsk)
        Controls.Add(exitprogram)
        Controls.Add(restartexplorer)
        Controls.Add(w10sm)
        Controls.Add(w11sm)
        Name = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents w11sm As Button
    Friend WithEvents w10sm As Button
    Friend WithEvents restartexplorer As Button
    Friend WithEvents exitprogram As Button
    Friend WithEvents tsk As Button
    Friend WithEvents Label1 As Label

End Class
